
import bpy, math, json
from mathutils import Vector
from pathlib import Path
root=Path(r'C:\Users\ohtas\Documents\ChatGPT\EscapeFaculdadeVR\ArteProfessor')
d=root/'LowPoly'
assert bpy.data.filepath.endswith('Personagem\\Professor.blend') or bpy.data.filepath.endswith('Personagem/Professor.blend')
s=next(sc for sc in bpy.data.scenes if any(o.type=='ARMATURE' for o in sc.objects))
bpy.context.window.scene=s
s.name='Professor low poly'
rig=next(o for o in s.objects if o.type=='ARMATURE')
def gauss(x,w): return math.exp(-(x/w)**2)
def morph(v):
 x,y,z=v
 if z<1.49 or y>-.035: return v
 f=min(1,max(0,(-y-.035)/.07))
 # Relax the mouth corners and lower the inner brow to match the reference.
 dz= -.004*gauss(abs(x)-.024,.020)*gauss(z-1.587,.013) \
     -.0045*gauss(abs(x)-.019,.016)*gauss(z-1.661,.009)
 return Vector((x*(1+.035*gauss(z-1.57,.040)),y-.0035*f*gauss(z-1.624,.012)*gauss(x,.019),z+f*dz))
mesh_stats={}
for o in list(s.objects):
 if o.type!='MESH': continue
 n=o.name
 body=n.startswith('Professor')
 cloth=n.startswith('Camiseta')
 hair=n.startswith('Cabelo')
 beard=n.startswith('Barba')
 shoe=n.startswith('Tênis')
 if body or beard:
  for v in o.data.vertices: v.co=morph(v.co)
 if cloth:
  for v in o.data.vertices:
   x,y,z=v.co
   pant=1 if z<.95 else 0
   if pant:
    v.co.y+=.005*math.sin(54*z+13*x)*gauss(z-.45,.08)+.004*math.sin(77*z)*gauss(z-.14,.06)
   elif abs(x)<.19:
    v.co.y+=.004*math.sin(24*x+19*z)*gauss(z-1.07,.18)
 if hair:
  for v in o.data.vertices:
   x,y,z=v.co
   t=max(0,min(1,(z-1.67)/.11))
   v.co.x+=.008*t*math.sin(74*y+34*z)
   v.co.z+=t*(.005+.004*math.sin(73*x+52*y))
 if beard: 
  # Keep the sparse short stubble from the source. The silhouette stays clean in the profile.
  pass
 ratio=.46 if cloth else .49 if body else .37 if hair else .49 if shoe else 1
 bpy.ops.object.select_all(action='DESELECT'); o.select_set(True);bpy.context.view_layer.objects.active=o
 if ratio<1:
  dec=o.modifiers.new('Redução de polígonos','DECIMATE');dec.ratio=ratio
  bpy.ops.object.modifier_move_up(modifier=dec.name);bpy.ops.object.modifier_apply(modifier=dec.name)
 if body or cloth or hair or shoe:
  tri=o.modifiers.new('Faces triangulares','TRIANGULATE');bpy.ops.object.modifier_move_up(modifier=tri.name);bpy.ops.object.modifier_apply(modifier=tri.name)
  for p in o.data.polygons: p.use_smooth=False
 for v in o.data.vertices:
  if not v.groups:
   group=o.vertex_groups.get('Cabeça') or o.vertex_groups.new(name='Cabeça')
   group.add([v.index],1.0,'REPLACE')
 o.data.calc_loop_triangles();mesh_stats[n]=len(o.data.loop_triangles)
print('TRIANGLES',json.dumps(mesh_stats,ensure_ascii=False),sum(mesh_stats.values()))
def pt(o,p): o.rotation_euler=(Vector(p)-o.location).to_track_quat('-Z','Y').to_euler()
cam=s.camera
s.render.engine='CYCLES';s.cycles.samples=12;s.cycles.use_denoising=True
s.world.color=(.19,.22,.25)
for label,loc,target,scale,wh in [('Rosto',(.25,-2.6,1.65),(0,-.08,1.625),.36,(640,640)),('Perfil',(-3,-.04,1.13),(0,-.018,.88),1.93,(520,840)),('Corpo',(.72,-3,1.28),(0,0,.9),1.95,(600,850))]:
 cam.location=loc;pt(cam,target);cam.data.ortho_scale=scale
 s.render.resolution_x,s.render.resolution_y=wh;s.render.filepath=str(d/f'Professor_LowPoly_{label}.png');bpy.ops.render.render(write_still=True)
bpy.ops.object.select_all(action='DESELECT');rig.select_set(True)
for o in s.objects:
 if o.type=='MESH':o.select_set(True)
s.render.resolution_percentage=100
ref=bpy.data.images.load(str(d/'Professor_Referencia_Expressao_Suave.png'),check_existing=True);ref.pack();ref.use_fake_user=True
bpy.context.preferences.filepaths.save_version=0
bpy.ops.wm.save_as_mainfile(filepath=str(d/'Professor_LowPoly.blend'),compress=True)
bpy.ops.export_scene.gltf(filepath=str(d/'Professor_LowPoly.glb'),use_active_scene=True,use_selection=True,export_animations=False)
bpy.ops.export_scene.fbx(filepath=str(d/'Professor_LowPoly.fbx'),use_selection=True,path_mode='COPY',embed_textures=True,add_leaf_bones=False,bake_anim=False)

