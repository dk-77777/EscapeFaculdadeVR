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
        metal = group == 'Armarios'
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


for asset in ('office_notepads', 'desk_lamp_arm_01', 'potted_plant_02', 'book_encyclopedia_set_01'):
    bpy.ops.import_scene.gltf(filepath=str(base / asset / (asset + '.gltf')))
    for obj in list(bpy.context.selected_objects):
        if obj.type != 'MESH':
            continue
        name = obj.name
        offset = (0, 0, 0)
        if name.endswith('a4_stack'):
            group, budget, offset = 'Papeis', 210, (.45, -.175, 0)
        elif asset.startswith('desk'):
            group, budget = 'Luminaria', 2400
        elif asset.startswith('potted'):
            group = 'Vaso'
            budget = dict(pot=420, leaves=1660, dirt=96)[name.split('_')[-1]]
        elif asset.startswith('book') and name.endswith('01'):
            group, budget = 'Volume', 380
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


# Lockers at the cafeteria entrance. The front is -Z in Unity.
box(0, .06, .012, 1.43, .12, .306, '46484c', .008)
box(0, .952, 0, 1.52, 1.664, .344, 'c2beb1', .006)
box(0, 1.794, -.004, 1.535, .025, .361, 'dbd7cb', .005)
for i in range(4):
    x = (i - 1.5) * .374
    for j in range(4):
        y = .34 + j * .408
        box(x, y, -.174, .363, .399, .008, '281d23')
        box(x, y, -.184, .353, .39, .019, ('783347','803749','743245')[(i+2*j)%3], .005)
        for k in range(3):
            box(x, y+.123-.016*k, -.194, .15, .0065, .003, '361d2b')
        box(x+.128, y, -.196, .04, .08, .009, '382832')
        box(x+.128, y+.008, -.206, .021, .041, .016, 'b8b5aa', .003)
        box(x+.128, y-.024, -.202, .012, .012, .005, '868a85')
bpy.ops.object.select_all(action='SELECT')
bpy.ops.object.join()
collect(bpy.context.object, 'Armarios')
for key, part in parts.items():
    del part['lookup']
    print('CAMPUS', key, len(part['indices'])//3)
(base / 'campus.json').write_text(json.dumps(dict(parts=list(parts.values())), separators=(',', ':')))

# Keep editable meshes, with only the diffuse textures that ship with the game.
bpy.ops.object.select_all(action='SELECT')
bpy.ops.object.delete()
layout = {'Armarios': (-.92, 0, 0), 'Vaso': (.38, 0, 0), 'Luminaria': (1.16, 0, .12),
          'Volume': (1.59, 0, 0), 'Papeis': (1.87, 0, 0)}
for obj, group, offset in kit:
    bpy.context.scene.collection.objects.link(obj)
    obj.matrix_world.translation += Vector(offset) + Vector(layout[group])
    obj.name = group + ' ' + obj.data.materials[0].name
    for mat in obj.data.materials:
        if group == 'Armarios':
            mat.diffuse_color = tuple((x/255)**2.2 for x in bytes.fromhex(mat.name)) + (1,)
        elif mat.name.endswith('_light'):
            mat.node_tree.nodes.clear()
            out = mat.node_tree.nodes.new('ShaderNodeOutputMaterial')
            bulb = mat.node_tree.nodes.new('ShaderNodeEmission')
            bulb.location = (-280, 0)
            bulb.inputs['Color'].default_value = (1, .6, .27, 1)
            mat.node_tree.links.new(bulb.outputs[0], out.inputs[0])
        else:
            tree = mat.node_tree
            tree.nodes.clear()
            out = tree.nodes.new('ShaderNodeOutputMaterial')
            bsdf = tree.nodes.new('ShaderNodeBsdfPrincipled')
            bsdf.location = (-320, 0)
            tex = tree.nodes.new('ShaderNodeTexImage')
            tex.location = (-680, 0)
            src = next(base.glob('*/textures/' + mat.name + '_diff_1k.jpg'))
            tex.image = bpy.data.images.load(str(src), check_existing=True)
            tree.links.new(tex.outputs['Color'], bsdf.inputs['Base Color'])
            tree.links.new(bsdf.outputs[0], out.inputs[0])
            tree.nodes.active = tex
    obj.select_set(False)
bpy.data.orphans_purge(do_recursive=True)
for img in bpy.data.images:
    if img.source == 'FILE':
        img.pack()
        img.filepath = '//' + Path(img.filepath).name
for area in bpy.context.screen.areas:
    if area.type == 'VIEW_3D':
        view = area.spaces.active
        view.shading.color_type = 'TEXTURE'
        view.region_3d.view_location = (0, 0, .8)
        view.region_3d.view_distance = 4.4
        view.region_3d.view_rotation = (.774, .618, .082, .102)
dest = Path(__file__).resolve().parents[2] / 'SourceArt/Environment/Acervo.blend'
bpy.context.preferences.filepaths.save_version = 0
bpy.ops.wm.save_as_mainfile(filepath=str(dest), compress=True)
