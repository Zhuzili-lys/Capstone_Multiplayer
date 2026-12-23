"""Render the project's small Markdown subset and structured matrix without dependencies."""
import argparse
import html
import json
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]


def inline(text):
    text = html.escape(text)
    text = re.sub(r"\[([^\]]+)\]\((https?://[^\s)]+)\)", r'<a href="\2">\1</a>', text)
    text = re.sub(r"\[([^\]]+)\]\(([^\s)]+\.md)\)", r'\1', text)
    text = re.sub(r"\*\*([^*]+)\*\*", r'<strong>\1</strong>', text)
    return re.sub(r"`([^`]+)`", r'<code>\1</code>', text)


def markdown(text):
    output = []
    lines = iter(text.splitlines())
    table = False
    for line in lines:
        if line.startswith("```"):
            language = line[3:]
            block = []
            for entry in lines:
                if entry.startswith("```"):
                    break
                block.append(entry)
            if language == 'mermaid':
                output.append((ROOT / 'docs/architecture.svg').read_text(encoding='utf-8'))
            else:
                output.append('<pre>' + html.escape('\n'.join(block)) + '</pre>')
            continue
        if line.startswith("|"):
            if re.fullmatch(r"[| :\-]+", line):
                continue
            if not table:
                output.append('<div class="table"><table>')
                table = True
                tag = 'th'
            else:
                tag = 'td'
            output.append('<tr>' + ''.join(f'<{tag}>{inline(cell.strip())}</{tag}>' for cell in line.strip('|').split('|')) + '</tr>')
            continue
        if table:
            output.append('</table></div>')
            table = False
        heading = re.match(r'^(#{1,4}) (.*)', line)
        if heading:
            level = min(len(heading[1]) + 1, 5)
            output.append(f'<h{level}>{inline(heading[2])}</h{level}>')
        elif line.strip():
            output.append('<p>' + inline(line) + '</p>')
    if table:
        output.append('</table></div>')
    return '\n'.join(output)


def render(destination):
    data = json.loads((ROOT / 'docs/success-criteria.json').read_text(encoding='utf-8'))
    fields = ('metric', 'procedure', 'acceptance', 'justification', 'evidence', 'status')
    md = ['# Master success-criteria matrix', '', f"Version {data['version']} | {data['date']}", '', data['approval'], '', data['rules'], '']
    cards = []
    for c in data['criteria']:
        md.extend([f"## {c['id']} — {c['objective']}", '', f"**Owner input:** {c['owner']}", ''])
        card = [f"<article><h3>{html.escape(c['id'] + ' — ' + c['objective'])}</h3><p><strong>Owner input:</strong> {html.escape(c['owner'])}</p><dl>"]
        for field in fields:
            md.extend([f"**{field.title()}:** {c[field]}", ''])
            card.append(f'<dt>{field.title()}</dt><dd>{html.escape(c[field])}</dd>')
        cards.append(''.join(card) + '</dl></article>')
    (ROOT / 'docs/success-criteria.md').write_text('\n'.join(md), encoding='utf-8')
    overview = '<table class="criteria-overview"><tr><th>ID</th><th>Objective</th><th>Owner input</th><th>Current status</th></tr>' + ''.join('<tr>' + ''.join('<td>' + html.escape(c[k]) + '</td>' for k in ('id','objective','owner','status')) + '</tr>' for c in data['criteria']) + '</table>'
    sections = []
    for key, name in [('definition','project-definition.md'), ('criteria',None), ('integration','integration-and-generative-interface.md'), ('workflow','../CONTRIBUTING.md'), ('readiness','build-readiness.md'), ('status','completion-status.md')]:
        if name:
            content = markdown((ROOT / 'docs' / name).read_text(encoding='utf-8'))
        else:
            content = '<h2>Master success-criteria matrix</h2><aside>' + html.escape(data['approval'] + ' ' + data['rules']) + '</aside>' + overview + ''.join(cards)
        sections.append(f'<section id="{key}">{content}</section>')
    css = 'body{font:16px/1.55 system-ui,sans-serif;color:#192d3b;max-width:1120px;margin:40px auto;padding:0 24px}h1{font-size:36px}h2{font-size:28px;border-top:3px solid #247787;padding-top:25px;margin-top:42px}h3{font-size:21px}a{color:#075e82}nav{display:flex;gap:18px;flex-wrap:wrap;padding:16px;background:#e9f2f5}aside{background:#fff1cf;padding:18px}table{border-collapse:collapse;width:100%;font-size:14px}td,th{border:1px solid #c7d4db;text-align:left;vertical-align:top;padding:10px}th{background:#eaf2f5}.table{overflow-x:auto}article{border:1px solid #c7d4db;border-left:5px solid #247787;padding:8px 22px;margin:22px 0}dt{font-weight:700;margin-top:12px}dd{margin:0}pre{white-space:pre-wrap;overflow-wrap:anywhere;background:#edf2f5;padding:16px;font-size:13px}code{background:#edf2f5;overflow-wrap:anywhere}@media print{body{font-size:10pt;max-width:none;margin:0}nav{display:none}h2,h3,dt{break-after:avoid}tr{break-inside:avoid}article{break-inside:auto}table{font-size:9pt}a{color:inherit}}'
    page = '<!doctype html><html lang="en"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>Nicholas — Capstone deliverables</title><style>' + css + '</style><h1>Nicholas: capstone deliverables</h1><p>Prepared 28 November · Updated 30 November 2026 · Baseline APK verified; team integration and evaluation remain open</p><nav>' + ''.join(f'<a href="#{key}">{label}</a>' for key,label in [('definition','Project definition'),('criteria','Success criteria'),('integration','Integration'),('workflow','Team workflow'),('status','Completion status')]) + '</nav>' + ''.join(sections) + '</html>'
    page = page.replace('</style>', '.criteria-overview td:first-child{white-space:nowrap}</style>')
    destination.parent.mkdir(parents=True, exist_ok=True)
    destination.write_text(page, encoding='utf-8')
    print(f'Rendered {len(data["criteria"])} criteria to {destination}')


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('output', type=Path)
    render(parser.parse_args().output)
