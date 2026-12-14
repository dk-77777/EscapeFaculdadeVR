"""Blender 5.2, run with --background --factory-startup --python night_props.py.
Build in an isolated session. Export game-space mesh data via the system temp folder."""
import bpy, math, os, json, tempfile
from pathlib import Path

bpy.ops.wm.read_factory_settings(use_empty=True)
palette = ['13252a','2e4349','627e7e','95aba6','080f11','17433f','ec442d','fbc56c','a9d4ce','e1dacf','773b31','151c21','657379','354945']
mats=[]
for code in palette:
    m=bpy.data.materials.new(code)
    m.diffuse_color=tuple((x/255)**2.2 for x in bytes.fromhex(code))+(1,)
    mats.append(m)
props={}
def piece(p,sz,c,bevel=0,spin=0,cyl=False):
    x,y,z=p
    if cyl: bpy.ops.mesh.primitive_cylinder_add(vertices=12,radius=.5,depth=1)
    else: bpy.ops.mesh.primitive_cube_add(size=1)
    o=bpy.context.object
    o.location=x,z,y
    if cyl:
        o.dimensions=sz
        o.rotation_euler.x=math.pi/2
    else:
        o.dimensions=sz[0],sz[2],sz[1]
        o.rotation_euler.y=spin
    o.data.materials.append(mats[c])
    bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
    if bevel:
        b=o.modifiers.new('Arestas','BEVEL')
        b.width=min(bevel,min(sz)*.40)
        b.segments=1
        b.limit_method='ANGLE'
        bpy.ops.object.modifier_apply(modifier=b.name)
def box(x,y,z,w,h,d,c,b=0,a=0):
    piece((x,y,z),(w,h,d),c,b,a)
def bolt(x,y,z,r=.019):
    piece((x,y,z),(r,r,.007),3,.001,cyl=True)
    box(x,y,z-.004,r*.62,r*.1,.002,4,0,.6)
def export(name):
    bpy.ops.object.select_all(action='SELECT')
    bpy.context.view_layer.objects.active=bpy.context.selected_objects[0]
    bpy.ops.object.join()
    bpy.context.scene.cursor.location=(0,0,0)
    bpy.ops.object.origin_set(type='ORIGIN_CURSOR')
    o=bpy.context.object
    o.name=name
    m=o.data
    m.calc_loop_triangles()
    v=[]; n=[]; c=[]; t=[]
    for f in m.polygons:
        for i in f.vertices:
            x,z,y=m.vertices[i].co
            v.append(dict(x=x,y=y,z=z))
            x,z,y=f.normal
            n.append(dict(x=x,y=y,z=z))
            c.append(o.material_slots[f.material_index].material.name)
    for tri in m.loop_triangles:
        assert tri.area>1e-10
        t.extend(reversed(list(tri.loops)))
    print(name,len(t)//3,'triangles')
    props[name]=dict(vertices=v,normals=n,colors=c,indices=t)
    o.hide_set(True)

# Glass door with opaque kick plate, dark fluted panel, smoked upper pane and push bar.
for x in [.031,.854]:
    box(x,1.085,-.042,.06,2.17,.088,1,.007)
    box(x,1.085,-.09,.009,2.14,.004,3)
for y in [.04,1.04,2.125]:
    box(.443,y,-.045,.79,.08,.08,2,.006)
box(.442,.538,-.032,.77,.93,.047,0,.008)
box(.442,.17,-.062,.74,.15,.016,2,.004)
for i in range(12):
    box(.10+i*.062,.624,-.061,.011,.7,.014,1,.003)
for x in [.12,.76]:
    bolt(x,.17,-.073)
    box(x,1.04,-.115,.065,.095,.09,4,.008)
box(.442,1.04,-.167,.695,.054,.042,3,.01)
box(.442,1.045,-.19,.54,.037,.008,10,.003)
for i in range(3):
    box(.026,.27+i*.844,-.089,.038,.126,.033,3,.006)
for i in range(5):
    box(.44,1.18+i*.045,-.044,.759,.02,.002,2)
export('PortaNoturna')

# Powder-coated keypad with inset LCD, narrow louvers and tamper screws.
box(0,0,.005,.755,1.065,.095,1,.024)
box(0,0,-.043,.708,1.006,.012,0,.005)
box(0,.34,-.048,.56,.174,.022,2,.007)
box(0,.34,-.061,.54,.153,.008,4,.003)
for x in [-.328,.328]:
    for y in [-.469,.47]: bolt(x,y,-.052,.023)
for i in range(15):
    box(-.232+i*.025,.466,-.052,.013,.031,.005,4,.001)
for i in range(3): box(.19+i*.031,.466,-.053,.019,.012,.008,7 if i==0 else 2)
for i in range(4):
    for j in range(3): box(-.2+.2*j,.14-.17*i,-.055,.181,.15,.02,4,.006)
export('LeitorIndustrial')

# Caged beacon.
box(0,0,0,.315,.156,.085,0,.018)
box(0,0,-.05,.268,.116,.06,2,.01)
box(0,0,-.088,.24,.09,.055,6,.022)
box(0,0,-.116,.201,.024,.004,7,.002)
for x in [-.098,-.052,0,.052,.098]:
    box(x,0,-.119,.009,.118,.012,1,.002)
for x in [-.143,.143]: bolt(x,0,-.045,.017)
export('LuzGrade')

# Blackboard rails and chalk.
for y in [-.72,.72]:
    box(0,y,-.043,2.34,.042,.055,2,.005)
    box(0,y+.01,-.071,2.32,.005,.002,3)
for x in [-1.15,1.15]:
    box(x,0,-.042,.04,1.454,.055,2,.006)
    for y in [-.7,.7]: bolt(x,y,-.07,.022)
box(0,-.705,-.102,2.23,.017,.104,2,.004)
box(0,-.695,-.149,2.23,.022,.014,3,.003)
box(.7,-.66,-.10,.18,.064,.091,11,.007)
box(.7,-.635,-.10,.18,.033,.095,10,.005)
for i in range(3): box(-.92+i*.152,-.681,-.11,.10,.017,.02,9 if i!=2 else 7,.004)
export('MolduraLousa')

# Exam scripts. Raised folds and printed rules, no additional puzzle codes.
box(0,0,0,.21,.002,.297,9)
box(-.046,.0017,.11,.07,.0006,.012,11)
box(.06,.0017,.11,.042,.0006,.012,10)
for i in range(13):
    box(-.01,.0017,.083-i*.014,.14 if i%4 else .097,.0006,.002,12)
box(-.074,.004,-.136,.04,.003,.008,10)
export('Prova')
layout = {'PortaNoturna':(-2.45,0,0), 'LeitorIndustrial':(-.65,0,1.15),
          'LuzGrade':(-.65,0,1.94), 'MolduraLousa':(1.26,0,1.23), 'Prova':(-.74,-.34,.01)}
for o in bpy.context.scene.objects:
    o.hide_set(False)
    o.location=layout[o.name]
    o.select_set(False)
for area in bpy.context.screen.areas:
    if area.type == 'VIEW_3D':
        space = area.spaces.active
        space.shading.color_type='MATERIAL'
        space.region_3d.view_location=(0,0,1.1)
        space.region_3d.view_distance=5.8
        space.region_3d.view_rotation=(.766,.643,0,0)
with open(os.path.join(tempfile.gettempdir(),'escape_props.json'),'w') as f:
    json.dump(props,f)
dest = Path(__file__).resolve().parents[2]/'SourceArt/Environment/Noturno.blend'
bpy.ops.wm.save_as_mainfile(filepath=str(dest),compress=True)
