"""Blender -b --factory-startup -P ../Tools/Production/campus13.py from Unity root."""
from pathlib import Path
import bpy, math, struct, random, bmesh
from mathutils import Vector
root=Path(__file__).resolve().parents[2]
out=root/'EscapeFaculdadeVR/Assets/Resources/Noite/Campus.bytes'
bpy.ops.wm.read_factory_settings(use_empty=True)
rng=random.Random(1312)
parts={}
colors=['182431','385771','b55035','e5ad4a','fff0c7','617b6b','94b6b9','322433','784a32','45e6ce','e7e5dd','183b52']
mats=[]
for c in colors:
 m=bpy.data.materials.new(c)
 m.diffuse_color=[(int(c[j:j+2],16)/255)**2.2 for j in (0,2,4)]+[1]
 mats.append(m)
def part(x,y,z,w,h,d,c,r=0,n=0,b=.002):
 if n:bpy.ops.mesh.primitive_cylinder_add(vertices=n,radius=.5,depth=1)
 else:bpy.ops.mesh.primitive_cube_add(size=1)
 o=bpy.context.object;o.dimensions=w,d,h
 bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
 if area=='Sala' and y<.6:z+=.63
 if area=='Hall' and y<.4:z+=.117
 if area=='Biblioteca' and y>2:y-=.0055
 o.location=x,-z,y;o.rotation_euler.z=r
 o.data.materials.append(mats[c])
 if b and min(w,h,d)>.009:
  mo=o.modifiers.new('Aresta','BEVEL');mo.width=min(b,min(w,h,d)*.15);mo.segments=1
  bpy.ops.object.modifier_apply(modifier=mo.name)
 parts.setdefault(area,[]).append(o)
def books(x,y,z,k=3):
 for i in range(k):
  a=i*.032+y;r=.14*math.sin(2*i+1);col=[1,2,5,3][i%4]
  for off,h,c in [(.002,.004,col),(.016,.024,4),(.03,.004,col)]:
   part(x,a+off,z,.24-(.009 if c==4 else 0),h,.312,c,r,b=0)
def mug(x,y,z):
 part(x,y+.056,z,.091,.112,.091,10,n=14)
 part(x,y+.112,z,.079,.002,.079,7,n=14)
 for off in (.031,.088):part(x+.06,y+off,z,.043,.011,.014,10)
 part(x+.079,y+.06,z,.01,.065,.014,10)
area='Sala'
part(-2.54,.222,-.14,.336,.444,.24,11,b=.047)
part(-2.54,.164,-.29,.301,.253,.111,1,b=.033)
for h in (.235,.374):part(-2.54,h,-(.351 if h<.3 else .266),.241,.012,.012,3)
for x in (-2.61,-2.47):part(x,.472,-.14,.028,.071,.03,0)
part(-2.54,.507,-.14,.165,.024,.03,0)
books(2.61,.766,-1.31,2)
part(-2.79,.79,-1.31,.081,.048,.146,3)
part(-2.79,.817,-1.31,.082,.008,.146,0)
area='Lab'
for x in (-4.77,-3.83,-8.77):
 part(x+.221,.91,10.865,.024,.006,.007,9)
 for j in range(6):
  part(x+.22+j*.02,.771,10.901-j*.029,.009,.009,.041,0,.58,b=0)
 part(x+.32,.783,10.696,.068,.034,.121,6,n=10)
books(-4.25,.766,10.7,1)
area='Corredor'
for x,z in [(1.19,7.8),(-1.19,17.52)]:
 part(x,.305,z,.355,.61,.355,1,n=16)
 for y,w,h,c in [(.55,.357,.053,5),(.627,.391,.066,0),(.662,.335,.007,6),(.667,.21,.006,0)]:
  part(x,y,z,w,h,w,c,n=16)
 part(x,.026,z,.366,.048,.366,0,n=16)
 part(x,.516,z,.358,.008,.358,6,n=16,b=0)
area='Biblioteca'
books(4.66,.766,11.8,4);books(8.64,.766,11.79,2)
for x in (4.55,5.94,7.33,8.72):
 for j in range(6):
  h=rng.uniform(.16,.245)
  part(x-.41+j*.065,2.08+h/2,16.89,.061,h,.184,rng.choice([1,2,5,7,11]),b=0)
  part(x-.41+j*.065,2.13,16.795,.06,.019,.008,4,b=0)
# Reading stand. Cover centers and title anchors match CampusActivities.BuildReadingDesk.
part(6.3,.856,15.493,1.49,.048,.42,8,b=.012)
part(6.3,.863,15.281,1.455,.008,.005,3,b=0)
for x in (5.629,6.971):
 part(x,1.224,15.615,.048,.694,.065,8)
part(6.3,1.482,15.54,1.496,.308,.064,8,b=.012)
part(6.3,1.482,15.503,1.466,.278,.018,11)
for x in (5.6,7):
 for h in (1.38,1.584):part(x,h,15.49,.012,.012,.007,3,b=0)
for k in range(4):
 x=5.775+.35*k
 # Bound spine, rear cover, cream page block and gilt head/tail bands.
 part(x,1.09,15.458,.292,.42,.012,7)
 part(x,1.09,15.414,.279,.405,.077,4)
 part(x-.142,1.09,15.406,.023,.421,.116,7,b=.007)
 for h in (.908,.932,1.248,1.272):part(x-.142,h,15.346,.021,.009,.005,3,b=0)
 part(x+.008,.94,15.352,.167,.005,.004,3,b=0)
 part(x+.008,1.26,15.352,.167,.005,.004,3,b=0)
 # Small gold pictograms printed in relief.
 def mark(dx,dy,w,h,c=3,a=0):
  part(x+.008+dx,1.181+dy,15.351,w,h,.004,c,b=0)
  if a:parts[area][-1].rotation_euler.y=a
 if k==0:
  for j in (-1,0,1):
   mark(0,j*.032,.096,.022)
   mark(.028,j*.032,.011,.009,4)
 elif k==1:
  mark(0,-.01,.069,.046);mark(0,-.043,.101,.006,4)
  for dx in (-.016,.012):mark(dx,.033,.008,.027,4,.27)
  for dy in (-.021,.007):mark(.044,dy,.024,.006)
  mark(.056,-.007,.006,.034)
 elif k==2:
  mark(0,0,.065,.065)
  for d in (-1,1):
   for t in (-.02,0,.02):
    mark(t,d*.042,.007,.015,4);mark(d*.042,t,.015,.007,4)
 else:
  mark(0,0,.09,.007,4);mark(0,.011,.007,.032,4)
  for dx in (-.044,.044):
   mark(dx,-.012,.007,.028,4);mark(dx,-.033,.033,.025)
  mark(0,.034,.034,.025)
area='Professor'
mug(-5.85,.768,21.815)
books(-4.98,.768,22.19,2)
area='Refeitorio'
for x,z in [(10.48,24),(7.57,20.4),(5.06,24)]:
 part(x,.78,z,.515,.028,.35,1,b=.016)
 part(x,.795,z,.474,.005,.308,6)
 part(x-.084,.813,z,.239,.033,.239,10,n=16)
 for i,c in enumerate((3,8,5,3)):
  part(x-.132+i%2*.097,.858,z-.042+i//2*.086,.093,.062,.086,c,n=9,b=.012)
 mug(x+.136,.797,z)
 part(x+.163,.902,z+.101,.082,.21,.074,2)
 part(x+.163,.956,z+.101,.084,.071,.076,4)
area='Hall'
for x in (-.86,.86):
 part(x,.148,29.79,.16,.296,.026,6)
 for y in (.048,.24):part(x,y,29.768,.018,.018,.019,0)
for i in range(3):
 part(1.087,1.352+.127*(1-i),29.61,.028,.064,.021,[3,6,5][i])
def pack(fmt,*args):f.write(struct.pack('<'+fmt,*args))
with out.open('wb') as f:
 pack('i',len(parts))
 for name,obs in parts.items():
  bpy.ops.object.select_all(action='DESELECT')
  for o in obs:o.select_set(True)
  bpy.context.view_layer.objects.active=obs[0]
  bpy.ops.object.join();o=obs[0];o.name=name
  bpy.ops.object.origin_set(type='ORIGIN_GEOMETRY',center='BOUNDS')
  me=o.data
  bm=bmesh.new();bm.from_mesh(me);assert all(e.is_manifold for e in bm.edges)
  bm.free();me.calc_loop_triangles()
  vs=[];ix=[];lookup={}
  for t in me.loop_triangles:
   mat=o.material_slots[t.material_index].material
   n=(o.matrix_world.to_3x3()@t.normal).normalized()
   axis=max(range(3),key=lambda j:abs(n[j]))
   # (x,z,-y) is a rotation, so it preserves the winding of each face.
   for i in t.vertices:
    v=o.matrix_world@me.vertices[i].co
    key=(i,tuple(round(a,5) for a in n),mat.name)
    if key not in lookup:
     lookup[key]=len(vs)
     vs.append((v.x,v.z,-v.y,n.x,n.z,-n.y,v[(axis+1)%3],v[(axis+2)%3],*bytes.fromhex(mat.name)))
    ix.append(lookup[key])
  for j in range(0,len(ix),3):
   a,b,c=(Vector(vs[k][:3]) for k in ix[j:j+3])
   assert (b-a).cross(c-a).dot(Vector(vs[ix[j]][3:6]))>0, (name,j)
  print(name,len(vs),len(ix)//3)
  pack('B',len(name));f.write(name.encode());pack('ii',len(vs),len(ix))
  for row in vs:pack('8f3B',*row)
  pack('H'*len(ix),*ix)
bpy.context.preferences.filepaths.save_version=0
bpy.ops.wm.save_as_mainfile(filepath=str(root/'SourceArt/Environment/Detalhes.blend'),compress=True)
