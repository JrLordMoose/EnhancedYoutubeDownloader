using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Transformation;
using Avalonia.Styling;
using Path = Avalonia.Controls.Shapes.Path;

namespace EnhancedYoutubeDownloader.Controls;

/// <summary>
/// Plays a Claude Design animation file (design/animations/*.html) natively: the inline SVG
/// becomes Avalonia shapes and its CSS @keyframes become Avalonia animations. The files follow
/// a strict subset (see design/animations/README.md): static translate/rotate wrappers, named
/// &lt;g&gt; groups drawn around 0,0, and only transform + opacity animated. The un-animated markup
/// is the final frame, which is what reduced-motion users see.
/// </summary>
public sealed partial class SvgAnimation
{
    private readonly List<(Animation Animation, Animatable Target)> _animations = [];

    private SvgAnimation(Control root, TimeSpan length)
    {
        Root = root;
        Length = length;
    }

    /// <summary>The drawing, sized to the SVG viewBox and wrapped in a Viewbox so it scales.</summary>
    public Control Root { get; }

    /// <summary>When the last one-shot animation ends. Looping (infinite) animations are skipped.</summary>
    public TimeSpan Length { get; private set; }

    public Task PlayAsync(CancellationToken cancellationToken) =>
        Task.WhenAll(_animations.Select(a => a.Animation.RunAsync(a.Target, cancellationToken)));

    public static SvgAnimation Load(string html, bool dark)
    {
        var style = StyleRegex().Match(html).Groups[1].Value;
        var svgMarkup = SvgRegex().Match(html).Value;
        var variables = ReadVariables(style, dark);
        var keyframes = ReadKeyframes(style);

        var svg = XElement.Parse(svgMarkup);
        var viewBox = (svg.Attribute("viewBox")?.Value ?? "0 0 100 100")
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(Num)
            .ToArray();

        var canvas = new Canvas { Width = viewBox[2], Height = viewBox[3] };
        var named = new Dictionary<string, Control>();
        var paint = new Paint
        {
            Fill = "#000000",
            Text = variables.GetValueOrDefault("--text", "#E8E8E8"),
        };
        foreach (var child in svg.Elements())
            if (Build(child, paint, variables, named) is { } control)
                canvas.Children.Add(control);

        var result = new SvgAnimation(
            new Viewbox { Stretch = Stretch.Uniform, Child = canvas },
            TimeSpan.Zero
        );

        // Media blocks (prefers-reduced-motion) are handled by the caller, not parsed here
        var rules = RemoveBlocks(style, "media");
        var end = TimeSpan.Zero;
        foreach (Match rule in AnimationRuleRegex().Matches(rules))
        {
            if (!named.TryGetValue(rule.Groups[1].Value, out var target))
                continue;
            foreach (var spec in SplitTopLevel(rule.Groups[2].Value, ','))
            {
                var animation = CreateAnimation(spec, keyframes, target);
                if (animation is null)
                    continue;
                result._animations.Add((animation, target));
                var finish = animation.Delay + animation.Duration;
                if (finish > end)
                    end = finish;
            }
        }

        result.Length = end;
        return result;
    }

    // ---- SVG -> Avalonia ----

    private sealed record Paint
    {
        public string? Fill { get; init; }
        public string? Stroke { get; init; }
        public double StrokeWidth { get; init; } = 1;
        public double FillOpacity { get; init; } = 1;
        public string? LineCap { get; init; }
        public string? LineJoin { get; init; }
        public required string Text { get; init; }
    }

    private static Control? Build(
        XElement e,
        Paint inherited,
        IReadOnlyDictionary<string, string> vars,
        Dictionary<string, Control> named
    )
    {
        var paint = inherited with
        {
            Fill = Attr(e, "fill") ?? inherited.Fill,
            Stroke = Attr(e, "stroke") ?? inherited.Stroke,
            StrokeWidth = Attr(e, "stroke-width") is { } sw ? Num(sw) : inherited.StrokeWidth,
            FillOpacity = Attr(e, "fill-opacity") is { } fo ? Num(fo) : inherited.FillOpacity,
            LineCap = Attr(e, "stroke-linecap") ?? inherited.LineCap,
            LineJoin = Attr(e, "stroke-linejoin") ?? inherited.LineJoin,
        };

        Control? control;
        switch (e.Name.LocalName)
        {
            case "g":
                var group = new Canvas();
                foreach (var child in e.Elements())
                    if (Build(child, paint, vars, named) is { } c)
                        group.Children.Add(c);
                control = group;
                break;
            case "rect":
                var rect = new Rectangle
                {
                    Width = Num(Attr(e, "width")),
                    Height = Num(Attr(e, "height")),
                    RadiusX = Num(Attr(e, "rx") ?? Attr(e, "ry")),
                    RadiusY = Num(Attr(e, "ry") ?? Attr(e, "rx")),
                };
                Canvas.SetLeft(rect, Num(Attr(e, "x")));
                Canvas.SetTop(rect, Num(Attr(e, "y")));
                ApplyPaint(rect, paint, vars);
                control = rect;
                break;
            case "circle":
                var r = Num(Attr(e, "r"));
                var circle = new Path
                {
                    Data = new EllipseGeometry(
                        new Rect(Num(Attr(e, "cx")) - r, Num(Attr(e, "cy")) - r, 2 * r, 2 * r)
                    ),
                };
                ApplyPaint(circle, paint, vars);
                control = circle;
                break;
            case "path":
                var path = new Path { Data = Geometry.Parse(Attr(e, "d") ?? "") };
                ApplyPaint(path, paint, vars);
                control = path;
                break;
            case "text":
                control = BuildText(e, paint, vars);
                break;
            default:
                return null;
        }

        if (Attr(e, "transform") is { } transform)
            control.RenderTransform = TransformOperations.Parse(ToCssTransform(transform));
        control.RenderTransformOrigin = new RelativePoint(0, 0, RelativeUnit.Absolute);
        if (Attr(e, "opacity") is { } opacity)
            control.Opacity = Num(opacity);
        if (e.Attribute("id")?.Value is { } id)
            named[id] = control;
        return control;
    }

    private static Control BuildText(
        XElement e,
        Paint paint,
        IReadOnlyDictionary<string, string> vars
    )
    {
        const double box = 1000;
        var size = Attr(e, "font-size") is { } fs ? Num(fs) : 16;
        var anchor = Attr(e, "text-anchor") ?? "start";
        var x = Num(Attr(e, "x"));
        var fill = Attr(e, "fill") ?? paint.Text; // the design's CSS colours text with --text
        var text = new TextBlock
        {
            Text = e.Value,
            FontSize = size,
            FontWeight = FontWeight.SemiBold,
            Width = box,
            Foreground = ToBrush(fill, 1, vars),
            TextAlignment = anchor switch
            {
                "middle" => TextAlignment.Center,
                "end" => TextAlignment.Right,
                _ => TextAlignment.Left,
            },
            VerticalAlignment = VerticalAlignment.Top,
        };
        Canvas.SetLeft(
            text,
            anchor switch
            {
                "middle" => x - box / 2,
                "end" => x - box,
                _ => x,
            }
        );
        // SVG text sits on its baseline; a TextBlock is positioned by its top edge
        Canvas.SetTop(text, Num(Attr(e, "y")) - size * 0.9);
        return text;
    }

    private static void ApplyPaint(
        Shape shape,
        Paint paint,
        IReadOnlyDictionary<string, string> vars
    )
    {
        shape.Fill = ToBrush(paint.Fill, paint.FillOpacity, vars);
        shape.Stroke = ToBrush(paint.Stroke, 1, vars);
        shape.StrokeThickness = paint.Stroke is null or "none" ? 0 : paint.StrokeWidth;
        shape.StrokeLineCap = paint.LineCap switch
        {
            "round" => PenLineCap.Round,
            "square" => PenLineCap.Square,
            _ => PenLineCap.Flat,
        };
        shape.StrokeJoin = paint.LineJoin switch
        {
            "round" => PenLineJoin.Round,
            "bevel" => PenLineJoin.Bevel,
            _ => PenLineJoin.Miter,
        };
    }

    private static IBrush? ToBrush(
        string? value,
        double opacity,
        IReadOnlyDictionary<string, string> vars
    )
    {
        if (value is null or "none")
            return null;
        var resolved = VarRegex()
            .Replace(value, m => vars.GetValueOrDefault(m.Groups[1].Value, "#000000"));
        return new SolidColorBrush(ParseColor(resolved), opacity);
    }

    internal static Color ParseColor(string value)
    {
        var rgba = RgbaRegex().Match(value);
        if (!rgba.Success)
            return Color.Parse(value.Trim());
        var parts = rgba.Groups[1].Value.Split(',').Select(p => Num(p)).ToArray();
        var alpha = parts.Length > 3 ? parts[3] : 1;
        return Color.FromArgb(
            (byte)Math.Round(alpha * 255),
            (byte)parts[0],
            (byte)parts[1],
            (byte)parts[2]
        );
    }

    // ---- CSS -> Avalonia animations ----

    private sealed record Stop(double Offset, string? Transform, double? Opacity);

    private static Animation? CreateAnimation(
        string spec,
        IReadOnlyDictionary<string, List<Stop>> keyframes,
        Control target
    )
    {
        var tokens = SplitTopLevel(spec.Trim(), ' ');
        if (tokens.Any(t => t == "infinite"))
            return null; // idle loops: the overlay closes before they matter
        var name = tokens.FirstOrDefault(keyframes.ContainsKey);
        if (name is null)
            return null;

        var times = tokens.Where(t => TimeRegex().IsMatch(t)).Select(ParseTime).ToList();
        var duration = times.ElementAtOrDefault(0);
        var delay = times.ElementAtOrDefault(1);
        var easing = tokens.FirstOrDefault(t =>
            t.StartsWith("cubic-bezier", StringComparison.Ordinal)
            || t is "linear" or "ease" or "ease-in" or "ease-out" or "ease-in-out"
        );
        var spline = ToSpline(easing);
        var fill =
            tokens.Contains("both") ? FillMode.Both
            : tokens.Contains("forwards") ? FillMode.Forward
            : tokens.Contains("backwards") ? FillMode.Backward
            : FillMode.None;

        var stops = keyframes[name];
        var animation = new Animation
        {
            Duration = duration,
            Delay = delay,
            FillMode = fill,
            IterationCount = new IterationCount(1),
            Easing = new LinearEasing(),
        };

        // CSS fills a property missing at 0% / 100% from the element's own value
        var transformStops = stops.Where(s => s.Transform is not null).ToList();
        var opacityStops = stops.Where(s => s.Opacity is not null).ToList();
        string? identity = transformStops.Count > 0 ? Identity(transformStops[0].Transform!) : null;

        var offsets = stops.Select(s => s.Offset).Append(0).Append(1).Distinct().OrderBy(o => o);
        foreach (var offset in offsets)
        {
            var frame = new KeyFrame { Cue = new Cue(offset) };
            if (offset > 0 && spline is not null)
                frame.KeySpline = spline;

            var stop = stops.FirstOrDefault(s => s.Offset == offset);
            if (transformStops.Count > 0)
            {
                var value = stop?.Transform ?? ((offset == 0 || offset == 1) ? identity : null);
                if (value is not null)
                {
                    var setter = new Setter(
                        Visual.RenderTransformProperty,
                        TransformOperations.Parse(value)
                    );
                    // Code-built animations get no transform animator by default
                    Animation.SetAnimator(setter, new TransformAnimator());
                    frame.Setters.Add(setter);
                }
            }
            if (opacityStops.Count > 0)
            {
                var value = stop?.Opacity ?? ((offset == 0 || offset == 1) ? target.Opacity : null);
                if (value is not null)
                    frame.Setters.Add(new Setter(Visual.OpacityProperty, value.Value));
            }
            if (frame.Setters.Count > 0)
                animation.Children.Add(frame);
        }

        return animation;
    }

    private static KeySpline? ToSpline(string? easing)
    {
        double[]? p = easing switch
        {
            null or "linear" => null,
            "ease" => [0.25, 0.1, 0.25, 1],
            "ease-in" => [0.42, 0, 1, 1],
            "ease-out" => [0, 0, 0.58, 1],
            "ease-in-out" => [0.42, 0, 0.58, 1],
            _ => easing[(easing.IndexOf('(') + 1)..easing.LastIndexOf(')')]
                .Split(',')
                .Select(Num)
                .ToArray(),
        };
        if (p is not { Length: 4 })
            return null;
        try
        {
            return new KeySpline(p[0], p[1], p[2], p[3]);
        }
        catch (ArgumentException)
        {
            return null; // out-of-range control point: fall back to linear for that animation
        }
    }

    private static Dictionary<string, List<Stop>> ReadKeyframes(string css)
    {
        var result = new Dictionary<string, List<Stop>>();
        foreach (var (header, body) in Blocks(css, "keyframes"))
        {
            var name = header.Split(' ', StringSplitOptions.RemoveEmptyEntries)[1].TrimEnd('{');
            var stops = new List<Stop>();
            foreach (Match m in StopRegex().Matches(body))
            {
                var declarations = m.Groups[2].Value;
                var transform = Declaration(declarations, "transform");
                var opacity = Declaration(declarations, "opacity");
                foreach (var selector in m.Groups[1].Value.Split(','))
                {
                    var s = selector.Trim();
                    var offset = s switch
                    {
                        "from" => 0,
                        "to" => 1,
                        _ => Num(s.TrimEnd('%')) / 100,
                    };
                    stops.Add(
                        new Stop(
                            offset,
                            transform is null ? null : ToCssTransform(transform),
                            opacity is null ? null : Num(opacity)
                        )
                    );
                }
            }
            result[name] = stops.OrderBy(s => s.Offset).ToList();
        }
        return result;
    }

    private static Dictionary<string, string> ReadVariables(string css, bool dark)
    {
        var vars = new Dictionary<string, string>();
        void Read(string? block)
        {
            if (block is null)
                return;
            foreach (Match m in VariableRegex().Matches(block))
                vars[m.Groups[1].Value] = m.Groups[2].Value.Trim();
        }

        Read(Regex.Match(css, @":root\s*\{([^}]*)\}").Groups[1].Value);
        var theme = dark ? "dark" : "light";
        var forced = Regex.Match(css, @":root\[data-theme=""" + theme + @"""\]\s*\{([^}]*)\}");
        Read(forced.Success ? forced.Groups[1].Value : null);
        return vars;
    }

    /// <summary>"translate(0,-62px) rotate(25)" -> "translate(0px, -62px) rotate(25deg)" for Avalonia's parser.</summary>
    internal static string ToCssTransform(string value) =>
        FunctionRegex()
            .Replace(
                value.Trim(),
                m =>
                {
                    var fn = m.Groups[1].Value;
                    var args = m.Groups[2]
                        .Value.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(a => a.Trim())
                        .ToList();
                    string Unit(string a, string unit) =>
                        Regex.IsMatch(a, "[a-z%]$") ? a : a + unit;
                    return fn switch
                    {
                        "translate" =>
                            $"translate({Unit(args[0], "px")}, {Unit(args.ElementAtOrDefault(1) ?? "0", "px")})",
                        "translateX" or "translateY" => $"{fn}({Unit(args[0], "px")})",
                        "rotate" => $"rotate({Unit(args[0], "deg")})",
                        _ => $"{fn}({string.Join(", ", args)})",
                    };
                }
            );

    /// <summary>The same list of transform functions at their neutral values.</summary>
    private static string Identity(string transform) =>
        FunctionRegex()
            .Replace(
                transform,
                m =>
                    m.Groups[1].Value switch
                    {
                        "translate" => "translate(0px, 0px)",
                        "translateX" or "translateY" => $"{m.Groups[1].Value}(0px)",
                        "rotate" => "rotate(0deg)",
                        "scale" => "scale(1)",
                        _ => m.Value,
                    }
            );

    // ---- small helpers ----

    private static string? Attr(XElement e, string name) => e.Attribute(name)?.Value;

    private static double Num(string? value) =>
        double.TryParse(value?.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var d)
            ? d
            : 0;

    private static TimeSpan ParseTime(string t) =>
        t.EndsWith("ms", StringComparison.Ordinal)
            ? TimeSpan.FromMilliseconds(Num(t[..^2]))
            : TimeSpan.FromSeconds(Num(t[..^1]));

    private static string? Declaration(string block, string property)
    {
        var m = Regex.Match(block, @"(?:^|;)\s*" + property + @"\s*:\s*([^;]+)");
        return m.Success ? m.Groups[1].Value.Trim() : null;
    }

    private static IEnumerable<(string Header, string Body)> Blocks(string css, string at)
    {
        foreach (Match m in Regex.Matches(css, "@" + at + @"\b[^{]*\{"))
        {
            int depth = 1,
                i = m.Index + m.Length;
            while (depth > 0 && i < css.Length)
                depth += css[i++] switch
                {
                    '{' => 1,
                    '}' => -1,
                    _ => 0,
                };
            yield return (m.Value, css[(m.Index + m.Length)..(i - 1)]);
        }
    }

    private static string RemoveBlocks(string css, string at)
    {
        foreach (Match m in Regex.Matches(css, "@" + at + @"\b[^{]*\{").Reverse())
        {
            int depth = 1,
                i = m.Index + m.Length;
            while (depth > 0 && i < css.Length)
                depth += css[i++] switch
                {
                    '{' => 1,
                    '}' => -1,
                    _ => 0,
                };
            css = css.Remove(m.Index, i - m.Index);
        }
        return css;
    }

    private static List<string> SplitTopLevel(string value, char separator)
    {
        var parts = new List<string>();
        int depth = 0,
            start = 0;
        for (var i = 0; i < value.Length; i++)
        {
            depth += value[i] switch
            {
                '(' => 1,
                ')' => -1,
                _ => 0,
            };
            if (value[i] == separator && depth == 0)
            {
                parts.Add(value[start..i].Trim());
                start = i + 1;
            }
        }
        parts.Add(value[start..].Trim());
        return parts.Where(p => p.Length > 0).ToList();
    }

    [GeneratedRegex(@"<style>(.*?)</style>", RegexOptions.Singleline)]
    private static partial Regex StyleRegex();

    [GeneratedRegex(@"<svg.*?</svg>", RegexOptions.Singleline)]
    private static partial Regex SvgRegex();

    [GeneratedRegex(@"(?m)^\s*#([\w-]+)\s*\{\s*animation:\s*([^;}]+);?\s*\}")]
    private static partial Regex AnimationRuleRegex();

    [GeneratedRegex(@"([^{}]+)\{([^}]*)\}")]
    private static partial Regex StopRegex();

    [GeneratedRegex(@"(--[\w-]+)\s*:\s*([^;]+);")]
    private static partial Regex VariableRegex();

    [GeneratedRegex(@"var\((--[\w-]+)\)")]
    private static partial Regex VarRegex();

    [GeneratedRegex(@"rgba?\(([^)]*)\)")]
    private static partial Regex RgbaRegex();

    [GeneratedRegex(@"([a-zA-Z]+)\(([^)]*)\)")]
    private static partial Regex FunctionRegex();

    [GeneratedRegex(@"^-?[\d.]+m?s$")]
    private static partial Regex TimeRegex();

    /// <summary>Interpolates CSS-style transforms (same function list at every keyframe).</summary>
    private sealed class TransformAnimator : InterpolatingAnimator<ITransform>
    {
        public override ITransform Interpolate(
            double progress,
            ITransform oldValue,
            ITransform newValue
        ) =>
            oldValue is TransformOperations from && newValue is TransformOperations to
                ? TransformOperations.Interpolate(from, to, progress)
            : progress < 0.5 ? oldValue
            : newValue;
    }
}
