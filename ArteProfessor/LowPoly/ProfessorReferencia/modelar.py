# Blender 5.2 | Professor do EscapeFaculdadeVR.
import bpy
import math
import random
from pathlib import Path
import numpy as np
from mathutils import Vector

ROOT = Path(__file__).resolve().parent
REF = ROOT / 'Referencia.png'
SCALE = 1.79 / 945
OX = 497
OY = 1112
GROUND = 977
sc = bpy.data.scenes.new('Professor | modelagem a partir da prancha')
bpy.context.window.scene = sc
hero = bpy.data.collections.new('Professor')
sc.collection.children.link(hero)
items = []

def xyz(p):
    x, y, row = p
    return ((x-OX)*SCALE, (y-OY)*SCALE, (GROUND-row)*SCALE)

def linear(x):
    return ((x+.055)/1.055)**2.4 if x>.04045 else x/12.92

def clay(name, rgb, rough=.85):
    a = bpy.data.materials.new(name)
    a.use_nodes = True
    base = tuple(linear(i/255) for i in rgb)
    a.diffuse_color = (*base,1)
    p = next(n for n in a.node_tree.nodes if n.type=='BSDF_PRINCIPLED')
    p.inputs['Base Color'].default_value = a.diffuse_color
    p.inputs['Roughness'].default_value = rough
    return a

olive = clay('Oliva', (121,113,64))
olive_edge = clay('Gola e bainhas', (103,97,58))
jeans = clay('Grafite', (62,60,63))
jeans_dark = clay('Costura grafite', (53,51,55))
skin = clay('Pele braços', (225,154,110))
skin_shadow = clay('Concha da orelha', (166,92,59))
hairmat = clay('Castanho café', (75,57,45))
lockmat = clay('Castanho mechas', (86,64,48))
lockdark = clay('Castanho sombra', (63,47,37))
acetato = clay('Acetato escuro', (36,28,23), .45)
canvas = clay('Lona preta', (42,39,40))
trim = clay('Borracha clara', (212,205,191))
laces = clay('Cadarço', (228,219,205))
outsole = clay('Friso de borracha', (68,61,55))
beardmat = clay('Barba castanha', (93,55,35))

def mesh(name, vv, ff, materials, group, assignments=None, uv=None):
    data = bpy.data.meshes.new(name)
    data.from_pydata([xyz(v) for v in vv], [], ff)
    data.update()
    ob = bpy.data.objects.new(name, data)
    hero.objects.link(ob)
    for mat in materials:
        data.materials.append(mat)
    if assignments:
        for f, idx in zip(data.polygons, assignments):
            f.material_index = idx
    if uv:
        layer = data.uv_layers.new(name='UV')
        layer.data.foreach_set('uv', np.array(uv,'f').ravel())
    items.append((ob,group))
    return ob

def stitch(vv, ff, rings, N, skip=(), variation=True):
    for i in range(rings-1):
        for j in range(N):
            if (i,j) in skip:
                continue
            a,b = i*N+j, i*N+(j+1)%N
            c,d = a+N,b+N
            if variation and (i+j)%2:
                ff += [(a,b,c),(b,d,c)]
            else:
                ff += [(a,b,d),(a,d,c)]

def vertical(rows, N=12, detail=0, start=0):
    vv=[]
    for i, (z,cx,width,front,back) in enumerate(rows):
        cy=(front+back)/2; rd=(back-front)/2
        for j in range(N):
            a=2*math.pi*j/N+start
            amount = detail*math.sin(27*i+19*j)
            vv.append((cx+(width+amount)*math.sin(a),cy-(rd+amount*.65)*math.cos(a),z))
    return vv

def wrap(name, rows, mat, group, N=12, detail=0, bands=()):
    v=vertical(rows,N,detail)
    f=[]
    stitch(v,f,len(rows),N)
    # Winding follows the rest of the tube.
    f.extend([tuple(reversed(range(N))),tuple(range(len(v)-N,len(v)))])
    mats = mat if isinstance(mat,list) else [mat]
    ids = [int(i//(2*N) in bands) for i in range(len(f))] if bands else None
    return mesh(name,v,f,mats,group,ids)

def long_arm(s, rows, name, mat, group, N=10, cap_start=False):
    vv=[]
    for d,y,z,depth,height in rows:
        for j in range(N):
            a=2*math.pi*j/N
            vv.append((OX+s*d,y-depth*math.cos(a),z-height*math.sin(a)))
    ff=[]
    stitch(vv,ff,len(rows),N)
    ff.append(tuple(range(len(vv)-N,len(vv))))
    if cap_start:
        ff.append(tuple(reversed(range(N))))
    if s<0:
        ff=[tuple(reversed(f)) for f in ff]
    return mesh(name,vv,ff,[mat],group)

# The collar and sleeves are continuations of the same shirt mesh, with open cuffs.
shirt_rows=[(196,497,40,1077,1162),(210,497,76,1073,1164),(221,497,108,1064,1171),
    (248,497,109,1054,1182),(287,497,105,1045,1182),(334,496,84,1044,1172),
    (406,496,82,1044,1159),(459,497,89,1043,1170),(485,497,93,1042,1175),
    (489,497,92,1043,1175)]
N=16
v=vertical(shirt_rows,N,1.6);f=[];m=[]
for i in range(2,len(shirt_rows)):
    for j in range(N):
        k=i*N+j;x,y,z=v[k]
        displacement=2.6*math.sin(i*3.82+j*2.5)
        v[k]=(x,y+displacement,z+displacement*1.65)
for j in range(N):
    x,y,z=v[j]
    v[j]=(x,y,z+17*max(0,math.cos(2*math.pi*j/N))**.7)
    x,y,z=v[N+j]
    v[N+j]=(x,y,z+14*max(0,math.cos(2*math.pi*j/N))**.7)
holes={(i,j%N) for i in (2,3) for mid in (4,12) for j in range(mid-2,mid+2)}
stitch(v,f,len(shirt_rows),N,holes)
m.extend([0]*len(f))
def attach(loop,pts,slot=0):
    new=list(range(len(v),len(v)+len(pts)));v.extend(pts)
    for index in range(len(loop)):
        j=(index+1)%len(loop)
        f.extend([(loop[index],loop[j],new[j]),(loop[index],new[j],new[index])])
        m.extend([slot,slot])
    return new
rim=[(497+(x-497)*.84,1119+(y-1119)*.86,z+2.0) for x,y,z in v[:N]]
attach(list(range(N)),rim,1)
for side,mid in [(1,4),(-1,12)]:
    cols=list(range(mid-2,mid+3))
    coords=[(2,k) for k in cols]+[(3,cols[-1]),(4,cols[-1])]
    coords += [(4,k) for k in reversed(cols[:-1])]+[(3,cols[0])]
    edge=[i*N+j for i,j in coords]
    angles=[math.atan2((v[i][2]-254)/34,(v[i][1]-1117)/41) for i in edge]
    cuff=[(497+side*(147-4*math.sin(t)),1117+41*math.cos(t),255+32*math.sin(t)) for t in angles]
    end=attach(edge,cuff)
    lip=[(x+side*2,1117+(y-1117)*.91,255+(z-255)*.91) for x,y,z in cuff]
    inner_edge=attach(end,lip,1)
    lining=[(x-side*6,1118+(y-1117)*.58,255+(z-255)*.58) for x,y,z in lip]
    attach(inner_edge,lining,1)
mesh('Camiseta',v,f,[olive,olive_edge],'shirt',m)
neck_skin=clay('Pele do pescoço',(208,139,97))
neck=wrap('Pescoço',[(171,497,27,1078,1151),(193,497,32,1083,1153),
    (210,497,34,1084,1154),(227,497,37,1082,1157)],neck_skin,'neck',N=14)
for polygon in neck.data.polygons:
    polygon.use_smooth=True
for side in (-1,1):
    label=' E' if side>0 else ' D'
    long_arm(side,[
        (142,1118,255,34,24),(164,1118,256,32,24),(207,1117,254,28,22),
        (243,1116,256,25,19),(270,1116,258,27,19),
        (307,1116,259,24,15),(339,1115,259,18,12),(357,1114,260,16,10)],
        'Braço'+label,skin,'arm',N=12)
    long_arm(side,[(350,1115,260,15,10),(373,1114,260,20,9),(386,1113,261,21,7)],
        'Palma'+label,skin,'hand',N=10)
    for j,(delta,length) in enumerate([(-15,31),(-5,41),(5,39),(15,31)]):
        k=380+(4 if j in (1,2) else 0)
        y=1114+delta
        long_arm(side,[(k,y,261,5.5,6),(k+length*.56,y+1,263,4.5,4.5),
                       (k+length,y+2,265,3,3),(k+length+2,y+2,265,1,1)],
            'Dedo '+str(j)+label,skin,'hand',N=6,cap_start=True)
    long_arm(side,[(354,1099,264,7,7),(365,1091,270,6.5,6),
        (375,1085,276,5.5,4.5),(385,1081,278,2,2)],
        'Polegar'+label,skin,'hand',N=7,cap_start=True)

# One trouser surface, with a shared crotch seam and separate leg openings.
N=24
waist=[(481,497,79,1049,1167),(492,497,89,1050,1171),(520,497,90,1057,1168)]
v=vertical(waist,N,1.2);f=[];m=[]
stitch(v,f,len(waist),N);m.extend([0]*len(f))
base=(len(waist)-1)*N
for j in range(N):
    x,y,z=v[base+j];v[base+j]=(x,y,z+7*abs(math.cos(2*math.pi*j/N))**3)
seam=[]
for y,z in [(1068,532),(1086,541),(1109,548),(1134,542),(1153,533)]:
    seam.append(len(v));v.append((497,y,z))
leg_rows=[
    (552,51,43,1058,1162),(615,55,39,1065,1156),(681,62,36,1072,1156),
    (701,61,34,1077,1156),(733,66,34,1088,1166),(780,69,35,1092,1168),
    (830,70,29,1094,1165),(852,70,29,1092,1167),(857,69,34,1090,1172),
    (877,69,30,1095,1167),(904,68,26,1098,1163),(910,68,25,1099,1161)]
for side in (-1,1):
    if side>0:
        loop=list(range(base,base+N//2+1))+list(reversed(seam))
    else:
        loop=list(range(base+N//2,base+N))+[base]+seam
    center=497+side*48
    angles=[math.atan2((v[i][0]-center)/44,-(v[i][1]-1112)/55) for i in loop]
    for k,(z,x,r,front,back) in enumerate(leg_rows):
        mid=(front+back)/2
        rd=(back-front)/2
        ids=list(range(len(v),len(v)+len(loop)))
        for j,t in enumerate(angles):
            wr=(1.2+1.6*int(k in (2,3,7,8,9)))*math.sin(5*t+3*k)
            bend=(1.1+3*int(k in (2,3,7,8,9)))*math.sin(3*t+1.6*k)
            v.append((497+side*x+(r+wr)*math.sin(t),mid-(rd+wr*.65)*math.cos(t),z+bend))
        for j in range(len(loop)):
            l=(j+1)%len(loop)
            faces=[(loop[j],loop[l],ids[l]),(loop[j],ids[l],ids[j])] if (k+j)%2 else [(loop[j],loop[l],ids[j]),(loop[l],ids[l],ids[j])]
            f.extend(faces);m.extend([int(k in (8,11))]*2)
        loop=ids
mesh('Calça',v,f,[jeans,jeans_dark],'leg',m)
# All shoe pieces are merged to the same skinned renderer after material assignment.
for side in (-1,1):
    cx=OX+side*88
    shoe=lambda y,w,f,b:(y,cx,w,f,b)
    wrap('Solado'+str(side),[shoe(977,37,1019,1172),shoe(975,42,1019,1174),
        shoe(961,43,1020,1174),shoe(956,42,1022,1172)],trim,'shoe',N=14)
    wrap('Friso'+str(side),[shoe(961,42.7,1020,1174),shoe(958,43,1021,1174)],outsole,'shoe',N=14)
    wrap('Lona'+str(side),[shoe(958,42,1023,1172),shoe(949,40,1023,1170),
        shoe(938,35,1038,1169),shoe(928,29,1055,1168),shoe(917,25,1071,1166),
        shoe(909,23,1098,1162)],canvas,'shoe',N=14)

def stroke(name, points, radius, mat, group, closed=False, N=6):
    vertices=[]; faces=[]
    pts=[Vector(p) for p in points]
    for j,p in enumerate(pts):
        left=pts[(j-1)%len(pts)] if closed or j>0 else p
        right=pts[(j+1)%len(pts)] if closed or j<len(pts)-1 else p
        axis=(right-left).normalized()
        radial=axis.cross(Vector((0,1,0))).normalized()
        if radial.length_squared<.01:radial=axis.cross(Vector((1,0,0))).normalized()
        up=axis.cross(radial).normalized()
        for k in range(N):
            a=2*math.pi*k/N
            vertices.append(p+radius*(radial*math.cos(a)+up*math.sin(a)))
    if closed:
        vertices.extend(vertices[:N])
    stitch(vertices,faces,len(vertices)//N,N,variation=False)
    if not closed:
        faces.extend([list(reversed(range(N))),list(range(len(vertices)-N,len(vertices)))])
    return mesh(name,vertices,faces,[mat],group)

for side in (-1,1):
    cx=OX+side*88
    for j in range(6):
        z=942-j*4.1
        y=float(np.interp(z,[909,917,928,938,949],[1098,1071,1055,1038,1023]))
        stroke('Cadarço',[(cx-17,y+4,z+.3),(cx,y-2,z-1.0),(cx+17,y+4,z+.6)],1.8,laces,'shoe')
    for edge in (-1,1):
        stroke('Faixa lateral',[(cx+edge*38,1042,945),(cx+edge*35,1064,943),
               (cx+edge*32,1085,937),(cx+edge*31,1122,932),(cx+edge*33,1153,933)],
               2.2,trim,'shoe')

# Face shell: frontal silhouette and nose/jaw depth from the two views.
face_rows=[
 (57,497,24,1089,1150),(66,496,38,1077,1164),(77,496,45,1071,1172),
 (89,496,45,1069,1177),(100,496,46,1066,1180),(110,496,46,1067,1181),
 (119,497,45,1068,1180),(127,497,44,1069,1176),(135,497,43,1065,1174),
 (142,497,42,1064,1170),(150,497,41,1062,1165),(159,497,40,1065,1159),
 (167,497,34,1061,1152),(175,497,24,1059,1143),(181,497,12,1065,1129),
 (183,497,3,1087,1108)]
rows=np.array(face_rows,float)
def gauss(x,w):return math.exp(-(x/w)**2)

def facepos(row, theta):
    cx,r,f,b=[float(np.interp(row, rows[:,0], rows[:,i])) for i in range(1,5)]
    c=math.cos(theta); xx=r*math.sin(theta)
    # Flatten the facial plane enough for rectangular glasses to sit across it.
    half_depth=(b-f)/2
    y=(f+b)/2-half_depth*math.copysign(abs(c)**.71,c)
    if c > 0:
        orbital=gauss(abs(xx)-19,9.4)
        y+=3.3*orbital*gauss(row-114,5.2)
        y-=2.6*orbital*gauss(row-106,4.1)
        y-=2.2*gauss(abs(xx)-29,11)*gauss(row-132,10)
        y-=4.7*gauss(xx,5.1)*gauss(row-121,13.6)
        y-=13.4*gauss(xx,7.7)*gauss(row-133.3,6.9)
        y-=2.7*gauss(abs(xx)-6,2.4)*gauss(row-136,3.8)
        y-=2.7*gauss(xx,18)*gauss(row-151,3.9)
        y+=1.2*gauss(xx,16)*gauss(row-157,2.8)
        y-=2.0*gauss(xx,17)*gauss(row-168,7.9)
    return (cx+xx, y, row)

def surface_depth(x, row):
    center,radius=np.interp(row, rows[:,0], rows[:,1]),np.interp(row, rows[:,0], rows[:,2])
    return facepos(row,math.asin(max(-.994,min(.994,(x-center)/radius))))[1]

# Remove acetate before sampling the remaining skin and lip colors.
pic=bpy.data.images.load(str(REF),check_existing=True)
iw,ih=pic.size
raw=np.empty(iw*ih*4,dtype=np.float32)
pic.pixels.foreach_get(raw)
raw=raw.reshape(ih,iw,4)

left_rim=[(456.7,110.2),(459,107.8),(469,107.4),(480,108),(488.5,110),
    (489,114.5),(486,124.3),(482.5,128),(472,129.2),(462.3,127.1),(458.4,121.8)]
right_rim=[(501.1,110.1),(505,108.5),(514,107.9),(529.2,107.5),(533,110),
    (533.2,118.3),(530.8,125),(526.8,128.7),(517.5,129.2),(508.1,127.7),(504.3,123.1)]
bridge=[(487.9,112),(495,111.2),(501.8,112.5)]
temples=[([(452,112),(457,110)],2.8), ([(532,110),(542,112)],2.8)]
profile_rim=[(1064.3,110),(1069.9,109.8),(1075.5,111.7),(1076.6,119.5),
    (1075.5,126.4),(1073.5,130.5),(1069.9,131.2),(1067,129.2),(1065,121)]

def remove_frames(paths, rect):
    x0,y0,width,height=rect
    yy,xx=np.mgrid[y0:y0+height,x0:x0+width]
    colors=raw[ih-1-yy,xx,:3].copy()
    alpha=np.zeros((height,width),dtype=np.float32)
    for points,radius in paths:
        for (ax,ay),(bx,by) in zip(points,points[1:]):
            proj=np.clip(((xx-ax)*(bx-ax)+(yy-ay)*(by-ay))/((bx-ax)**2+(by-ay)**2),0,1)
            distance=np.hypot(xx-ax-(bx-ax)*proj, yy-ay-(by-ay)*proj)
            alpha=np.maximum(alpha,np.clip((radius+.65-distance)/1.3,0,1))
    mask=alpha>.08
    # Diffuse from the intact neighboring pixels without transporting glass tint.
    filled=colors.copy()
    filled[mask]=np.median(colors[~mask],axis=0)
    for _ in range(70):
        averages=(np.roll(filled,1,0)+np.roll(filled,-1,0)+np.roll(filled,1,1)+np.roll(filled,-1,1))*.25
        filled[mask]=averages[mask]
    raw[ih-1-yy,xx,:3]=colors*(1-alpha[...,None])+filled*alpha[...,None]

remove_frames([(left_rim+[left_rim[0]],2.0),(right_rim+[right_rim[0]],2.0),(bridge,2.6),*temples],
    (445,101,103,34))
remove_frames([(profile_rim+[profile_rim[0]],2.6), ([(1058,113),(1065,111),(1074,111),(1097,113),(1129,116),(1136,115)],3.0)],
    (1048,102,95,38))

def sample(x,y):
    x=np.clip(x,0,iw-1.001); y=np.clip(ih-1-y,0,ih-1.001)
    ix=x.astype(int);iy=y.astype(int);fx=(x-ix)[...,None];fy=(y-iy)[...,None]
    return (raw[iy,ix,:3]*(1-fx)+raw[iy,ix+1,:3]*fx)*(1-fy)+(raw[iy+1,ix,:3]*(1-fx)+raw[iy+1,ix+1,:3]*fx)*fy

W,H=1024,512
skin_width=W-64
tt=np.linspace(-math.pi,math.pi,skin_width)
zz=np.linspace(rows[0,0],rows[-1,0],H)
xx=np.zeros((H,skin_width));yy=xx.copy()
for rr,z in enumerate(zz):
    coords=np.array([facepos(z,t) for t in tt])
    xx[rr],yy[rr]=coords[:,:2].T
Z=np.broadcast_to(zz[:,None],xx.shape)
front=sample(xx,Z)

def ramp(value, low, high):
    t=np.clip((value-low)/(high-low),0,1)
    return t*t*(3-2*t)

# Align the visible profile features and limit the photo sampling to the
# facial plane. The temple and ear are represented independently.
prof_row=np.interp(Z,[65,106,116,134,151,174,183],[67,108,117,134,151,175,182])
prof_x=np.clip(yy,1055,1114)
profile=sample(prof_x,prof_row)
c=np.cos(tt)[None,:]
side_color=np.broadcast_to(np.array([.73,.425,.265]),front.shape)
side_beard=np.broadcast_to(np.array([.237,.127,.065]),front.shape)
cheek_line=149. -18.*ramp(yy,1094,1124)
beard_edge=ramp(Z,cheek_line-4,cheek_line+8)*(1-ramp(yy,1119,1142))*ramp(Z,130,140)
brush=.89+.09*np.sin(xx*10.2+Z*5.4)+.04*np.sin(xx*6.7-Z*13.7)
side=(side_color*(1-beard_edge[...,None])+side_beard*beard_edge[...,None])*brush[...,None]**beard_edge[...,None]
profile_mix=(1-ramp(yy,1088,1110))*ramp(c,-.22,.43)
profile=side*(1-profile_mix[...,None])+profile*profile_mix[...,None]
base=side_color
def clean(view):
    return 1.-ramp(view[:,:,2]-view[:,:,0],.015,.10)

wf=ramp(c,.32,.72)*clean(front)
wp=ramp(c,-.62,.05)*clean(profile)
pixel=(base*(1-wp[...,None])+profile*wp[...,None])*(1-wf[...,None])+front*wf[...,None]
pixel=np.clip(pixel*[.94,.97,1.00],0,1)
# Replace the projected eyes, brows and facial hair with a continuous skin
# tone. Keep the nose, cheek highlights and lips from the approved portrait.
distance=np.abs(xx-496)
orbital_mask=(1-ramp(distance,33,44))*ramp(Z,91,103)*(1-ramp(Z,121,134))
lower_mask=ramp(Z,133,146)
lip_window=(1-ramp(distance,13,21))*ramp(Z,145,150)*(1-ramp(Z,155,160))*ramp(c,.7,.95)
mask=np.maximum(orbital_mask,lower_mask*(1-lip_window))
skin_base=np.array([232,164,121])/255
pixel=pixel*(1-mask[...,None])+skin_base*mask[...,None]
# Undercoat behind the ear joins the short beard to the scalp at the nape.
turn=np.abs(tt)[None,:]
rear_line=np.interp(turn,[1.52,1.65,1.76,1.88,2.04,2.25,2.50,2.78,math.pi],
                        [123,116,118,138,149,157,164,168,170])
undercoat=ramp(turn,1.48,1.88)*ramp(Z,rear_line+1,rear_line+7)
pixel=pixel*(1-undercoat[...,None])+np.array([104,72,49])/255*undercoat[...,None]
# Reserve padded, constant-color swatches on the same texture for the
# sculpted features. The head needs no additional runtime material slots.
swatches={
    'sclera':(204,184,160),'iris edge':(63,48,34),'iris':(97,71,44),
    'pupil':(36,29,25),'tear':(185,117,87),'upper lid':(209,142,102),
    'lower lid':(231,163,119),'lash':(103,70,50),'brow':(88,59,40),
    'hair base':(97,65,42),'hair mid':(115,78,48),'hair light':(130,89,56),
    'hair shade':(84,56,39),'glint':(237,220,193)}
atlas=np.ones((H,W,4),dtype='f')
atlas[:,:skin_width,:3]=pixel
swatch_uv={}
for i,(name,rgb) in enumerate(swatches.items()):
    x=skin_width+32*(i%2)
    y=64*(i//2)
    atlas[y:y+64,x:x+32,:3]=np.array(rgb)/255
    swatch_uv[name]=((x+16)/W,(y+32)/H)
# A short transition from stubble into the beard's denser planes.
for y in range(64):
    for x in range(64):
        grain=math.sin(x*.92+y*.05)*.026+math.sin(x*2.31-y*.09)*.016
        density=float(np.clip((y+2)/48+grain,0,1))
        atlas[448+y,skin_width+x,:3]=(skin_base*(1-density)+np.array([100,68,45])/255*density)
img=bpy.data.images.new('Professor_Rosto_Bake',W,H,alpha=False)
img.pixels.foreach_set(atlas.ravel())
img.filepath_raw=str(ROOT/'Professor_Rosto_Bake.png');img.file_format='PNG';img.save();img.pack()
portrait=clay('Rosto da referência',(220,155,112))
t=portrait.node_tree.nodes.new('ShaderNodeTexImage');t.image=img
p=next(n for n in portrait.node_tree.nodes if n.type=='BSDF_PRINCIPLED')
portrait.node_tree.links.new(t.outputs['Color'],p.inputs['Base Color'])
N=64
dense=np.linspace(rows[0,0],rows[-1,0],46)
v=[facepos(z,-math.pi+2*math.pi*j/N) for z in dense for j in range(N)]
f=[];u=[]
for i in range(len(dense)-1):
    for j in range(N):
        a,b=i*N+j,i*N+(j+1)%N
        for inds,uvs in [((a,b,b+N),((j,i),(j+1,i),(j+1,i+1))),
                         ((a,b+N,a+N),((j,i),(j+1,i+1),(j,i+1)))]:
            f.append(inds);u.extend(((.5+(skin_width-1)*k/N)/W,r/(len(dense)-1)) for k,r in uvs)
for rr in (0,len(dense)-1):
    f.append(tuple(rr*N+j for j in (reversed(range(N)) if rr==0 else range(N))))
    u.extend([(0.5,rr/(len(dense)-1))]*N)
face=mesh('Cabeça',v,f,[portrait],'head',uv=u)
for poly in face.data.polygons:poly.use_smooth=True

def feature(name,verts,faces,colors):
    uv=[]
    for poly,color in zip(faces,colors):
        uv.extend([swatch_uv[color]]*len(poly) if isinstance(color,str) else color)
    ob=mesh(name,verts,faces,[portrait],'head',uv=uv)
    relief_meshes.add(ob)
    return ob

relief_meshes=set()

def eye(side):
    # One convex almond-shaped corneal surface, clipped by two modeled lids.
    # Concentric color boundaries follow its curvature and meet the lids
    # directly even where they occlude the iris.
    cx=496+side*19.5
    cz=114.7
    def depth(dx,dz):
        curvature=max(0,1-(dx/10.2)**2-(dz/9)**2)**.5
        return surface_depth(cx+dx,cz+dz)-.85-3.8*curvature
    verts=[];faces=[];colors=[]
    def vertex(dx,dz,d):
        verts.append((cx+dx,d,cz+dz))
        return len(verts)-1
    def add_face(indices,color):
        distinct=list(dict.fromkeys(indices))
        if len(distinct)>=3:
            faces.append(distinct);colors.append(color)
    def connect(a,b,color):
        for j in range(len(a)):
            k=(j+1)%len(a)
            add_face([a[j],a[k],b[k],b[j]],color)
    outline=[]
    for j in range(32):
        angle=2*math.pi*j/32
        h=math.sin(angle); w=math.cos(angle)
        dx=8.65*w
        dz=(2.95 if h>0 else 2.05)*h*(1-.28*abs(w))-.68*side*w
        outline.append((dx,dz))
    prev=[vertex(0,0,depth(0,0))]*len(outline)
    for radius,color in [(1.65,'pupil'),(3.28,'iris'),(3.74,'iris edge'),(12,'sclera')]:
        rim=[]
        for j,(dx,dz) in enumerate(outline):
            t=min(1.,radius/math.hypot(dx,dz))
            x,z=t*dx,t*dz
            rim.append(prev[j] if (x+cx,depth(x,z),z+cz)==verts[prev[j]] else vertex(x,z,depth(x,z)))
        connect(prev,rim,color)
        prev=rim
    # Rolled margins and broad orbital planes taper into the facial shell.
    rims=[[],[],[]]
    for j,(dx,dz) in enumerate(outline):
        h=math.sin(2*math.pi*j/len(outline))
        for n,(width,height,projection) in enumerate([(1.06,.55,3.45),(1.16,1.85,1.95),(1.38,4.2,-.55)]):
            x=dx*width
            z=dz+h*height
            rims[n].append(vertex(x,z,surface_depth(cx+x,cz+z)-projection*(.25+.75*abs(h))))
    for n,rim in enumerate(rims):
        for j in range(len(rim)):
            k=(j+1)%len(rim)
            upper=j>=len(rim)//2
            color='lash' if upper and n==0 else 'upper lid' if upper else 'lower lid'
            add_face([prev[j],prev[k],rim[k],rim[j]],color)
        prev=rim
    # Small corneal catchlight only, placed on the same convex surface.
    dot=[]
    for j in range(7):
        a=2*math.pi*j/7
        x=-.92+.40*math.cos(a);z=-1+.40*math.sin(a)
        dot.append(vertex(x,z,depth(x,z)-.12))
    add_face(dot,'glint')
    feature('Olho e pálpebras',verts,faces,colors)

def facial_ridge(name,side,sections,color,shade):
    # Cross-sections along a tapered brow or moustache. Ends and both
    # edges enter the skin, while the central plane catches the light.
    verts=[];faces=[];colors=[]
    for dx,z,width,projection in sections:
        x=496+side*dx
        for offset,relief in [(-1,-.45),(-.32,projection),(.42,projection*.78),(1,-.45)]:
            row=z+offset*width
            verts.append((x,surface_depth(x,row)-relief,row))
    for i in range(len(sections)-1):
        for j in range(3):
            a=i*4+j
            faces.append([a,a+4,a+5,a+1])
            colors.append(shade if j==2 else color)
    feature(name,verts,faces,colors)

for side in (-1,1):
    eye(side)
    facial_ridge('Sobrancelha',side,[(6,108.6,.6,.5),(9,107.4,2.2,2),
        (17,105.3,2.5,2.6),(24,104.5,2.1,2.3),(29,105,1.45,1.4),(34,106,.35,.4)],'brow','hair shade')
    facial_ridge('Bigode',side,[(.15,144.7,1.55,.8),(3,144.6,2.55,2.1),
        (8,144.8,2.75,2.8),(14,146,2.55,2.45),(18,148.5,2.1,1.8),
        (20.3,151.5,1.55,1.5),(21,154.4,1.35,1.15),
        (21,157.9,1.25,.95),(20.8,160.6,.55,.65)],'hair mid','hair base')

# A fitted beard shell wraps from one sideburn under the chin to the other.
# Measure its top edge along the cheeks and let the underside turn back
# into the submental plane, so its thickness also reads in profile.
angles=[0,.14,.31,.48,.63,.81,1.00,1.20,1.38,1.52,math.pi/2,1.65,1.76,1.88,2.04,2.25,2.50,2.78,math.pi]
top=[163,163.6,164,160,155,152,149,144,136,123,120,116,118,138,149,157,164,168,170]
# Closely track the curvature behind the ears. Sparse triangles cut through
# the base shell around the turn between cheek and nape.
more_angles=sorted(set(angles)|set(np.linspace(1.38,math.pi,42)))
top=list(np.interp(more_angles,angles,top))
angles=more_angles
bottom=[182.94]*len(angles)
angles=[-t for t in reversed(angles[1:])]+angles
top=top[:0:-1]+top
bottom=bottom[:0:-1]+bottom
verts=[];faces=[];colors=[]
bands=[(0,.08),(.12,.65),(.37,1.7),(.66,2.6),(.86,2.4),(1,1.05),(1,-.65)]
for i,(angle,start,end) in enumerate(zip(angles,top,bottom)):
    for k,(t,lift) in enumerate(bands):
        jitter=.022 if abs(angle)<1.38 else .001
        a=angle+jitter*math.sin(i*7+k*2)*math.sin(math.pi*t)
        row=start+(end-start)*t
        x,y,z=facepos(row,a)
        taper=min(1,(end-start)/10)
        lift*=taper
        if abs(angle)>1.38 and k<len(bands)-1:
            lift+=1.1*min(1,(abs(angle)-1.38)/.24)
        verts.append((x+math.sin(a)*lift,y-math.cos(a)*lift,z+lift*t*max(0,math.cos(a))))
for i in range(len(angles)-1):
    for k in range(len(bands)-1):
        a=i*len(bands)+k;b=a+len(bands)
        faces.extend([(a,b,b+1),(a,b+1,a+1)])
        tone=('hair mid','hair base','hair mid','hair light')[(i*7+k*3)%4]
        if k<3:
            def beard_uv(column,band):
                return ((skin_width+4+(column%3)*27)/W,(448+3+[0,24,44,57][band])/H)
            u0,u1=beard_uv(i,k),beard_uv(i+1,k)
            v0,v1=beard_uv(i,k+1),beard_uv(i+1,k+1)
            colors.extend([[u0,u1,v1],[u0,v1,v0]])
        else:
            colors.extend([tone,'hair shade' if k>=4 else tone])
feature('Barba facetada',verts,faces,colors)
facial_ridge('Pelos sob o lábio',1,[(-4.9,159.6,.45,.25),(-3.1,160.1,1.2,.8),
    (-.4,161.1,2,1.45),(2.1,160.5,1.55,1.1),(4.6,159.7,.5,.35)],'hair mid','hair base')

# Compatible flat-sided acetate. The rims sit in front of the eyelid plane,
# taper around the temple, and leave the bridge clear of the nose geometry.
def frame_path(outline):
    return [(x,surface_depth(x,row)-4.9-2.0*gauss(abs(x-OX)-21,17),row) for x,row in outline]

def softened(points):
    result=[]
    for p,q in zip(points, points[1:]+points[:1]):
        result.extend([tuple(.77*a+.23*b for a,b in zip(p,q)),
                       tuple(.23*a+.77*b for a,b in zip(p,q))])
    return result

for outline in (left_rim,right_rim):
    stroke('Aro retangular',frame_path(softened(outline)),1.50,acetato,'head',closed=True,N=6)
stroke('Ponte nasal',frame_path(bridge),1.71,acetato,'head',N=7)

ear_color=clay('Pele das orelhas',(214,145,105))
ear_inner=clay('Concha sombreada',(155,89,65))
for side in (-1,1):
    # Outline, recessed concha and back attach to the head over the same contour.
    ev=[];ef=[];em=[]
    for depth,scale in [(43.6,.93),(47.6,1.0),(51.2,.70),(49.0,.33),(45.7,.17)]:
        for y,z in [(1135,116),(1142,116),(1149,121),(1148,129),(1144,137),
                    (1137,145),(1133,145),(1128,138),(1127,126),(1130,120)]:
            ny=1138+(y-1138)*scale
            nz=130+(z-130)*scale
            rim=depth+1.7*gauss(nz-126,8)-1.1*gauss(nz-142,4)
            ev.append((OX+side*rim,ny,nz))
    stitch(ev,ef,5,10)
    ef.append(tuple(range(40,50)))
    em=[int(43<=i<=64) for i in range(len(ef))]
    mesh('Orelha',ev,ef,[ear_color,ear_inner],'head',em)
    q=lambda x,y,z:(OX+side*x,y,z)
    join=(456.7,110.2) if side<0 else (533.0,110.0)
    stroke('Haste',[frame_path([join])[0],q(47,1095,111),q(49.4,1120,113),
          q(51.5,1136,114),q(50,1143,121)],1.55,acetato,'head')
# A geometric fringe and separate broad swept locks, formed as tapered convex ribbons.
def lock(name, coords, widths, heights, material):
    v=[];f=[];N=5
    for i,(p,width,height) in enumerate(zip(coords,widths,heights)):
        before=Vector(coords[max(i-1,0)]);after=Vector(coords[min(i+1,len(coords)-1)])
        tangent=(after-before).normalized()
        side=tangent.cross(Vector((0,0,1))).normalized()
        if side.length_squared<.01:side=Vector((1,0,0))
        # The central vertices form deliberately angled ridges across the quiff.
        for j in range(N):
            a=2*math.pi*j/N
            v.append(Vector(p)+side*width*math.sin(a)+Vector((0,0,height*math.cos(a))))
    stitch(v,f,len(coords),N)
    f.extend([tuple(reversed(range(N))),tuple(range(len(v)-N,len(v)))])
    return mesh(name,v,f,[material],'head')
# Scalp cap is cut higher at the forehead and lower at the nape.
v=[];f=[];N=28
for i,(rz,rx,ry) in enumerate([(38,2,4),(41,26,43),(50,43,54),(63,49,61),(76,53,65),(90,53,65),(113,51,62)]):
    for j in range(N):
        t=2*math.pi*j/N;front=max(0,math.cos(t)); back=max(0,-math.cos(t))
        end=(28*back-34*front)*max(0,(i-2)/4)**1.55
        jitter=(1.7*math.sin(31*j+3*i)+1.5*math.sin(17*j+i))*(.28+.72*(i/6))
        v.append((OX+(rx+jitter)*math.sin(t)-1.5,1125-(ry+jitter)*math.cos(t),rz+end+jitter))
stitch(v,f,7,N)
f.extend([tuple(reversed(range(N))),tuple(range(len(v)-N,len(v)))])
mesh('Volume do cabelo',v,f,[hairmat],'head')
rng=random.Random(19)
for i in range(11):
    x=446+i*8.2
    z=57+12*abs(i-4)/6+rng.uniform(-4,4)
    dy=abs(i-5)*1.8
    lock('Mecha frontal',[(x-8,1093+dy,z+4),(x,1071+dy,z+9),
         (x+12,1068+dy,z-4),(x+14+rng.uniform(-5,6),1080+dy,z-12),
         (x+11,1090+dy,z-15)],
         [1,8,10,6,0.4],[1,5,6,3,.45],(hairmat,lockmat,hairmat)[i%3])
for side in (-1,1):
    for i in range(7):
        x=OX+side*(38+rng.uniform(-4,3))
        y=1084+i*9.7
        z=73+max(0,i-4)*2.0+rng.uniform(-3,5)
        lock('Mecha lateral',[(x-side*5,y+17,z-13),(x+side*5,y+10,z-2),
             (x+side*9,y+2,z+8),(x+side*8,y-5,z+14)],
             [1,10,8,.45],[1,6,5,.45],(hairmat,lockmat,lockdark)[i%3])
top_specs=[
 [(474,1151,52),(467,1127,45),(464,1108,38),(457,1098,40)],
 [(490,1158,49),(486,1126,37),(478,1105,34),(469,1095,38)],
 [(501,1155,48),(503,1127,35),(495,1102,30),(485,1092,34)],
 [(516,1154,52),(522,1131,39),(511,1108,31),(507,1099,34)],
 [(530,1152,56),(536,1132,45),(530,1112,37),(522,1102,39)]]
for i,coords in enumerate(top_specs):
    rooted=[(x,y,z+dz) for (x,y,z),dz in zip(coords,(9,5,3,4))]
    lock('Mecha superior',rooted,[1.5,12,8,.6],[1,4,5,.5],(hairmat,lockmat,hairmat)[i%3])

# Skeleton rest pose follows the front silhouette. All body pieces use the same bones.
rig_data=bpy.data.armatures.new('ProfessorRig')
rig=bpy.data.objects.new('ProfessorRig',rig_data)
hero.objects.link(rig)
bpy.context.view_layer.objects.active=rig
rig.select_set(True)
bpy.ops.object.mode_set(mode='EDIT')
def bone(n, a, b, parent=None):
    q=rig_data.edit_bones.new(n)
    q.head=xyz(a);q.tail=xyz(b)
    if parent:q.parent=rig_data.edit_bones[parent]
bone('Quadril',(497,1117,535),(497,1117,485))
bone('Tronco',(497,1117,485),(497,1114,361),'Quadril')
bone('Peito',(497,1114,361),(497,1115,209),'Tronco')
bone('Cabeça',(497,1115,205),(497,1125,48),'Peito')
for s,k in [(1,'l'),(-1,'r')]:
    p=lambda x,y,z:(497+s*x,y,z)
    bone('Clavicula'+k,p(20,1116,214),p(108,1117,252),'Peito')
    bone('Braco'+k,p(108,1117,252),p(239,1116,255),'Clavicula'+k)
    bone('Antebraco'+k,p(239,1116,255),p(352,1114,260),'Braco'+k)
    bone('Mao'+k,p(352,1114,260),p(404,1116,263),'Antebraco'+k)
    bone('Coxa'+k,p(44,1114,519),p(63,1123,701),'Quadril')
    bone('Perna'+k,p(63,1123,701),p(69,1127,909),'Coxa'+k)
    bone('Pe'+k,p(69,1127,909),p(88,1056,952),'Perna'+k)
bpy.ops.object.mode_set(mode='OBJECT')
def mix(a,b,t):
    t=max(0.,min(1.,t))
    return {a:1.-t,b:t}
def weights(group,px,row):
    k='l' if px>=OX else 'r';x=abs(px-OX)
    if group=='head':return {'Cabeça':1.}
    if group=='neck':return mix('Cabeça','Peito',(row-178)/30)
    if group=='collar':return {'Peito':1.}
    if group=='shirt':
        if row<294 and x>82:
            return mix('Peito','Braco'+k,(x-82)/57)
        return mix('Peito','Tronco',(row-312)/150)
    if group=='sleeve':return mix('Peito','Braco'+k,(x-93)/36)
    if group=='arm':
        return mix('Braco'+k,'Antebraco'+k,(x-224)/35) if x<322 else mix('Antebraco'+k,'Mao'+k,(x-333)/38)
    if group=='hand':return {'Mao'+k:1.}
    if group=='shoe':return {'Pe'+k:1.}
    if group=='hips':return mix('Quadril','Coxa'+k,(row-495)/66)
    if row<550:return mix('Quadril','Coxa'+k,(row-492)/67)
    if row<845:return mix('Coxa'+k,'Perna'+k,(row-665)/69)
    return mix('Perna'+k,'Pe'+k,(row-885)/41)

import bmesh
for ob,group in items:
    bm=bmesh.new();bm.from_mesh(ob.data)
    bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces))
    if ob in relief_meshes:
        # The relief has open edges inside the skin. Explicitly orient its
        # exterior for the single-sided material used by Unity.
        bm.normal_update()
        if sum(p.normal.y*p.calc_area() for p in bm.faces)>0:
            bmesh.ops.reverse_faces(bm,faces=list(bm.faces))
    bm.to_mesh(ob.data);bm.free()
    ob.parent=rig
    slots={}
    for v in ob.data.vertices:
        for n,w in weights(group,v.co.x/SCALE+OX,GROUND-v.co.z/SCALE).items():
            if w<=0:continue
            if n not in slots:slots[n]=ob.vertex_groups.new(name=n)
            slots[n].add([v.index],w,'REPLACE')

def join_groups(stage):
    obs=[ob for ob,g in items if g in stage[0]]
    bpy.ops.object.select_all(action='DESELECT')
    for ob in obs:ob.select_set(True)
    bpy.context.view_layer.objects.active=obs[0]
    bpy.ops.object.join()
    ob=bpy.context.view_layer.objects.active
    ob.name=stage[1]
    # Joining objects can leave equivalent slots. Merge to keep runtime draw calls down.
    unique=[];remap={}
    for i,m in enumerate(ob.data.materials):
        if m not in unique:unique.append(m)
        remap[i]=unique.index(m)
    face_slots=[remap[p.material_index] for p in ob.data.polygons]
    ob.data.materials.clear()
    for m in unique:ob.data.materials.append(m)
    for p,i in zip(ob.data.polygons,face_slots):p.material_index=i
    return ob

objects=[join_groups(job) for job in [
    (['shirt','sleeve','collar'],'Camiseta oliva'),
    (['hips','leg'],'Calça grafite'),
    (['arm','hand','neck'],'Pele e mãos'),
    (['shoe'],'Tênis preto e branco'),
    (['head'],'Rosto e cabelo')]]
for ob in objects:
    m=ob.modifiers.new('Esqueleto','ARMATURE');m.object=rig;m.use_deform_preserve_volume=True
    ob.data.calc_loop_triangles()
print('MALHAS',[(o.name,len(o.data.loop_triangles)) for o in objects])

# Orthographic cameras and simple lighting for comparison with the reference.
world=bpy.data.worlds.new('Ambiente azul ardósia');world.use_nodes=True
back=next(n for n in world.node_tree.nodes if n.type=='BACKGROUND')
back.inputs['Color'].default_value=(.075,.145,.191,1)
back.inputs['Strength'].default_value=.62
sc.world=world
stage=bpy.data.collections.new('Câmeras e luzes')
sc.collection.children.link(stage)
def look(o,pt):o.rotation_euler=(Vector(pt)-o.location).to_track_quat('-Z','Y').to_euler()
def area(n,pos,power,size):
    data=bpy.data.lights.new(n,'AREA');data.energy=power;data.size=size
    ob=bpy.data.objects.new(n,data);stage.objects.link(ob);ob.location=pos;look(ob,(0,0,1.05))
area('Principal',(-2,-4,4),275,3.9)
area('Preenchimento',(2,-2,2.3),86,4.5)
area('Contorno',(1,1,3.1),118,3.0)
cam=bpy.data.cameras.new('Ortográfica');cam.type='ORTHO'
camera=bpy.data.objects.new('Ortográfica',cam);stage.objects.link(camera);sc.camera=camera
sc.render.engine='CYCLES';sc.cycles.samples=12;sc.cycles.use_denoising=True
sc.render.resolution_percentage=100
sc.view_settings.view_transform='Standard'
sc.view_settings.look='None'
sc.render.film_transparent=False
def render(name,pos,target,scale,w,h):
    camera.location=pos;look(camera,target);cam.ortho_scale=scale
    sc.render.resolution_x=w;sc.render.resolution_y=h;sc.render.filepath=str(ROOT/(name+'.png'))
    bpy.ops.render.render(write_still=True)
def render_reference():
    render('Frente',(0,-4,.89),(0,0,.89),1.936,1000,1024)
    render('Perfil',(4,0,.89),(0,0,.89),1.936,640,1024)
    render('Rosto',(.11,-2,1.622),(0,0,1.622),.39,700,700)
    render('Rosto_3quartos',(1.48,-2,1.622),(0,0,1.622),.39,700,700)
    render('Rosto_Perfil',(3,0,1.622),(0,0,1.622),.39,700,700)
def save_reference():
    pic.pack();pic.use_fake_user=True
    bpy.context.preferences.filepaths.save_version=0
    camera.location=(0,-4,.89);look(camera,(0,0,.89));cam.ortho_scale=1.936
    sc.render.resolution_x=1000;sc.render.resolution_y=1024
    bpy.ops.object.select_all(action='DESELECT');rig.select_set(True)
    bpy.context.view_layer.objects.active=rig
    for a in bpy.context.screen.areas:
        if a.type=='VIEW_3D':
            a.spaces.active.region_3d.view_perspective='CAMERA'
            a.spaces.active.overlay.show_overlays=False
            a.spaces.active.shading.color_type='MATERIAL'
    bpy.ops.wm.save_as_mainfile(filepath=str(ROOT/'Professor_Referencia.blend'),compress=True)
render_reference()
save_reference()

