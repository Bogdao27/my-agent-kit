---
name: grill-with-docs
description: A relentless interview to sharpen a plan or design, which also records agreed decisions in docs (glossary, ADRs, spec) as we go.
disable-model-invocation: true
---

Call the Skill tool twice, for "grilling" and "domain-modeling". `domain-modeling` decides which document each decision belongs in and where it lives.

1. **Record each section.** When a grilling section closes, write its agreed decisions before opening the next section. Done when every decision the user agreed in that section is in its document.

2. **Keep proposals apart.** In each section summary, list the agreed decisions separately from your proposals and open questions. Documents receive agreed decisions only; a proposal enters a document once the user agrees to it.

3. **Update in place.** Find the document that already covers the topic (a glossary entry, an ADR, the spec under discussion) and edit it. Create a new document only when none covers the topic.

4. **Close out.** At the end, show the documents you changed, each with a link and one line on what changed, then the questions that remain open.
