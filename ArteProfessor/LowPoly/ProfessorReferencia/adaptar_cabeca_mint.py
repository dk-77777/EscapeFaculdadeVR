"""Fit the CC0 Bearded Man Head from Mint to the existing professor rig."""
from pathlib import Path
import math
import bmesh
import bpy
import numpy as np
from mathutils import Vector

folder = Path(__file__).resolve().parent
scene = bpy.context.scene
old_head = next(o for o in scene.objects if o.name == 'Rosto e cabelo')
rig = old_head.parent
original = set(scene.objects)
bpy.ops.import_scene.gltf(filepath=str(folder / 'Bearded_Man_Head_Mint.glb'))
head = next(o for o in scene.objects if o not in original and o.type == 'MESH')

# Keep the professor's existing acetate frames as part of the replacement.
frames = old_head.copy()
frames.data = old_head.data.copy()
old_head.users_collection[0].objects.link(frames)
bm = bmesh.new()
bm.from_mesh(frames.data)
slot = next(i for i,m in enumerate(frames.data.materials) if m.name.startswith('Acetato'))
bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.material_index != slot], context='FACES')
bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context='VERTS')
for face in bm.faces:
    face.material_index = 0
for vertex in bm.verts:
    vertex.co.y -= .011
acetate = frames.data.materials[slot]
bm.to_mesh(frames.data)
bm.free()
frames.data.materials.clear()
frames.data.materials.append(acetate)

material = head.data.materials[0]
material.name = 'Professor_Mint'
shader = next(n for n in material.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
base = shader.inputs['Base Color'].links[0].from_node.image
width, height = base.size
pixels = np.empty((height, width, 4), dtype=np.float32)
base.pixels.foreach_get(pixels.ravel())

def smooth(value, start, end):
    t = max(0., min(1., (value-start)/(end-start)))
    return t*t*(3-2*t)

matrix = head.matrix_world.copy()
hair_amount = np.zeros(len(head.data.vertices))
uvs = head.data.uv_layers.active.data
for loop in head.data.loops:
    u, v = uvs[loop.index].uv
    color = pixels[min(height-1,int(v*height)),min(width-1,int(u*width)),:3]
    hair_amount[loop.vertex_index] = max(hair_amount[loop.vertex_index],
        1-smooth(float(max(color)), .22, .46))

color = pixels[:,:,:3]
dark = np.clip((.40-color.max(axis=2))/.30,0,1)
dark = dark*dark*(3-2*dark)
color[:] = np.clip(color*(1+dark[:,:,None]*np.array([.26,.03,-.22]))
                   +dark[:,:,None]*np.array([.115,.062,.031]),0,1)
tinted = bpy.data.images.new('Professor_Mint_Base', width, height, alpha=False)
tinted.pixels.foreach_set(pixels.ravel())
tinted.filepath_raw = str(folder / 'Professor_Mint_Base.png')
tinted.file_format = 'PNG'
tinted.save()
tinted.pack()
shader.inputs['Base Color'].links[0].from_node.image = tinted
for socket in ('Normal', 'Roughness', 'Metallic'):
    for link in list(shader.inputs[socket].links):
        material.node_tree.links.remove(link)
shader.inputs['Roughness'].default_value = .78
shader.inputs['Metallic'].default_value = 0

head.parent = None
head.matrix_world.identity()
for vertex in head.data.vertices:
    x, y, z = matrix @ vertex.co
    # Lift the hanging beard into the jaw and reduce forward bulk. The
    # moustache, lips and tip of the nose are above the displacement.
    beard = smooth(-y,.02,.36)*(1-smooth(z,-.72,-.13))
    z += .23*beard
    y += .047*beard
    # Taper the beard into the jaw without pulling in the cheekbones or ears.
    jaw = smooth(abs(x),.22,.43)*(1-smooth(z,-.36,-.08))*smooth(-y,-.16,.09)
    x *= 1-.19*jaw
    y += .022*jaw
    # Uneven swept ridges on the crown, tapered away from skin and ears.
    scalp = smooth(z,.48,.78)*hair_amount[vertex.index]
    phase = 30*x + 13*y + 3.2*math.sin(5*y-2*x)
    tufts = max(0,math.sin(phase))**2.5
    lateral = math.sin(9*x+16*y)
    z += scalp*(.068*tufts*(.66+.34*lateral)-.018)
    x += scalp*.021*tufts*lateral
    y -= scalp*.040*tufts*smooth(-y,.02,.36)
    vertex.co = (.179*x, .192*y+.002, .209*z+1.587)
bpy.context.view_layer.objects.active = head
modifier = head.modifiers.new('Redução para VR', 'DECIMATE')
modifier.ratio = .30
bpy.ops.object.modifier_apply(modifier=modifier.name)

bm = bmesh.new()
bm.from_mesh(head.data)
bmesh.ops.bisect_plane(bm, geom=list(bm.verts)+list(bm.edges)+list(bm.faces),
                      dist=.00001, plane_co=(0,0,1.414), plane_no=(0,0,1),
                      clear_inner=True)
bm.to_mesh(head.data)
bm.free()
for poly in head.data.polygons:
    poly.use_smooth = False
head.parent = rig
head.vertex_groups.new(name='Cabeça').add(list(range(len(head.data.vertices))),1,'REPLACE')
modifier = head.modifiers.new('Esqueleto','ARMATURE')
modifier.object = rig
bpy.data.objects.remove(old_head, do_unlink=True)
bpy.ops.object.select_all(action='DESELECT')
head.select_set(True)
frames.select_set(True)
bpy.context.view_layer.objects.active = head
bpy.ops.object.join()
# Keep the prefab's renderer name and FBX mesh identifier stable.
head.name = 'Rosto e cabelo'
head.data.name = 'Cabeça'
head.data.calc_loop_triangles()
print('MINT_HEAD_TRIANGLES',len(head.data.loop_triangles))
bpy.context.preferences.filepaths.save_version=0
bpy.ops.wm.save_as_mainfile(filepath=str(folder/'Professor_Cabeca_Mint.blend'),compress=True)
camera=scene.camera
scene.cycles.samples=12
scene.render.resolution_x=640
scene.render.resolution_y=640
camera.data.ortho_scale=.41
for name,pos in [('Professor_Mint_Frente',(0,-2,1.622)),('Professor_Mint_3quartos',(1.2,-2,1.622))]:
    camera.location=pos
    camera.rotation_euler=(Vector((0,0,1.622))-camera.location).to_track_quat('-Z','Y').to_euler()
    scene.render.filepath=str(folder/(name+'.png'))
    bpy.ops.render.render(write_still=True)
