"""Blender 5.2. Put Poly Haven 1K glTF downloads in <temp>/EFVR_CampusArt_1214/<id>/.
Run with --background --factory-startup --python. Saves an editable kit and Unity-space meshes."""
import bpy
import json
import tempfile
from mathutils import Vector
from pathlib import Path

base = Path(tempfile.gettempdir()) / 'EFVR_CampusArt_1214'
bpy.ops.wm.read_factory_settings(use_empty=True)
parts = {}
kit = []


def collect(obj, group, offset=(0, 0, 0)):
    kit.append((obj.copy(), group, offset))
    mesh = obj.data
    mesh.calc_loop_triangles()
    normal_matrix = obj.matrix_world.to_3x3().inverted().transposed()
    uv_layer = mesh.uv_layers.active
    normals = mesh.corner_normals
    for tri in mesh.loop_triangles:
        mat = obj.material_slots[tri.material_index].material.name
        if mat == 'classic_laptop_screen':
            mat = '142531'
        if mat == 'CoffeeCart_01_mugs':
            mat = 'f3e4c4'
        metal = len(mat) == 6
        key = (group, 'Aco' if metal else mat)
        dest = parts.setdefault(key, dict(group=group, material=key[1], vertices=[], normals=[],
                                          uv=[], indices=[], colors=[], lookup={}))
        for loop in reversed(tri.loops):
            x, z, y = obj.matrix_world @ mesh.vertices[mesh.loops[loop].vertex_index].co + Vector(offset)
            nx, nz, ny = (normal_matrix @ normals[loop].vector).normalized()
            u, v = uv_layer.data[loop].uv if not metal else (0, 0)
            attr = (x, y, z, nx, ny, nz, u, v, mat)
            if attr not in dest['lookup']:
                dest['lookup'][attr] = len(dest['vertices'])
                dest['vertices'].append(dict(x=x, y=y, z=z))
                dest['normals'].append(dict(x=nx, y=ny, z=nz))
                dest['uv'].append(dict(x=u, y=v))
                if metal:
                    dest['colors'].append(int(mat, 16))
            dest['indices'].append(dest['lookup'][attr])


for asset in ('CoffeeCart_01','stationery_supplies','classic_laptop'):
    bpy.ops.import_scene.gltf(filepath=str(base / asset / (asset + '.gltf')))
    for obj in list(bpy.context.selected_objects):
        if obj.type != 'MESH':
            continue
        offset = (0,0,0)
        name = obj.name
        if asset.startswith('Coffee'):
            group, budget = 'Cafe', (2250 if name.endswith('cart') else 4200)
            if name.endswith('mugs'):
                group, budget, offset = 'Louca', 680, (-.4,.17,-1.056)
        elif asset.startswith('classic'):
            group, budget = 'Micro', (2220 if name == asset else 320)
        elif name.endswith('pen_blue'):
            group,budget,offset = 'Caneta',120,(.066,0,-.029)
        elif name.endswith('pencilcup'):
            group,budget,offset = 'PortaCanetas',260,(-.097,0,.074)
        else:
            continue
        obj.data.calc_loop_triangles()
        ratio = budget / len(obj.data.loop_triangles)
        if ratio < 1:
            bpy.context.view_layer.objects.active = obj
            mod = obj.modifiers.new('Cardboard', 'DECIMATE')
            mod.ratio = ratio
            bpy.ops.object.modifier_apply(modifier=mod.name)
        collect(obj, group, offset)
    bpy.ops.object.select_all(action='SELECT')
    bpy.ops.object.delete()


def box(x, y, z, w, h, d, color, bevel=0):
    bpy.ops.mesh.primitive_cube_add(size=1, location=(x, z, y))
    obj = bpy.context.object
    obj.dimensions = w, d, h
    obj.data.materials.append(bpy.data.materials.get(color) or bpy.data.materials.new(color))
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    if bevel:
        mod = obj.modifiers.new('Dobras', 'BEVEL')
        mod.width = bevel
        mod.segments = 1
        bpy.ops.object.modifier_apply(modifier=mod.name)



def finish(name):
    bpy.context.view_layer.update()
    for obj in list(bpy.context.scene.objects):
        collect(obj,name)
    bpy.ops.object.select_all(action='SELECT')
    bpy.ops.object.delete()

ink,oil,edge,trim,honey,sea,wood,sand = '0d1920','20323d','465961','90a5a6','ffac48','55e7ce','805335','d7ac77'
# Document reader. Recessed screen, folded aluminium rails and vent grille
box(0,0,.038,.86,1.04,.145,ink,.045)
box(0,0,-.033,.81,1,.079,trim,.031)
box(0,0,-.062,.784,.978,.06,oil,.025)
box(0,.086,-.097,.703,.636,.022,edge,.01)
box(0,.086,-.11,.677,.614,.014,ink,.006)
box(0,.275,-.119,.62,.005,.004,edge)
for x in (-.36,.36):
    for y in (-.444,.444):
        box(x,y,-.096,.019,.019,.009,trim,.004)
        box(x,y,-.101,.013,.004,.002,ink)
for y in (.145,.042,-.061):
    box(0,y,-.12,.588,.085,.008,oil,.003)
box(0,-.32,-.104,.60,.116,.044,ink,.018)
box(0,-.318,-.126,.536,.04,.018,edge,.007)
for i in range(14):
    box(.082+.018*i,-.428,-.095,.009,.042,.012,ink,.003)
box(-.25,-.429,-.095,.117,.017,.012,honey)
finish('Leitor')
box(0,0,0,1,1,1,'ffffff',.114)
finish('Tecla')
# Sloping foot & grommet for the existing keypad
box(0,-.563,0,.68,.175,.154,oil,.025)
box(0,-.63,.03,.70,.071,.462,ink,.027)
box(0,-.604,.03,.68,.027,.441,edge,.012)
box(0,-.55,-.08,.651,.113,.021,ink,.008)
box(0,-.48,-.061,.58,.009,.006,honey)
box(0,-.27,.099,.295,.645,.111,edge,.023)
for i in range(6):
    box(-.126+i*.05,-.026,.16,.024,.12,.015,ink)
finish('Base')
# Circulation desk with walnut battens and inset metal skirting
box(0,.06,0,1.63,.12,.49,ink,.014)
box(0,.437,0,1.71,.684,.545,oil,.018)
for i in range(23):
    box((i-11)*.072,.448,-.284,.065,.645,.042,('845b41','946246','855538')[i%3],.005)
box(0,.767,0,1.79,.023,.61,honey,.005)
box(0,.803,0,1.85,.058,.654,sand,.012)
box(0,.524,-.317,.96,.223,.033,ink,.014)
for x in (-.835,.835):
    box(x,.448,-.29,.04,.68,.042,trim,.006)
finish('Balcao')
# Card drawer, dark slot with trim, card slides over the front
box(0,-.06,.055,.488,.12,.324,oil,.015)
for x in (-.219,.219):
    box(x,.017,.04,.043,.127,.324,edge,.01)
box(0,.015,.182,.425,.145,.04,ink,.01)
box(0,.099,.047,.492,.046,.324,trim,.011)
box(0,.121,.053,.446,.006,.272,oil)
box(0,.047,-.114,.112,.012,.01,honey)
finish('Arquivo')
box(0,.009,-.15,.304,.038,.047,trim,.009)
box(0,-.007,-.174,.252,.013,.008,ink)
finish('Puxador')
# Shelf labels
box(0,0,0,1.198,.204,.057,wood,.009)
box(0,0,-.029,1.15,.173,.014,'eedfbd',.004)
for x in (-.553,.553):
    box(x,0,-.038,.016,.016,.007,edge,.003)
finish('Indice')
# Adhesive edge, curl and shadow
box(0,0,0,.182,.183,.002,'ffda63')
box(0,.073,-.0015,.182,.036,.002,'f6bd48')
box(0,-.105,-.005,.182,.03,.002,'fed167')
bpy.context.object.rotation_euler.x=-.33
finish('Bilhete')
# Clip frame for office and study desk
box(0,0,0,1.62,.874,.036,'885838',.012)
box(0,0,-.019,1.545,.801,.012,'fce9c2',.005)
box(0,.221,-.027,1.415,.007,.003,wood)
box(0,.396,-.034,.343,.116,.037,edge,.012)
box(0,.369,-.053,.308,.021,.014,trim,.005)
finish('Prancheta')
# Floor-mounted exit beacon
for x in (-.435,.435):
    box(x,-.785,.043,.045,1.53,.062,edge,.008)
    box(x,-1.518,.043,.235,.06,.274,ink,.014)
box(0,0,0,1.135,.325,.069,trim,.025)
box(0,0,-.037,1.107,.297,.018,'10554e',.008)
box(0,.186,0,1.03,.022,.051,sea,.009)
finish('Saida')
# Keep the authoring geometry, with real material colours and editable parts.
groups = {}
for obj, name, offset in kit:
    if name not in groups:
        parent = bpy.data.objects.new(name, None)
        bpy.context.scene.collection.objects.link(parent)
        parent.location = ((len(groups) % 5) * 3, (len(groups) // 5) * 2, 0)
        groups[name] = parent
    bpy.context.scene.collection.objects.link(obj)
    obj.parent = groups[name]
    obj.location += Vector(offset)
    for slot in obj.material_slots:
        label = slot.material.name
        if len(label) == 6:
            slot.material.diffuse_color = tuple((int(label[i:i+2], 16) / 255) ** 2.2 for i in (0,2,4)) + (1.0,)
bpy.ops.file.pack_all()
bpy.ops.wm.save_as_mainfile(filepath=str(base / 'Oficina.blend'), compress=True)
for part in parts.values():
    del part['lookup']
    print(part['group'],part['material'],len(part['indices'])//3)
(base/'scene5.json').write_text(json.dumps(dict(parts=list(parts.values()))))
