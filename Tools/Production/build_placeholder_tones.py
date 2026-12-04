"""Create original, short placeholder UI tones for the campaign."""
from pathlib import Path
import math
import struct
import wave

root = Path(__file__).resolve().parents[2]
out = root/'EscapeFaculdadeVR/Assets/_EscapeFaculdade/Audio/Prototype'
out.mkdir(parents=True,exist_ok=True)
rate = 22050
for name,notes in {'Unlock': (440,660),'Denied': (240,196),'Card': (523,784,1046)}.items():
    samples = bytearray()
    n = int(.102*rate)
    for hz in notes:
        for index in range(n):
            time = index/rate
            envelope = min(1,index/(rate*.007))*min(1,(n-index)/(rate*.036))
            value = math.sin(math.tau*hz*time)*envelope*.23
            samples.extend(struct.pack('<h',round(value*32767)))
    with wave.open(str(out/(name+'.wav')),'wb') as clip:
        clip.setparams((1,2,rate,0,'NONE','not compressed'))
        clip.writeframes(samples)
