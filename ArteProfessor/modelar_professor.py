
import bpy, math as m, numpy as np, os
from mathutils import Vector
from math import sin,cos,pi,exp
out=os.environ['PROF_OUT']
bpy.ops.wm.read_factory_settings(use_empty=True)
def mat(n,c,r=.7):
 a=bpy.data.materials.new(n); a.diffuse_color=(*c,1); a.use_nodes=True
 p=next(x for x in a.node_tree.nodes if x.type=='BSDF_PRINCIPLED')
 p.inputs['Base Color'].default_value=(*c,1); p.inputs['Roughness'].default_value=r
 return a
skin=mat('Pele',(.57,.30,.19)); olive=mat('Malha oliva',(.22,.18,.065)); denim=mat('Calça grafite',(.043,.041,.046)); black=mat('Tênis preto',(.021,.019,.020)); white=mat('Borracha e cadarços',(.67,.65,.59)); hair=mat('Cabelo',(.034,.026,.024))
def rings(n,rows,ma,N=48,shape=None):
 vs=[]; fs=[]
 for i,(z,cx,cy,rx,ry) in enumerate(rows):
  for j in range(N):
   t=2*pi*j/N
   vs.append(shape(z,cx,cy,rx,ry,t) if shape else (cx+rx*sin(t),cy-ry*cos(t),z))
 for i in range(len(rows)-1):
  for j in range(N):
   k=i*N+j; l=i*N+(j+1)%N; fs.append((k,l,l+N,k+N))
 fs.extend([tuple(reversed(range(N))),tuple((len(rows)-1)*N+j for j in range(N))])
 me=bpy.data.meshes.new(n); me.from_pydata(vs,[],fs); me.update()
 ob=bpy.data.objects.new(n,me); bpy.context.collection.objects.link(ob); me.materials.append(ma)
 for p in me.polygons:p.use_smooth=len(p.vertices)==4
 return ob
def soft(n,rows,ma,amp=.025):
 def cloth(z,x,y,rx,ry,t):
  w=1+amp*(sin(7*t+29*z)+.5*sin(13*t-61*z))
  return (x+rx*sin(t)*w,y-ry*cos(t)*w,z)
 o=rings(n,rows,ma,32,cloth)
 s=o.modifiers.new('Suavização das dobras','SUBSURF');s.levels=2
 return o
def oval(n,p,s,ma):
 bpy.ops.mesh.primitive_uv_sphere_add(segments=32,ring_count=16,location=p)
 o=bpy.context.object;o.name=n;o.scale=s;o.data.materials.append(ma)
 for f in o.data.polygons:f.use_smooth=True
 return o
def line(n,pts,r,ma):
 c=bpy.data.curves.new(n,'CURVE');c.dimensions='3D';c.bevel_depth=r;c.bevel_resolution=3
 s=c.splines.new('BEZIER');s.bezier_points.add(len(pts)-1)
 for b,p in zip(s.bezier_points,pts):b.co=p;b.handle_left_type=b.handle_right_type='AUTO'
 o=bpy.data.objects.new(n,c);bpy.context.collection.objects.link(o);c.materials.append(ma)
soft('Camiseta',[(.837,0,0,.187,.103),(.85,0,0,.19,.107),(.91,0,0,.184,.104),(1.04,0,0,.164,.104),(1.20,0,0,.175,.106),(1.36,0,0,.204,.111),(1.47,0,.006,.215,.082),(1.51,0,.012,.151,.066),(1.527,0,.01,.084,.057)],olive,.045)
oval('Pescoço',(0,.015,1.545),(.065,.062,.110),skin)
for s in [-1,1]:
 soft('Manga',[(1.207,s*.222,.003,.070,.065),(1.22,s*.222,.004,.072,.067),(1.34,s*.207,.006,.075,.08),(1.45,s*.187,.01,.06,.065),(1.48,s*.163,.01,.028,.043)],olive,.04)
 soft('Braço',[(.90,s*.219,-.004,.025,.026),(.97,s*.23,.004,.028,.029),(1.05,s*.24,.012,.035,.033),(1.13,s*.246,.016,.043,.039),(1.19,s*.24,.012,.039,.04),(1.26,s*.225,.01,.047,.045)],skin,.01)
 oval('Palma',(s*.221,-.012,.869),(.032,.026,.054),skin)
 for j in range(4):
  x=s*(.203+.013*j); z=.806+.004*abs(j-1)
  line('Dedo',[(x,-.016,.85),(x+s*.003,-.021,z+.013),(x,-.033,z)],.0075,skin)
 line('Polegar',[(s*.204,-.022,.89),(s*.187,-.037,.866),(s*.189,-.041,.846)],.011,skin)
 soft('Perna da calça',[(.125,s*.115,.014,.049,.054),(.15,s*.115,.01,.064,.062),(.19,s*.111,.018,.052,.058),(.30,s*.105,.014,.061,.067),(.43,s*.106,.007,.065,.066),(.50,s*.104,-.001,.067,.071),(.65,s*.1,.004,.078,.087),(.80,s*.09,.014,.098,.108),(.883,s*.081,.01,.094,.10)],denim,.07)
 oval('Solado',(s*.115,-.061,.038),(.068,.133,.034),white)
 oval('Tênis',(s*.115,-.061,.071),(.064,.126,.046),black)
 oval('Cabedal',(s*.115,.006,.087),(.056,.072,.058),black)
 for j in range(5):
  y=-.115+j*.016
  line('Cadarço',[(s*.115-.032,y,.104+j*.004),(s*.115,y+.006,.118+j*.004),(s*.115+.032,y,.104+j*.004)],.0038,white)
oval('Quadril',(0,.011,.827),(.178,.108,.084),denim)
for s in [-1,1]:
 ear=oval('Orelha',(s*.087,.011,1.651),(.013,.019,.031),skin);ear.rotation_euler.y=s*.20
 oval('Concha da orelha',(s*.097,-.004,1.651),(.005,.009,.016),mat('Sombra da orelha',(.32,.135,.084)))
rows0=[(1.566,.008,.024,.019),(1.578,.044,.054,.034),(1.596,.062,.075,.047),(1.622,.077,.086,.061),(1.655,.088,.093,.075),(1.681,.089,.092,.080),(1.71,.091,.087,.086),(1.744,.092,.085,.088),(1.769,.083,.073,.083),(1.793,.060,.051,.068),(1.806,.026,.028,.041),(1.81,.003,.013,.005)]
zs=np.array([r[0] for r in rows0]); N=128; H=100
def head(z,cx,cy,rx,ry,t):
 x=rx*sin(t); f=max(0,cos(t))**5
 def g(a,b,w,h):return exp(-((x-a)/w)**2-((z-b)/h)**2)
 relief=.030*g(0,1.653,.017,.016)+.014*g(0,1.673,.012,.028)+.008*g(0,1.617,.040,.014)
 for s in [-1,1]:relief+=.006*g(s*.052,1.641,.023,.026)-.011*g(s*.038,1.678,.020,.013)
 return x,.007-ry*cos(t)-f*relief,z
def row(z):
 return (z,0,0,float(np.interp(z,zs,[r[1] for r in rows0])),float(np.interp(z,zs,[r[2] if j<6 else r[3] for j,r in enumerate(rows0)])))
rows=[row(z) for z in np.linspace(zs[0],zs[-1],H)]
def smooth_rad(z, values):
 i=max(0,min(len(zs)-2,int(np.searchsorted(zs,z))-1))
 a,b=zs[i:i+2]; t=(z-a)/(b-a)
 lo=max(0,i-1); hi=min(len(zs)-1,i+2)
 d0=(values[i+1]-values[lo])/(b-zs[lo])
 d1=(values[hi]-values[i])/(zs[hi]-a)
 return (2*t**3-3*t**2+1)*values[i]+(t**3-2*t**2+t)*(b-a)*d0+(-2*t**3+3*t**2)*values[i+1]+(t**3-t**2)*(b-a)*d1
def row(z):
 return (z,0,0,smooth_rad(z,[r[1] for r in rows0]),smooth_rad(z,[r[2] for r in rows0]))
rows=[row(z) for z in np.linspace(zs[0],zs[-1],H)]
face=mat('Pele e cabelo • textura frontal',(.58,.33,.23),.86)
o=rings('Cabeça esculpida',rows,face,N,head)
uv=o.data.uv_layers.new()
for p in o.data.polygons:
 ids=[o.data.loops[k].vertex_index for k in p.loop_indices]
 seam=min(i%N for i in ids)==0 and max(i%N for i in ids)==N-1 and len(ids)==4
 for k,i in zip(p.loop_indices,ids):uv.data[k].uv=((1 if seam and i%N==0 else (i%N)/N), (i//N)/(H-1))
ref=bpy.data.images.load(os.environ['PROF_FACE']); w,h=ref.size
data=np.empty(w*h*4,dtype=np.float32);ref.pixels.foreach_get(data); data=data.reshape(h,w,4)
W=1024; S=512
u=np.linspace(0,2*pi,W); z=np.linspace(zs[0],zs[-1],S)[:,None]
x=np.interp(z,zs,[r[1] for r in rows0])*np.sin(u)
front=np.cos(u)
ix=np.rint(315+x*680).astype(int).clip(0,w-1)
iy=np.rint(h-1-(238-(z-1.576)*800)).astype(int).clip(0,h-1)
rgb=data[iy,ix,:3]
hairline=1.680+.071*np.maximum(front,0)+.012*np.sin(u)**2
grain=(np.sin(u*109+z*194)+np.sin(u*163-z*133))*.010
scalp=np.stack([.034+grain,.026+grain,.023+grain],axis=-1)
base=np.where((z>hairline)[...,None],scalp,np.array([.70,.44,.32]))
blend=np.clip((front-.23)/.53,0,1)[None,:]*np.clip((np.max(rgb,axis=-1)-np.min(rgb,axis=-1)-.015)*17+.32,0,1)
# Dark neutral source pixels outside the silhouette fall back to modeled skin and hair.
blend*=np.clip((1.802-z)/.028,0,1)
base=base*(1-blend[...,None])+rgb*blend[...,None]
tex=bpy.data.images.new('Professor - mapa facial',W,S,alpha=False)
tex.pixels.foreach_set(np.concatenate([base,np.ones((S,W,1))],axis=-1).astype(np.float32).ravel())
tex.filepath_raw=os.path.join(out,'Professor_Face.png');tex.file_format='PNG';tex.save();tex.pack()
node=face.node_tree.nodes.new('ShaderNodeTexImage');node.image=tex
face.node_tree.links.new(node.outputs['Color'],next(n for n in face.node_tree.nodes if n.type=='BSDF_PRINCIPLED').inputs['Base Color'])
for i in range(105):
 t=2*pi*i/105
 front=max(0,cos(t))
 start=1.681+.075*front+.009*sin(t)**2
 pts=[]
 for j in range(6):
  f=j/5; z=start+(1.806-start)*f
  p=Vector(head(*row(z),t+.42*f))
  offset=Vector((sin(t+.42*f),-cos(t+.42*f),.60))
  p+=offset*(.002+.004*sin(pi*f))
  pts.append(p)
 line('Mecha',pts,.0016,hair)
frame=mat('Armação acetato',(.017,.012,.010),.32)
for s in [-1,1]:
 pts=[(.009,-.091,1.699),(.028,-.091,1.704),(.065,-.081,1.706),(.081,-.061,1.699),(.077,-.067,1.678),(.062,-.078,1.672),(.026,-.091,1.673),(.012,-.095,1.686),(.009,-.091,1.699)]
 line('Aro dos óculos',[(s*x,y,z) for x,y,z in pts],.0035,frame)
 line('Haste dos óculos',[(s*.08,-.064,1.699),(s*.094,-.028,1.696),(s*.098,.008,1.687)],.0031,frame)
line('Ponte dos óculos',[(-.012,-.095,1.696),(0,-.101,1.7),(.012,-.095,1.696)],.003,frame)
bpy.ops.object.select_all(action='SELECT')
bpy.ops.export_scene.gltf(filepath=os.path.join(out,'Professor.glb'),export_format='GLB')
bpy.ops.export_scene.fbx(filepath=os.path.join(out,'Professor.fbx'),axis_forward='-Z',axis_up='Y',bake_anim=False,path_mode='RELATIVE')
scene=bpy.context.scene
scene.world=bpy.data.worlds.new('Estúdio');scene.world.color=(.27,.27,.27)
def aim(obj,pt):obj.rotation_euler=(Vector(pt)-obj.location).to_track_quat('-Z','Y').to_euler()
for name,loc,power,size in [('Principal',(-2,-3,3),180,2.8),('Preenchimento',(2,-2,1.8),95,2.1),('Recorte',(0,1,2.5),145,1.5)]:
 d=bpy.data.lights.new(name,'AREA');d.energy=power;d.shape='DISK';d.size=size
 ob=bpy.data.objects.new(name,d);scene.collection.objects.link(ob);ob.location=loc;aim(ob,(0,0,1.2))
cam=bpy.data.cameras.new('Prévia');cam.type='ORTHO'
ob=bpy.data.objects.new('Prévia',cam);scene.collection.objects.link(ob);scene.camera=ob
scene.render.engine='CYCLES';scene.cycles.samples=16;scene.cycles.use_denoising=True
scene.render.resolution_percentage=100
for name,p,target,scale,res in [('Professor_Rosto',(.22,-2,1.72),(0,0,1.66),.34,(640,640)),('Professor_Corpo',(.65,-4,1.28),(0,0,.92),2.00,(620,900))]:
 ob.location=p;aim(ob,target);cam.ortho_scale=scale
 scene.render.resolution_x,scene.render.resolution_y=res
 scene.render.filepath=os.path.join(out,name+'.png')
 bpy.ops.render.render(write_still=True)
bpy.context.preferences.filepaths.save_version=0
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(out,'Professor.blend'))

