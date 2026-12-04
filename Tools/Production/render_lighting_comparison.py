"""Lay out existing Unity screenshots for review. No source image is modified."""
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont

root = Path(__file__).resolve().parents[2]
evidence = root/'EscapeFaculdadeVR/Docs/Production/Evidence'
rooms = [('sala','Sala inicial'),('corredor','Corredor'),('laboratorio','Laboratório'),
         ('biblioteca','Biblioteca'),('professor','Sala do professor'),
         ('refeitorio','Refeitório'),('saida','Saída')]

for page,rows in enumerate((rooms[:4],rooms[4:]),start=1):
    canvas=Image.new('RGB',(1320,75+405*len(rows)),'#22252b')
    draw=ImageDraw.Draw(canvas)
    font=ImageFont.truetype('C:/Windows/Fonts/arial.ttf',26)
    draw.text((20,18),'Iluminação normal',font=font,fill='white')
    draw.text((667,18),'Suspense · conforto padrão',font=font,fill='white')
    for row,(slug,label) in enumerate(rows):
        y=65+row*405
        draw.text((20,y),label,font=font,fill='white')
        for index,mode in enumerate(('normal','suspense')):
            source=evidence/f'10_{mode}_{slug}.png'
            picture=Image.open(source).convert('RGB')
            picture.thumbnail((635,355),Image.Resampling.LANCZOS)
            canvas.paste(picture,(20+647*index,y+34))
    canvas.save(evidence/f'10_comparacao_{page}.jpg',quality=91)
