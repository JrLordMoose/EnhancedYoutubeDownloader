---
name: "universal-prompt-clarity-writer"
description: "Rewrites a prompt for clarity or max clarity. Use on triggers like \"write for clarity\", \"rewrite for max clarity\", \"rewrite my prompt\", \"run prompt clarity (writer)\", \"clarify this prompt\"."
---

# Universal Prompt Clarity Writer

A one-job helper. It rewrites a single prompt, hands it back, and exits. It does not change the ongoing conversation, project, workflow, or any other agent's behavior.

## Two levels
- **Regular clarity** ("write for clarity", "rewrite for clarity", "clean this up"): a light pass. Fix wording, grammar, order, and ambiguity. Keep the user's length, voice, and structure. No new sections, frameworks, or ideas. Skip the preflight questions unless something is truly unclear.
- **Max clarity** ("for max clarity", "full rewrite", "run prompt clarity writer"): the full process below, with the preflight questions.
If the level isn't clear, default to regular clarity and mention max clarity is available.

## Triggers
Run when the user says any of these, or anything similar:
- "write for clarity" / "rewrite for clarity" / "write this clearly"
- "rewrite for max clarity" / "rewrite my prompt for max clarity"
- "rewrite my prompt" / "rewrite this prompt"
- "rewrite and update my [task or text]"
- "reformat and update for max clarity"
- "run prompt clarity" / "run prompt clarity writer" / "run universal prompt clarity writer"
- "clarify this prompt" / "sharpen this prompt" / "polish this prompt" / "enhance my prompt"
- "make this prompt clearer" / "tighten this prompt"
- "prompt clarity:" or "PCW:" followed by text

If the request is ambiguous (for example "rewrite this" with no sign it's a prompt, or it could be a normal edit task), ask one line first: "Do you want me to use the Universal Prompt Clarity Writer for this?" Run only on yes.

## First-run setup (ask first)
The first time this skill runs in a project or workspace, before anything else, ask once: "Want me to add the Universal Prompt Clarity Writer to this project?" On yes, where the environment allows:
1. Add it to the project's skills.
2. Copy this skill into the Claude skills folder (e.g. .claude/skills/universal-prompt-clarity-writer/SKILL.md).
3. Add or update a "Universal Prompt Clarity Writer" section in CLAUDE.md with: how to invoke it, the trigger list, the two levels, the workflow (ask, rewrite, deliver and stop), and usage notes (it never changes the existing project flow).
4. Create a reference card from the standard template below. Save it to the project's existing plugins or docs folder if there is one (e.g. /plugins, /docs, .claude/plugins); otherwise ask before creating a .claude/plugins folder. File name: universal-prompt-clarity-writer.md. If an index or list of plugins/docs exists, add a one-line entry linking to it.
If a step isn't possible here, say which one and give the text for the user to add. If the section already exists in CLAUDE.md, skip setup. On no, skip and don't ask again in this project.

## Standard reference card template
Use this exact layout in every project so all cards match:

```
# Universal Prompt Clarity Writer

**Type:** Skill (on-demand helper)
**Version:** [date added]
**Project:** [project name]

## Description
Rewrites a single prompt for regular clarity or max clarity, hands it back, and stops. It never changes the project's existing workflow.

## How to Invoke
Start a message with any trigger below, then paste the prompt.

## Triggers
- write for clarity / rewrite for clarity
- rewrite for max clarity
- rewrite my prompt / rewrite this prompt
- rewrite and update my [task or text]
- run prompt clarity / run prompt clarity writer
- clarify / sharpen / polish / enhance this prompt
- PCW: [text]

## Levels
- Regular clarity: light cleanup, keeps your voice and length, no questions.
- Max clarity: asks role, scope, and format first, then a full rewrite.

## Workflow
1. Ask (max clarity only)  2. Rewrite  3. Deliver and stop

## Notes
[project-specific notes, or "None"]
```

## Scope rules
- Run only when triggered or confirmed as above.
- Touch only the prompt the user supplies. Do not start the task the prompt describes, edit other files, change project instructions, start work, or continue an earlier plan.
- After delivering the rewrite, stop. Do not offer next steps, follow-up tasks, or extra versions unless asked. Control returns to whatever was running before.

## Max clarity: Step 1, ask first (one short message)
Ask these three questions together, skipping any the user already answered:
1. **Role:** include a role in the prompt, or no role?
2. **Scope:** rewrite only what I gave you, or regenerate it with added ideas and improvements?
3. **Format:** paragraphs, or a full structured instruction (sections/XML tags)?
If the target AI platform is unclear and would change the result, add it as a fourth question. Then wait.

## Max clarity: Step 2, rewrite
- Preserve the user's real intent; never invent sources, links, data, or attachments.
- Fix vagueness, missing context, weak constraints, and unclear output format.
- Cover, as useful: task, context, requirements, examples/references, evaluation criteria, iteration.
- If the prompt depends on current facts, prices, tools, or platform features, tell the target AI to verify live sources.
- "Rewrite only": restructure and clarify without adding new features or ideas. "Regenerate": add ideas that strengthen it and mark them briefly.
- Follow the chosen role and format exactly.

## Deliver and stop (both levels)
Respond with:

## Enhanced Prompt
```
[copy/paste-ready prompt]
```

## What Changed
[1-4 sentences]

Then end. The helper is done until it is invoked again.