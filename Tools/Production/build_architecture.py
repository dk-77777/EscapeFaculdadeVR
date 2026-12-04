"""Blender CLI: original modular college kit; no private media is imported.

Run from Git root: blender --background --python Tools/Production/build_architecture.py
Metric coordinates in this script are Unity (x, up, forward). FBX/Unity bounds
are checked independently by ArchitecturePilotSetup before assembling the pilot.
"""
import bpy
import bmesh
import json
import math
from pathlib import Path
from mathutils import Vector

ROOT = Path(__file__).resolve().parents[2]
ART = ROOT / 'EscapeFaculdadeVR/Assets/_EscapeFaculdade/Art/Environment/Architecture'
SOURCE = ROOT / 'SourceArt/Environment'
EVIDENCE = ROOT / 'EscapeFaculdadeVR/Docs/Production/Evidence'
for folder in (ART, SOURCE, EVIDENCE):
    folder.mkdir(parents=True, exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.filepaths.save_version = 0
scene = bpy.context.scene
scene.unit_settings.system = 'METRIC'
scene.unit_settings.scale_length = 1

palette = {
    'Plaster': ((.77, .735, .66, 1), 0, .78),
    'Aluminium': ((.63, .67, .69, 1), .7, .26),
    'Glass': ((.72, .85, .86, .14), 0, .12),
    'RedBand': ((.62, .018, .026, 1), 0, .44),
    'Skirting': ((.28, .30, .30, 1), 0, .65),
    'OchreFloor': ((.50, .34, .205, 1), 0, .30),
    'CeilingPanel': ((.82, .81, .76, 1), 0, .82),
    'CeilingRail': ((.66, .68, .67, 1), .25, .4),
    'LightLens': ((.92, .94, .90, 1), 0, .38),
}
materials = {}
for name, (color, metal, rough) in palette.items():
    mat = bpy.data.materials.new(name)
    mat.diffuse_color = color
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes.get('Principled BSDF')
    bsdf.inputs['Base Color'].default_value = color
    bsdf.inputs['Metallic'].default_value = metal
    bsdf.inputs['Roughness'].default_value = rough
    if name == 'Glass':
        bsdf.inputs['Transmission Weight'].default_value = .8
        bsdf.inputs['Alpha'].default_value = .22
    materials[name] = mat

modules = []
active_root = None
active_parts = None


def begin(name, colliders):
    global active_root, active_parts
    root = bpy.data.objects.new(name, None)
    scene.collection.objects.link(root)
    active_root, active_parts = root, []
    modules.append({'name': name, 'root': root, 'parts': active_parts, 'colliders': colliders})


def uv_metric(obj):
    mesh = obj.data
    uv = mesh.uv_layers.new(name='UVMap') if not mesh.uv_layers else mesh.uv_layers.active
    for face in mesh.polygons:
        axis = max(range(3), key=lambda i: abs(face.normal[i]))
        axes = [i for i in range(3) if i != axis]
        for loop_index in face.loop_indices:
            pos = mesh.vertices[mesh.loops[loop_index].vertex_index].co
            uv.data[loop_index].uv = (pos[axes[0]], pos[axes[1]])


def finish_part(obj, name, mat, bevel=0):
    obj.name = name
    obj.parent = active_root
    bpy.context.view_layer.objects.active = obj
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    if bevel:
        modifier = obj.modifiers.new('Small physical edge radius', 'BEVEL')
        modifier.width = bevel
        modifier.segments = 2
        bpy.ops.object.modifier_apply(modifier=modifier.name)
    bm = bmesh.new()
    bm.from_mesh(obj.data)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(obj.data)
    bm.free()
    obj.data.materials.clear()
    obj.data.materials.append(materials[mat])
    uv_metric(obj)
    active_parts.append(obj)
    return obj


def box(name, pos, size, mat='Plaster', bevel=.004):
    bpy.ops.mesh.primitive_cube_add(size=1, location=(pos[0], pos[2], pos[1]))
    obj = bpy.context.object
    obj.dimensions = (size[0], size[2], size[1])
    return finish_part(obj, name, mat, min(bevel, min(size) * .22))


def tube(name, points, radius=.012, mat='Aluminium', sides=8):
    # Stable rings along a planar C handle; endpoint mounts are separate.
    vertices, faces = [], []
    for i, p in enumerate(points):
        previous, following = points[max(0, i-1)], points[min(len(points)-1, i+1)]
        tangent = (Vector(following)-Vector(previous)).normalized()
        right = tangent.cross(Vector((0, 0, 1))).normalized()
        normal = tangent.cross(right).normalized()
        for j in range(sides):
            offset = right*math.cos(j*math.tau/sides)*radius + normal*math.sin(j*math.tau/sides)*radius
            q = Vector(p)+offset
            vertices.append((q.x, q.z, q.y))
        if i:
            for j in range(sides):
                a, b = (i-1)*sides+j, (i-1)*sides+(j+1)%sides
                faces.append((a, b, b+sides, a+sides))
    faces += [tuple(reversed(range(sides))), tuple(range((len(points)-1)*sides,len(points)*sides))]
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata(vertices, [], faces)
    mesh.update()
    obj = bpy.data.objects.new(name, mesh)
    scene.collection.objects.link(obj)
    return finish_part(obj, name, mat)


def cb(pos, size):
    return {'center': list(pos), 'size': list(size)}


def skirting(width):
    for z in (-.094, .094):
        box('Grey baseboard', (0, .06, z), (width, .12, .025), 'Skirting', .003)


begin('WallPlain_3m', [cb((0,1.55,0),(3,3.1,.16))])
box('Plaster solid', (0,1.55,0),(3,3.1,.16),bevel=.0007)
skirting(3)

begin('WallWindow_3m', [cb((0,1.55,0),(3,3.1,.16))])
box('Low plaster', (0,.525,0),(3,1.05,.16))
box('Header plaster', (0,2.895,0),(3,.41,.16))
for x in (-1.46,1.46):
    box('Plaster jamb', (x,1.87,0),(.08,1.64,.16))
for x in (-1.405,-.47,.47,1.405):
    box('Aluminium vertical', (x,1.87,0),(.045,1.64,.085),'Aluminium',.002)
for y in (1.075,1.88,2.665):
    box('Aluminium horizontal', (0,y,0),(2.85,.045,.085),'Aluminium',.002)
for x in (-.94,0,.94):
    box('Glazing', (x,1.87,0),(.89,1.55,.008),'Glass',.001)
skirting(3)

begin('WallDoor_1_4m', [cb((-.75,1.55,0),(.1,3.1,.16)),cb((.75,1.55,0),(.1,3.1,.16)),cb((0,2.675,0),(1.4,.85,.16))])
for x in (-.75,.75):
    box('Plaster jamb', (x,1.55,0),(.1,3.1,.16))
box('Plaster header', (0,2.675,0),(1.4,.85,.16))
for x in (-.71,.71):
    box('Door jamb', (x,1.12,0),(.045,2.24,.19),'Aluminium',.003)
box('Door lintel', (0,2.235,0),(1.46,.045,.19),'Aluminium',.003)

begin('DoorFrame_0_9m', [cb((-.505,1.14,0),(.07,2.28,.17)),cb((.505,1.14,0),(.07,2.28,.17)),cb((0,2.255,0),(.94,.05,.17))])
for x in (-.505,.505):
    box('White jamb', (x,1.14,0),(.07,2.28,.17),'CeilingPanel',.004)
box('White lintel', (0,2.255,0),(.94,.05,.17),'CeilingPanel',.004)

begin('GlassDoorLeaf_0_9m', [cb((.44,1.085,0),(.88,2.17,.025))])
box('Clear door leaf', (.44,1.085,0),(.88,2.17,.012),'Glass',.002)
for sign in (-1,1):
    box('Generic red band', (.44,1.03,sign*.007),(.88,.105,.002),'RedBand',.0003)
    points = [(.69+.075*math.sin(t),1.23+.22*math.cos(t),sign*.06) for t in [i*math.pi/16 for i in range(17)]]
    tube('Curved pull handle', points, .012)
    for y in (1.01,1.45):
        box('Handle mounting post', (.69,y,sign*.035),(.028,.028,.05),'Aluminium',.003)
for y in (.25,1.85):
    box('Hinge hardware', (.015,y,0),(.065,.08,.05),'Aluminium',.005)

begin('Floor_3m', [cb((0,-.06,0),(3,.12,3))])
box('Polished ochre slab', (0,-.06,0),(3,.12,3),'OchreFloor',.0004)

begin('Ceiling_0_6m', [])
box('Ceiling support', (0,.035,0),(.6,.04,.6),'CeilingRail',.001)
box('Modular ceiling panel', (0,0,0),(.58,.025,.58),'CeilingPanel',.002)

begin('Ceiling_3m', [cb((0,.03,0),(3,.06,3))])
box('Ceiling support', (0,.035,0),(3,.04,3),'CeilingRail',.001)
for x in range(5):
    for z in range(5):
        box('Modular ceiling panel', (-1.2+x*.6,0,-1.2+z*.6),(.58,.025,.58),'CeilingPanel',.002)

begin('Luminaire_1_2m', [])
box('Luminaire housing', (0,-.027,0),(1.2,.055,.30),'Aluminium',.006)
box('Diffuser', (0,-.058,0),(1.12,.012,.255),'LightLens',.004)
for z in (-.07,0,.07):
    box('Diffuser channel', (0,-.065,z),(1.08,.008,.008),'CeilingPanel',.001)

begin('Column_0_4m', [cb((0,1.55,0),(.4,3.1,.4))])
box('Column', (0,1.55,0),(.4,3.1,.4),'Plaster',.012)
box('Column base', (0,.07,0),(.415,.14,.415),'Skirting',.004)

begin('Skirting_3m', [])
box('Baseboard', (0,.06,0),(3,.12,.025),'Skirting',.003)

begin('Louver_3m', [cb((0,.9,0),(3,1.8,.12))])
for x in (-1.48,1.48):
    box('Outer jamb', (x,.9,0),(.04,1.8,.12),'CeilingPanel',.002)
for y in (.02,1.78):
    box('Outer rail', (0,y,0),(3,.04,.12),'CeilingPanel',.002)
for i in range(16):
    obj=box('Horizontal louver', (0,.10+i*.106,0),(2.92,.055,.10),'CeilingPanel',.002)
    obj.rotation_euler.x = math.radians(18)

begin('CoveredBeam_3m', [cb((0,-.125,0),(3,.25,.35))])
box('Covered circulation beam', (0,-.125,0),(3,.25,.35),'Plaster',.008)

begin('TactileBars_0_6m', [])
for i in range(3):
    box('Raised metal bar', (-.10+i*.1,.004,0),(.025,.008,.48),'Aluminium',.003)

begin('TactileDots_0_6m', [])
for x in range(6):
    for z in range(6):
        bpy.ops.mesh.primitive_cylinder_add(vertices=8, radius=.012, depth=.006, location=(-.25+x*.1,-.25+z*.1,.004))
        finish_part(bpy.context.object,'Raised metal dot','Aluminium')

begin('WindowExterior_3m', [cb((0,.9,0),(3,1.8,.08))])
for x in (-1.48,-.5,.5,1.48):
    box('Window vertical', (x,.9,0),(.045,1.8,.08),'CeilingPanel',.002)
for y in (.025,.6,1.2,1.775):
    box('Window horizontal', (0,y,0),(3,.045,.08),'CeilingPanel',.002)
box('External glazing', (0,.9,0),(2.94,1.74,.008),'Glass',.001)

begin('UnitCalibration', [])
box('Calibration positive axes', (.25,.5,.75),(.5,1,1.5),'RedBand',.001)

# Merge parts by material to keep draw calls bounded, without changing pivots.
report = {'blender': bpy.app.version_string, 'units':'metres, Unity Y up; bottom-centre pivots except explicit door hinge',
          'reference':'Observed architectural language only; topology and dimensions estimated.', 'modules':[]}
for index, module in enumerate(modules):
    root, parts = module['root'], module['parts']
    merged=[]
    groups={mat.name:[p for p in parts if p.data.materials[0] == mat] for mat in materials.values()}
    for mat in materials.values():
        group=groups[mat.name]
        if not group: continue
        bpy.ops.object.select_all(action='DESELECT')
        for obj in group: obj.select_set(True)
        bpy.context.view_layer.objects.active=group[0]
        if len(group) > 1: bpy.ops.object.join()
        joined=bpy.context.object
        joined.name=module['name']+'_'+mat.name
        # Vertex positions are made relative to the module pivot, not the first part.
        bpy.context.scene.cursor.location=(0,0,0)
        bpy.ops.object.origin_set(type='ORIGIN_CURSOR')
        merged.append(joined)
    module['parts']=merged
    bpy.ops.object.select_all(action='DESELECT')
    root.select_set(True)
    for obj in merged: obj.select_set(True)
    bpy.context.view_layer.objects.active=root
    bpy.ops.export_scene.fbx(filepath=str(ART/(module['name']+'.fbx')), use_selection=True,
        object_types={'EMPTY','MESH'}, apply_unit_scale=True, apply_scale_options='FBX_SCALE_UNITS',
        axis_forward='-Z', axis_up='Y', bake_space_transform=True,
        mesh_smooth_type='FACE', use_triangles=True, bake_anim=False, add_leaf_bones=False)
    triangles=sum(sum(len(p.vertices)-2 for p in obj.data.polygons) for obj in merged)
    report['modules'].append({'name':module['name'], 'triangles':triangles, 'meshCount':len(merged),
        'colliders':module['colliders'], 'uv':'metric planar UV0; Unity generates lightmap UV1',
        'pivot':'left bottom hinge' if module['name'].startswith('GlassDoorLeaf') else 'bottom centre / declared module origin'})
    root.location=(index%4*4.4, index//4*4.4,0)

report['totalTriangles']=sum(m['triangles'] for m in report['modules'])
(EVIDENCE/'05_blender_kit.json').write_text(json.dumps(report,indent=2),encoding='utf-8')
(ART/'architecture_colliders.json').write_text(json.dumps({'modules':report['modules']},indent=2),encoding='utf-8')
bpy.ops.wm.save_as_mainfile(filepath=str(SOURCE/'ArchitectureKit.blend'))

# Neutral library overview. Unity screenshots remain the proof of game integration.
bpy.ops.object.camera_add(location=(20,-18,16))
camera=bpy.context.object
camera.rotation_euler=(Vector((6,6,1))-camera.location).to_track_quat('-Z','Y').to_euler()
camera.data.type='ORTHO'
camera.data.ortho_scale=24
scene.camera=camera
scene.world=bpy.data.worlds.new('Neutral world')
scene.world.use_nodes=True
scene.world.node_tree.nodes['Background'].inputs[0].default_value=(.68,.71,.75,1)
scene.world.node_tree.nodes['Background'].inputs[1].default_value=.7
for location, energy, size in [((2,-3,12),1800,12),((12,10,10),1400,10)]:
    bpy.ops.object.light_add(type='AREA',location=location)
    light=bpy.context.object
    light.data.energy=energy
    light.data.shape='DISK'
    light.data.size=size
    light.rotation_euler=(Vector((6,6,0))-light.location).to_track_quat('-Z','Y').to_euler()
scene.render.engine='CYCLES'
scene.cycles.samples=24
scene.cycles.use_denoising=True
scene.render.resolution_x=1600
scene.render.resolution_y=1200
scene.render.resolution_percentage=100
scene.render.image_settings.file_format='PNG'
scene.render.filepath=str(EVIDENCE/'05_blender_kit.png')
scene.view_settings.view_transform='AgX'
bpy.ops.wm.save_as_mainfile(filepath=str(SOURCE/'ArchitectureKit.blend'))
bpy.ops.render.render(write_still=True)
print('ARCHITECTURE_KIT_EXPORTED', len(modules), report['totalTriangles'])
