import bpy, numpy as np, math as m, os
from mathutils import Vector
from pathlib import Path
D=Path(r'C:\Users\ohtas\Documents\ChatGPT\EscapeFaculdadeVR\ArteProfessor\Estudo02')
T=Path(os.environ['TEMP'])
sc=bpy.data.scenes.new('Professor • estudo de personagem')
bpy.context.window.scene=sc
def mat(name,ref=None,col=(.2,.13,.08)):
 a=bpy.data.materials.new(name);a.diffuse_color=(*col,1);a.use_nodes=True
 p=next(n for n in a.node_tree.nodes if n.type=='BSDF_PRINCIPLED');p.inputs['Base Color'].default_value=(*col,1);p.inputs['Roughness'].default_value=.85
 if ref:
  im=bpy.data.images.load(str(next(T.glob('codex-clipboard-'+ref+'*.png'))),check_existing=True);im.pack()
  n=a.node_tree.nodes.new('ShaderNodeTexImage');n.image=im;a.node_tree.links.new(n.outputs[0],p.inputs[0])
 return a
front=mat('Tecido e pele • frente','3f67edbe');back=mat('Tecido e pele • costas','2e618fe0');face=mat('Retrato','6956c675');dark=mat('Acetato',col=(.018,.012,.009))
verts=np.array([list(map(float,l.split()[1:4])) for l in (D/'face.obj').read_text().splitlines() if l.startswith('v ')])
# Coordinates in the portrait and full-length reference share the same face centerline.
def surface(name,rows,N=72,head=False,fold=0):
 rings=[];fs=[];uvs=[];mats=[]
 rows=np.array(rows);ys=np.unique(np.r_[np.arange(rows[0,0],rows[-1,0],1.2 if head else 2.8),rows[:,0]])
 for y in ys:
  cx,r,depth,offset=[np.interp(y,rows[:,0],rows[:,j]) for j in range(1,5)]
  ring=[]
  for j in range(N):
   t=2*m.pi*j/N; sn=m.sin(t);cs=m.cos(t);x=cx+r*sn
   d=offset+depth*cs
   if head and cs>0:
    # Interpolate anatomical depth of the canonical nose, mouth, cheeks and brow.
    xx=(x-315)/8.0; yy=(157-y)/8.7
    ds=(verts[:,0]-xx)**2+(verts[:,1]-yy)**2
    ids=np.argpartition(ds,5)[:5]; weights=1/(ds[ids]+.055)**1.7
    anat=np.average(verts[ids,2],weights=weights)*8.2
    blend=min(1,cs*2)*max(0,min(1,(y-84)/20,(236-y)/16))
    d=d*(1-blend)+(anat+6)*blend
   d+=fold*cs*(m.sin(8*t+.038*y)+.5*m.sin(17*t-.026*y))
   # Rear/front UV mapped separately. Stay just inside silhouettes.
   if head:
    X=(x-315)*.51+450; Y=81+(y-48)*.51
   else:X=x;Y=y
   ring.append(((X-450)*.00273,-d*.00273*(.51 if head else 1),(734-Y)*.00273,x,y,X,Y))
  rings.append(ring)
 vs=[p[:3] for row in rings for p in row]
 for i in range(len(ys)-1):
  for j in range(N):
   k=(j+1)%N; ids=[(i,j),(i+1,j),(i+1,k),(i,k)]
   fs.append([a*N+b for a,b in ids]);isfront=m.cos(2*m.pi*(j+.5)/N)>=0
   mats.append(0 if isfront else 1)
   coords=[]
   for a,b in ids:
    _,_,_,x,y,X,Y=rings[a][b]
    if head and isfront: coords.append(((x*.973+315*.027)/548,1-y/275))
    elif isfront:coords.append((X/835,1-Y/756))
    else:
     if head: bx=482-(x-315)*.40;by=71+(y-48)*.37
     else: bx=482-(X-450)*.803;by=71+(Y-81)*.80
     coords.append((bx/841,1-by/605))
   uvs+=coords
 for idx in (0,len(ys)-1):
  fs.append([idx*N+j for j in (range(N) if idx==0 else reversed(range(N)))]);mats.append(0);uvs += [uvs[0 if idx==0 else -1]]*N
 me=bpy.data.meshes.new(name);me.from_pydata(vs,[],fs);me.update();o=bpy.data.objects.new(name,me);sc.collection.objects.link(o)
 me.materials.append(face if head else front);me.materials.append(back);uv=me.uv_layers.new()
 for p,mi in zip(me.polygons,mats):p.material_index=mi;p.use_smooth=True
 uv.data.foreach_set('uv',np.array(uvs,dtype='f').ravel())
 return o
surface('Cabeça • volumes faciais',[(49,325,2,4,0),(54,320,24,25,0),(64,315,47,45,0),(82,315,56,54,0),(104,316,59,57,0),(130,315,58,59,0),(151,316,58,55,0),(174,316,54,50,0),(196,316,51,45,0),(209,317,43,40,0),(221,317,33,34,0),(229,317,22,26,0),(234,317,6,17,0)],112,True)
surface('Pescoço',[(163,450,14,12,-2),(177,450,16,14,-2),(191,450,22,19,-3),(204,450,29,20,-3)])
surface('Camiseta • algodão oliva',[(184,450,29,17,-3),(192,450,49,24,-3),(201,451,65,30,-2),(222,451,73,37,0),(267,451,69,38,0),(325,451,59,34,0),(389,451,64,36,0),(432,450,63,35,0),(436,450,60,32,0)],fold=1.9)
for s in (-1,1):
 def limb(n,rows,fold=0):return surface(n,[(y,450+s*x,r,d,o) for y,x,r,d,o in rows],48,False,fold)
 limb('Manga',[(197,54,8,13,-2),(208,61,14,22,0),(229,69,15,23,0),(254,76,16,23,0),(285,82,16,21,0),(295,79,12,19,0)],1.1)
 limb('Antebraço e pulso',[(286,80,12,15,0),(306,80,16,16,0),(341,83,14,13,0),(375,84,10,11,0),(407,82,8,9,2),(422,82,9,8,3)])
 limb('Mão',[(402,82,8,8,3),(415,82,10,8,4),(431,80,10,7,5),(444,79,8,6,6),(454,74,6,4,6),(458,70,2,2,6)])
 limb('Jeans',[(422,30,29,30,-2),(448,30,32,32,-1),(480,32,30,30,0),(536,34,24,24,1),(572,36,20,21,1),(613,37,21,21,0),(655,38,20,19,-3),(674,38,19,18,-3),(683,38,15,16,-3)],1.6)
 limb('Tênis',[(673,38,13,14,-1),(687,38,15,19,3),(702,40,17,26,10),(716,45,19,31,15),(726,46,17,32,16),(731,46,14,28,16)])
def aim(o,pt):o.rotation_euler=(Vector(pt)-o.location).to_track_quat('-Z','Y').to_euler()
sc.world=bpy.data.worlds.new('Estúdio grafite');sc.world.color=(.19,.19,.19)
for loc,pow,size in [((-2,-3,3),195,3),((2,-2,2),95,2),((1,1,3),150,2)]:
 l=bpy.data.lights.new('Softbox','AREA');l.energy=pow;l.size=size;o=bpy.data.objects.new('Luz',l);sc.collection.objects.link(o);o.location=loc;aim(o,(0,0,1))
c=bpy.data.cameras.new('Retrato');c.type='ORTHO';cam=bpy.data.objects.new('Retrato',c);sc.collection.objects.link(cam);sc.camera=cam
sc.render.engine='CYCLES';sc.cycles.samples=8;sc.cycles.use_denoising=True;sc.render.resolution_percentage=100
for n,pt,loc,scale,w,h in [('Rosto',(0,0,1.63),(.38,-2,1.69),.40,640,640),('Corpo',(0,0,.89),(.24,-3,1.06),1.95,560,850)]:
 cam.location=loc;aim(cam,pt);c.ortho_scale=scale;sc.render.resolution_x=w;sc.render.resolution_y=h;sc.render.filepath=str(D/(n+'.png'));bpy.ops.render.render(write_still=True)
bpy.ops.object.select_all(action='DESELECT')
for o in sc.objects:
 if o.type=='MESH':o.select_set(True)
bpy.ops.export_scene.gltf(filepath=str(D/'Professor.glb'),use_selection=True)
for area in bpy.context.screen.areas:
 if area.type=='VIEW_3D':area.spaces.active.region_3d.view_perspective='CAMERA';area.spaces.active.shading.color_type='TEXTURE'
bpy.ops.wm.save_as_mainfile(filepath=str(D/'Professor.blend'),copy=True)
print('Saved',D)

