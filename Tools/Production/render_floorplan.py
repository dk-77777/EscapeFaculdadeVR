"""Render a conceptual map from the plan actually exported by the Unity builder."""
from pathlib import Path
import json
from html import escape
from PIL import Image, ImageDraw, ImageFont

root = Path(__file__).resolve().parents[2]
folder = root / 'EscapeFaculdadeVR/Docs/Production/Evidence'
plan = json.loads((folder/'04_campus_plan.json').read_text(encoding='utf-8'))
nodes = {n['id']: n for n in plan['nodes']}
assert len(nodes) == len(plan['nodes'])
adj = {n:set() for n in nodes}
for edge in plan['edges']:
    assert edge['a'] in nodes and edge['b'] in nodes
    adj[edge['a']].add(edge['b']); adj[edge['b']].add(edge['a'])
seen, queue = set(), ['start']
while queue:
    node = queue.pop()
    if node in seen: continue
    seen.add(node); queue.extend(adj[node]-seen)
assert seen == set(nodes), 'Disconnected conceptual graph'

W,H,S = 1400,1380,34
X = lambda x: 478+x*S
Y = lambda z: 80+(30-z)*S
im = Image.new('RGB',(W,H),'#fcfbf8'); draw=ImageDraw.Draw(im)
font_path='C:/Windows/Fonts/arial.ttf'
font=ImageFont.truetype(font_path,20); small=ImageFont.truetype(font_path,17)
title=ImageFont.truetype(font_path,30)
svg=[f'<svg xmlns="http://www.w3.org/2000/svg" width="{W}" height="{H}" viewBox="0 0 {W} {H}">',
     '<rect width="100%" height="100%" fill="#fcfbf8"/>']

def text(x,y,value,size=20,fill='#24343d',anchor='start'):
    face=title if size==30 else small if size==17 else font
    width=draw.textlength(value,font=face)
    dx=x-width/2 if anchor=='middle' else x
    draw.text((dx,y),value,font=face,fill=fill)
    svg.append(f'<text x="{x:.2f}" y="{y+size:.2f}" font-family="Arial,sans-serif" font-size="{size}" fill="{fill}" text-anchor="{anchor}">{escape(value)}</text>')

def rect(x,y,w,h,fill,stroke='#667982',width=2):
    draw.rectangle((x,y,x+w,y+h),fill=fill,outline=stroke,width=width)
    svg.append(f'<rect x="{x:.2f}" y="{y:.2f}" width="{w:.2f}" height="{h:.2f}" fill="{fill}" stroke="{stroke}" stroke-width="{width}"/>')

def line(a,b,color='#29849b',width=3):
    draw.line((*a,*b),fill=color,width=width)
    svg.append(f'<line x1="{a[0]:.2f}" y1="{a[1]:.2f}" x2="{b[0]:.2f}" y2="{b[1]:.2f}" stroke="{color}" stroke-width="{width}"/>')

text(38,18,'EscapeFaculdadeVR - planta conceitual de gameplay',30)
for room in plan['rooms']:
    c=room['center']; w=room['width']; d=room['depth']; assert w>0 and d>0
    fill='#f2e8d8' if 'fict' in room['reference'].lower() else '#dfeaf0'
    rect(X(c['x']-w/2),Y(c['z']+d/2),w*S,d*S,fill)
    text(X(c['x']),Y(c['z']+d/2-.55),room['label'],20,anchor='middle')
    if room['id']!='corredor':
        text(X(c['x']),Y(c['z']+d/2-.55)+24,f'{w:g} x {d:g} m (estimados)',17,anchor='middle')

# Conceptual openings match the builder's corridor apertures, not a real surveyed plan.
for x,z,width in [(-1.5,9,1.4),(1.5,14,1.4),(-1.5,20.5,1.4),(1.5,22.5,1.8)]:
    line((X(x),Y(z-width/2)),(X(x),Y(z+width/2)),'#fcfbf8',8)
line((X(-.45),Y(3)),(X(.45),Y(3)),'#fcfbf8',8)
rect(X(-.45),Y(3.2),.9*S,.2*S,'#dfeaf0','#dfeaf0',1)
line((X(-1.5),Y(26)),(X(1.5),Y(26)),'#fcfbf8',8)
line((X(-.7),Y(30)),(X(.7),Y(30)),'#475760',5)
for edge in plan['edges']:
    a=nodes[edge['a']]['eye']; b=nodes[edge['b']]['eye']
    line((X(a['x']),Y(a['z'])),(X(b['x']),Y(b['z'])))
for i,node in enumerate(plan['nodes'],1):
    p=node['eye']; x,y=X(p['x']),Y(p['z'])
    draw.ellipse((x-7,y-7,x+7,y+7),fill='#087f9a',outline='white',width=2)
    svg.append(f'<circle cx="{x:.2f}" cy="{y:.2f}" r="7" fill="#087f9a" stroke="white" stroke-width="2"/>')
    text(x+10,y-9,str(i),17)

text(985,95,'Legenda',30)
rect(987,148,20,20,'#dfeaf0'); text(1018,147,'Linguagem inspirada nos videos',17)
rect(987,184,20,20,'#f2e8d8'); text(1018,183,'Ambiente inventado para o jogo',17)
text(985,235,'Nos de teleporte (altura dos olhos: 1,6 m)',17)
for i,node in enumerate(plan['nodes'],1):
    text(985,270+(i-1)*26,f'{i:02d}  {node["id"]}',17)
text(985,720,'16 nos / 15 ligacoes bidirecionais',17)
text(985,754,'Corredor: 3 m; vaos: 0,9 a 1,8 m',17)
text(985,788,'Entrada liberada pelo enigma 4362',17)
text(985,822,'Porta final: tres cartoes (etapa 09)',17)
text(985,875,'Estas conexoes sao ficticias.',20)
text(985,907,'Nao foram extraidas da planta real.',17)
text(38,1250,'Toda a planta e ficticia: os videos orientam aparencia e materiais, nao as conexoes ou medidas reais.',20)
text(38,1285,'Biblioteca, sala do professor e saida sao inventadas. Refeitorio e opcional, sem quinto puzzle.',20)
text(38,1320,'1 unidade Unity = 1 m de gameplay. Os retangulos representam areas de piso; nao sao desenho executivo.',17)
svg.append('</svg>')
(folder/'04_floorplan.svg').write_text('\n'.join(svg),encoding='utf-8')
im.save(folder/'04_floorplan.png')
(folder/'04_plan_consistency.json').write_text(json.dumps({'rooms':len(plan['rooms']), 'nodes':len(nodes),
    'edges':len(plan['edges']),'connectedIgnoringGates':True,'dimensionsAreEstimates':True},indent=2),encoding='utf-8')
print('Conceptual SVG/PNG exported; 7 areas, 16 nodes, graph connected. Physics validation is separate.')
