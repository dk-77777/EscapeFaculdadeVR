from pathlib import Path
import numpy as np, os
from collections import defaultdict
D=Path(r'C:\Users\ohtas\Documents\ChatGPT\EscapeFaculdadeVR\ArteProfessor\Personagem')
T=Path(os.environ['TEMP']);A=T/'prof-cc0'
def readobj(path):
 v=[];uv=[];ff=[];g=''
 for l in path.read_text(errors='replace').splitlines():
  p=l.split()
  if not p:continue
  if p[0]=='v':v.append(list(map(float,p[1:4])))
  elif p[0]=='vt':uv.append(list(map(float,p[1:3])))
  elif p[0]=='g':g=p[1]
  elif p[0]=='f':ff.append((g,[int(i.split('/')[0])-1 for i in p[1:]],[int(i.split('/')[1])-1 for i in p[1:]]))
 return np.array(v),uv,ff
base,uv,faces=readobj(D.parent/'Estudo03/hm.obj')
V=base.copy()
for l in (T/'prof-male.target').read_text().splitlines():
 if l and l[0].isdigit():
  i,*v=l.split();V[int(i)]+=np.array(v,float)
def joint(n):
 ids={i for g,f,_ in faces if g=='joint-'+n for i in f};return V[list(ids)].mean(axis=0)
# Lift mouth corners into a slight smile, keeping the lower eyelids and jaw soft.
for j,(x,y,z) in enumerate(V):
 if 7.30<y<7.85 and z>1.18:
  V[j,1]+=.066*np.exp(-((abs(x)-.23)/.14)**2-((y-7.55)/.12)**2)
F=[q for q in faces if q[0]=='body']
bodyids=list({i for _,f,_ in F for i in f})
print(V[bodyids].min(0),V[bodyids].max(0))
for n in ['l-eye','mouth','jaw','head-2','neck','l-shoulder','l-elbow','l-hand','l-knee','l-ankle','pelvis']:print(n,joint(n))

import bpy, math, random,re
from mathutils import Vector, Quaternion
sc=bpy.data.scenes.new('Professor | personagem completo');bpy.context.window.scene=sc
floor=V[bodyids,1].min()
def xyz(arr):
 arr=np.asarray(arr);return np.stack((arr[...,0],-arr[...,2],arr[...,1]-floor),axis=-1)*.101
def material(name,tex=None,color=(.08,.07,.06),alpha=False):
 a=bpy.data.materials.new(name);a.diffuse_color=(*color,1);a.use_nodes=True;p=next(n for n in a.node_tree.nodes if n.type=='BSDF_PRINCIPLED');p.inputs[0].default_value=(*color,1);p.inputs['Roughness'].default_value=.67
 if tex:
  im=bpy.data.images.load(str(tex),check_existing=True);im.pack();t=a.node_tree.nodes.new('ShaderNodeTexImage');t.image=im;a.node_tree.links.new(t.outputs[0],p.inputs[0])
  if alpha:a.node_tree.links.new(t.outputs['Alpha'],p.inputs['Alpha'])
 return a
items=[]
def mesh(name,vs,uvs,fs,mat,kind):
 ids=sorted({i for _,f,_ in fs for i in f});idx={v:i for i,v in enumerate(ids)}
 me=bpy.data.meshes.new(name);me.from_pydata(xyz(vs[ids]).tolist(),[],[[idx[i] for i in f] for _,f,_ in fs]);me.update();o=bpy.data.objects.new(name,me);sc.collection.objects.link(o);me.materials.append(mat)
 if uvs:
  layer=me.uv_layers.new();layer.data.foreach_set('uv',np.asarray([uvs[i] for _,_,uv in fs for i in uv],dtype='f').ravel())
 for p in me.polygons:p.use_smooth=True
 items.append((o,vs[ids],kind));return o
hidden=set()
def asset(path,name,mat,kind):
 path=A/path;fp=next(path.glob('*.mhclo'));lines=fp.read_text().splitlines(); rows=[];scales=np.ones(3);mode=''
 for l in lines:
  p=l.split()
  if not p:continue
  if p[0] in ['x_scale','y_scale','z_scale']:
   ax='xyz'.index(p[0][0]);scales[ax]=abs(V[int(p[1]),ax]-V[int(p[2]),ax])/float(p[3])
  if p[0]=='verts':mode='v';continue
  if p[0]=='delete_verts':mode='d';continue
  if not p[0].isdigit():continue
  if mode=='v':
   if len(p)==1:rows.append(V[int(p[0])])
   elif len(p)>=9:rows.append(np.array(p[3:6],float)@V[np.array(p[:3],int)]+np.array(p[6:9],float)*scales)
  elif mode=='d' and kind in ['cloth','shoe']:
   for a,b in re.findall(r'(\d+)(?:\s*-\s*(\d+))?',l):hidden.update(range(int(a),int(b or a)+1))
 v,u,f=readobj(next(path.glob('*.obj')));assert len(rows)==len(v),(name,len(rows),len(v))
 return mesh(name,np.array(rows),u,f,mat,kind)
# Recolour the original garment atlas, retaining its seams, pockets and cloth shading.
p=A/'clothes/male_casualsuit06';im=bpy.data.images.load(str(next(p.glob('*diffuse.png'))));w,h=im.size;px=np.empty(w*h*4,np.float32);im.pixels.foreach_get(px);px=px.reshape(h,w,4);Y,X=np.mgrid[:h,:w];shirt=Y>h*.57
lum=px[:,:,:3]@np.array([.28,.57,.15]);blank=(abs(X/w-.515)<.075)&(abs(Y/h-.835)<.035);lum[(Y/h>.72)&(Y/h<.95)&(X/w>.10)&(X/w<.72)]=np.median(lum[shirt]);lum[(abs(X/w-.27)<.045)&(abs(Y/h-.84)<.027)]=np.median(lum[shirt])
px[:,:,:3]=np.where(shirt[:,:,None],lum[:,:,None]*[.50,.435,.21],lum[:,:,None]*[.49,.47,.48]);im.pixels.foreach_set(px.ravel());im.filepath_raw=str(D/'Algodao_e_jeans.png');im.file_format='PNG';im.save()
cloth=asset('clothes/male_casualsuit06','Camiseta oliva e jeans',material('Algodão e sarja',D/'Algodao_e_jeans.png'),'cloth')
asset('clothes/shoes06','Tênis',material('Lona e borracha',next((A/'clothes/shoes06').glob('*diffuse.png'))),'shoe')
asset('hair/short01','Cabelo curto penteado',material('Cabelo castanho',next((A/'hair/short01').glob('*diffuse.png')),alpha=True),'head')
shoeMat=items[-2][0].data.materials[0];tn=next(n for n in shoeMat.node_tree.nodes if n.type=='TEX_IMAGE');im=tn.image;w,h=im.size;rgb=np.empty(w*h*4,np.float32);im.pixels.foreach_get(rgb);rgb=rgb.reshape(-1,4);grey=rgb[:,:3]@np.array([.3,.59,.11]);blue=rgb[:,2]>rgb[:,0]*1.07;rgb[:,:3]=np.where(blue[:,None],grey[:,None]*[.42,.42,.43],rgb[:,:3]);im.pixels.foreach_set(rgb.ravel());im.filepath_raw=str(D/'Lona.png');im.file_format='PNG';im.save();im.pack()
asset('eyes/low-poly','Olhos castanhos',material('Íris',A/'eyes/materials/brown_eye.png'),'head')
asset('eyebrows/eyebrow005','Sobrancelhas',material('Sobrancelha',next((A/'eyebrows/eyebrow005').glob('*.png')),alpha=True),'head')
asset('teeth/teeth_base','Dentição',material('Esmalte',color=(.68,.62,.52)),'head')
skin=material('Pele',next((A/'skins/young_caucasian_male2').glob('*diffuse*.png')))
body=mesh('Professor • anatomia contínua',V,uv,[q for q in F if not all(i in hidden for i in q[1])],skin,'body')
# Short tapered beard hairs follow the surface and silhouette of the cheeks and chin.
rng=np.random.default_rng(37);vv=[];ff=[]
for _,ids,_ in F:
 poly=V[ids];cx,cy,cz=poly.mean(0)
 if not(7.02<cy<8.12 and cz>.54):continue
 for a in range(1,len(poly)-1):
  P,Q,R=poly[0],poly[a],poly[a+1];norm=np.cross(Q-P,R-P);area=np.linalg.norm(norm)*.5
  if not area:continue
  norm/=2*area
  if norm[2]<-.4:continue
  for u,v in rng.random((int(area*11500),2)):
   if u+v>1:u,v=1-u,1-v
   pt=P+u*(Q-P)+v*(R-P);x,y,z=pt;ax=abs(x)
   beard=y<7.38+.51*ax**1.5 and z>.66 and (ax>.29 or y<7.37)
   mustache=7.56-.07*ax<y<7.68-.25*ax and ax<.30 and z>1.39
   lip=7.58+.05*ax
   cap=7.39+.53*ax**1.6
   cheek=np.clip((cap-y)/.14,0,1)*np.clip((z-.68)/.30,0,1)*np.clip((.52-abs(y-7.57))/.18,0,1)
   clear=np.clip(((ax/.325)**2+((y-lip)/.19)**2-.8)*2,0,1)
   stache=np.clip(1-((y-(7.645-.15*ax))/.046)**2,0,1)*np.clip((.32-ax)/.07,0,1)
   if rng.random()>max(cheek*clear*.78,stache*.69):continue
   pt+=norm*.008;tip=pt+np.array([np.sign(x)*.015,-rng.uniform(.010,.030),.009]);width=rng.uniform(.0014,.004);j=len(vv);vv.extend([pt-[width,0,0],pt+[width,0,0],tip]);ff.append(('',[j,j+1,j+2],[]))
if ff:mesh('Barba curta e bigode',np.array(vv),[],ff,material('Pelos castanho escuro',color=(.057,.029,.014)),'head')
frame=material('Acetato grafite',color=(.018,.014,.012))
def tube(name,pts,r,loop=False):
 c=bpy.data.curves.new(name,'CURVE');c.dimensions='3D';c.resolution_u=8;c.bevel_depth=r*.101;c.bevel_resolution=3
 sp=c.splines.new('BEZIER');sp.bezier_points.add(len(pts)-1);sp.use_cyclic_u=loop
 for b,co in zip(sp.bezier_points,xyz(pts)):b.co=co;b.handle_left_type=b.handle_right_type='AUTO'
 o=bpy.data.objects.new(name,c);sc.collection.objects.link(o);c.materials.append(frame)
 bpy.context.view_layer.objects.active=o;o.select_set(True);bpy.ops.object.convert(target='MESH');o.select_set(False);items.append((o,None,'head'))
for s in [-1,1]:
 def side(pts):return [(s*x,y,z) for x,y,z in pts]
 tube('Aro acetato',side([(.081,8.30,1.69),(.26,8.35,1.67),(.56,8.335,1.56),(.64,8.29,1.51),(.60,8.08,1.53),(.51,8.02,1.58),(.20,8.02,1.68),(.104,8.08,1.70)]),.027,True)
 tube('Haste',side([(.637,8.27,1.51),(.68,8.25,1.25),(.72,8.23,.84),(.73,8.12,.57)]),.023)
tube('Ponte nasal',[(-.092,8.24,1.70),(0,8.27,1.75),(.092,8.24,1.70)],.026)
# Skeleton and normalized distance weights across joints, shared by skin and garments.
bones=[]
def bone(n,h,t,parent=None):bones.append((n,np.array(h),np.array(t),parent))
hip=joint('pelvis');neck=joint('neck');mid=(hip+neck)/2
bone('Quadril',hip-[0,.55,0],hip);bone('Tronco',hip,mid,'Quadril');bone('Peito',mid,neck,'Tronco');bone('Cabeça',neck,joint('head-2'),'Peito')
for key,si in [('l',1),('r',-1)]:
 def J(n):return joint(key+'-'+n)
 def B(n,h,t,p):bone(n+key,h,t,p)
 B('Clavicula',neck-[0,.8,0],J('shoulder'),'Peito');B('Braco',J('shoulder'),J('elbow'),'Clavicula'+key);B('Antebraco',J('elbow'),J('hand'),'Braco'+key);B('Mao',J('hand'),J('finger-3-4'),'Antebraco'+key)
 B('Coxa',J('upper-leg'),J('knee'),'Quadril');B('Perna',J('knee'),J('ankle'),'Coxa'+key);B('Pe',J('ankle'),J('toe-3-3'),'Perna'+key)
arm=bpy.data.armatures.new('Esqueleto');rig=bpy.data.objects.new('Professor | esqueleto',arm);sc.collection.objects.link(rig);bpy.context.view_layer.objects.active=rig;rig.select_set(True);bpy.ops.object.mode_set(mode='EDIT')
for n,h,t,p in bones:
 b=arm.edit_bones.new(n);b.head=xyz(h);b.tail=xyz(t)
 if p:b.parent=arm.edit_bones[p]
bpy.ops.object.mode_set(mode='OBJECT')
for o,vs,kind in items:
 o.parent=rig
 if kind=='head':
  g=o.vertex_groups.new(name='Cabeça');g.add(list(range(len(o.data.vertices))),1,'REPLACE')
 else:
  ds=[]
  for n,h,t,p in bones:
   d=t-h;f=((vs-h)@d/(d@d)).clip(.06,.94);ds.append(np.linalg.norm(vs-h-f[:,None]*d,axis=1))
  ds=np.array(ds).T;ids=np.argsort(ds,axis=1)[:,:4];ww=(.15+np.take_along_axis(ds,ids,axis=1))**-6;ww/=ww.sum(1)[:,None]
  gs=[o.vertex_groups.new(name=n) for n,*_ in bones]
  for i,(ii,weights) in enumerate(zip(ids,ww)):
   for j,weight in zip(ii,weights):gs[j].add([i],float(weight),'REPLACE')
 mod=o.modifiers.new('Deformação esquelética','ARMATURE');mod.object=rig;mod.use_deform_preserve_volume=True
def point(n,vec):
 bpy.context.view_layer.update();p=rig.pose.bones[n];M=p.matrix.copy();delta=(M.to_3x3()@Vector((0,1,0))).rotation_difference(Vector(vec).normalized());M=delta.to_matrix().to_4x4()@M;M.translation=p.head;p.matrix=M;bpy.context.view_layer.update()
for k,sg in [('l',1),('r',-1)]:
 point('Braco'+k,(sg*.20,.035,-1));point('Antebraco'+k,(-sg*.02,-.16,-1));point('Mao'+k,(-sg*.13,-.12,-1))
 point('Coxa'+k,(sg*.09,-.02,-1));point('Perna'+k,(sg*.02,.06,-1))
sc.world=bpy.data.worlds.new('Estúdio');sc.world.color=(.24,.24,.24)
def aim(o,p):o.rotation_euler=(Vector(p)-o.location).to_track_quat('-Z','Y').to_euler()
for n,loc,power,size in [('Janela',(-2,-3,3.3),230,2.6),('Rebatedor',(2,-2,2),80,2),('Recorte',(1,1.6,3),170,1.7)]:
 l=bpy.data.lights.new(n,'AREA');l.energy=power;l.size=size;o=bpy.data.objects.new(n,l);sc.collection.objects.link(o);o.location=loc;aim(o,(0,0,1))
cam=bpy.data.cameras.new('Câmera');cam.type='ORTHO';o=bpy.data.objects.new('Retrato',cam);sc.collection.objects.link(o);sc.camera=o
sc.render.engine='CYCLES';sc.cycles.samples=12;sc.cycles.use_denoising=True;sc.render.resolution_percentage=100
for n,loc,pt,scale,w,h in [('Retrato',(.5,-2.7,1.68),(0,-.09,1.62),.43,640,640),('Costas',(1.3,3,1.45),(0,0,.9),1.98,580,820),('Professor',(.78,-3,1.22),(0,0,.90),1.98,580,820)]:
 o.location=loc;aim(o,pt);cam.ortho_scale=scale;sc.render.resolution_x=w;sc.render.resolution_y=h;sc.render.filepath=str(D/(n+'.png'));bpy.ops.render.render(write_still=True)
bpy.ops.object.select_all(action='DESELECT');rig.select_set(True)
for obj,_,_ in items:obj.select_set(True)
bpy.ops.export_scene.gltf(filepath=str(D/'Professor.glb'),use_selection=True,export_animations=False)
bpy.ops.export_scene.fbx(filepath=str(D/'Professor.fbx'),use_selection=True,path_mode='COPY',embed_textures=True,add_leaf_bones=False,bake_anim=False)
bpy.ops.wm.save_as_mainfile(filepath=str(D/'Professor.blend'),copy=True)

