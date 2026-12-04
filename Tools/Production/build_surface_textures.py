"""Generate original tileable surfaces for URP from numerical noise.

Run with Python, NumPy and Pillow. No photos, downloaded textures or baked light.
Texture sample coordinates repeat on a torus. All derivatives wrap at the edge.
"""
from pathlib import Path
import json
import hashlib
import numpy as np
from PIL import Image

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT/'EscapeFaculdadeVR/Assets/_EscapeFaculdade/Art/Environment/Textures/Surface'
EVIDENCE = ROOT/'EscapeFaculdadeVR/Docs/Production/Evidence'
OUT.mkdir(parents=True, exist_ok=True)

# Material finish is visually inferred. Base colors are authored in sRGB.
SURFACES = {
    'Ochre': (1024, (186,148,110), (3,11,37,153), 3.5, .27, 0, True),
    'Grey': (1024, (161,162,157), (4,17,57,197), 3.2, .30, 0, True),
    'Plaster': (1024, (228,222,210), (6,23,88,232), 1.4, .69, 0, True),
    'Ceiling': (512, (236,234,226), (5,24,100,211), 2.5, .81, 0, True),
    'Laminate': (512, (241,239,232), (8,23,104,240), 1.2, .37, 0, False),
    'FineGrain': (512, (244,244,244), (8,32,108,223), 2.8, .54, 0, False),
    'Brushed': (512, (237,240,241), (3,13,69,215), 4.5, .37, .63, True),
    'Fabric': (512, (230,230,230), (9,23,75,194), 4.3, .78, 0, False),
    'Paper': (512, (246,246,246), (7,32,107,212), 2.0, .82, 0, False),
}


def periodic_noise(rng, size, cells_x, cells_y):
    lattice = rng.normal(size=(cells_y,cells_x)).astype(np.float32)
    xs = np.arange(size,dtype=np.float32) * cells_x / size
    ys = np.arange(size,dtype=np.float32) * cells_y / size
    ix = xs.astype(int)
    iy = ys.astype(int)
    tx,ty = xs-ix,ys-iy
    tx,ty = tx*tx*(3-2*tx),ty*ty*(3-2*ty)
    a = lattice[iy[:,None],ix[None,:]]
    b = lattice[iy[:,None],(ix[None,:]+1)%cells_x]
    c = lattice[(iy[:,None]+1)%cells_y,ix[None,:]]
    d = lattice[(iy[:,None]+1)%cells_y,(ix[None,:]+1)%cells_x]
    top = a+(b-a)*tx[None,:]
    bottom = c+(d-c)*tx[None,:]
    return (top+(bottom-top)*ty[:,None]).astype(np.float32)


def as_bytes(value):
    return np.clip(np.rint(value),0,255).astype(np.uint8)


def save(name,data,kind,records):
    path = OUT/(name+'.png')
    Image.fromarray(data).save(path,optimize=True)
    size = int(data.shape[0])
    # A single level has 4x4 blocks. ETC2 RGB stores 8 B per block,
    # while ETC2 RGBA stores 16. Account for each mip down to 1x1.
    bytes_per_block = 8 if kind=='color' else 16
    size_on_gpu=0
    edge=size
    while True:
        size_on_gpu+=((edge+3)//4)**2*bytes_per_block
        if edge==1: break
        edge//=2
    records.append({'name':name,'kind':kind,'size':size,'androidMipsBytes':size_on_gpu,
                    'pngBytes':path.stat().st_size,'sha256':hashlib.sha256(path.read_bytes()).hexdigest()})


records=[]
for index,(name,config) in enumerate(SURFACES.items()):
    size,color,levels,strength,roughness,metal,detail=config
    rng=np.random.default_rng(7261+index)
    layers=[]
    for step,count in enumerate(levels):
        across=max(2,count//13) if name=='Brushed' else count
        layers.append(periodic_noise(rng,size,across,count))
    tone = .51*layers[0]+.42*layers[1]+.33*layers[2]+.27*layers[3]
    micro = layers[3]
    if name=='Fabric':
        phase = np.arange(size)*np.pi*2/size
        weave = np.sin(72*phase[None,:])*np.sin(72*phase[:,None])
        tone += .36*weave
        micro = .55*micro + .45*weave
    base = np.asarray(color)[None,None,:]+strength*tone[:,:,None]
    save(name+'_Base',as_bytes(base),'color',records)
    if not detail:
        continue
    height = .20*layers[1]+.41*layers[2]+.48*micro
    scale={'Ochre':.07,'Grey':.065,'Plaster':.09,'Ceiling':.13,'Brushed':.055}[name]
    dx = -(np.roll(height,-1,axis=1)-np.roll(height,1,axis=1))*scale
    dy = (np.roll(height,-1,axis=0)-np.roll(height,1,axis=0))*scale
    dz = 1/np.sqrt(1+dx*dx+dy*dy)
    normal = np.stack((dx*dz,dy*dz,dz),axis=-1)
    save(name+'_Normal',as_bytes(127.5+127.5*normal),'normal',records)
    smoothness = 1-np.clip(roughness+.023*tone,0,1)
    occlusion = np.clip(1+.012*micro,.95,1)
    packed = np.stack((np.full_like(tone,metal),occlusion,np.zeros_like(tone),smoothness),axis=-1)
    save(name+'_Mask',as_bytes(255*packed),'mask',records)

bundle={'textureCount':len(records),'estimatedResidentBytesAndroidAllMips':sum(t['androidMipsBytes'] for t in records),
        'origin':'Original periodic value-noise textures. Reference colors estimated from supplied videos.','textures':records}
(EVIDENCE/'07_texture_budget.json').write_text(json.dumps(bundle,indent=2),encoding='utf-8')
print(f"{len(records)} original maps; {bundle['estimatedResidentBytesAndroidAllMips']} bytes estimated in Android ETC2 with mips.")
