import bpy, json, math
from pathlib import Path
from mathutils import Vector
D = Path(__file__).resolve().parent
src=bpy.context.scene
assert src.name.startswith('Professor | modelagem')
mint = Path(bpy.data.filepath).stem == 'Professor_Cabeca_Mint'
asset_name = 'Professor_Cabeca_Mint' if mint else 'Professor_Referencia'
original_rig=next(o for o in src.objects if o.type=='ARMATURE')
visuals=[o for o in src.objects if o.type=='MESH']
bpy.ops.object.select_all(action='DESELECT')
for o in [original_rig,*visuals]:o.select_set(True)
bpy.ops.export_scene.gltf(filepath=str(D/(asset_name+'.glb')),use_active_scene=True,use_selection=True,export_animations=False)
game=bpy.data.scenes.new('Professor | pose de jogo')
game.world=src.world
bpy.context.window.scene=game
rig=original_rig.copy();rig.data=original_rig.data.copy();game.collection.objects.link(rig)
copies=[]
for orig in visuals:
    o=orig.copy();o.data=orig.data.copy();game.collection.objects.link(o);o.parent=rig
    next(m for m in o.modifiers if m.type=='ARMATURE').object=rig
    copies.append(o)
def aim_bone(n,heading):
    bpy.context.view_layer.update()
    b=rig.pose.bones[n]
    matrix=b.matrix.copy()
    axis=matrix.to_3x3()@Vector((0,1,0))
    q=axis.rotation_difference(Vector(heading).normalized())
    matrix=q.to_matrix().to_4x4()@matrix
    matrix.translation=b.head
    b.matrix=matrix
for suffix,side in [('l',1),('r',-1)]:
    aim_bone('Braco'+suffix,(side*.22,.045,-1))
    aim_bone('Antebraco'+suffix,(-side*.055,-.075,-1))
    aim_bone('Mao'+suffix,(-side*.135,-.086,-1))
bpy.context.view_layer.update()
bpy.ops.object.select_all(action='DESELECT')
for o in copies:
    o.select_set(True)
    bpy.context.view_layer.objects.active=o
    bpy.ops.object.modifier_apply(modifier=next(m for m in o.modifiers if m.type=='ARMATURE').name)
    o.select_set(False)
bpy.context.view_layer.objects.active=rig;rig.select_set(True)
bpy.ops.object.mode_set(mode='POSE');bpy.ops.pose.armature_apply(selected=False);bpy.ops.object.mode_set(mode='OBJECT')
for o in copies:
    m=o.modifiers.new('Esqueleto','ARMATURE');m.object=rig;o.select_set(True)
bpy.ops.export_scene.fbx(filepath=str(D/(asset_name+'.fbx')),use_selection=True,path_mode='COPY',
    embed_textures=True,add_leaf_bones=False,bake_anim=False)
for o in src.objects:
    if o.type in ('LIGHT','CAMERA'):
        dup=o.copy();dup.data=o.data.copy();game.collection.objects.link(dup)
        if o.type=='CAMERA':game.camera=dup
game.render.engine='CYCLES'; game.cycles.samples=12;game.cycles.use_denoising=True
game.view_settings.view_transform='Standard'
camera=game.camera;camera.location=(.45,-4,1.28);camera.rotation_euler=(Vector((0,0,.90))-camera.location).to_track_quat('-Z','Y').to_euler()
camera.data.ortho_scale=1.96;game.render.resolution_x=630;game.render.resolution_y=950;game.render.resolution_percentage=100
game.render.filepath=str(D/('Professor_Mint_Pose_Jogo.png' if mint else 'Pose_Jogo.png'));bpy.ops.render.render(write_still=True)
print('ASSET',len(copies),len(rig.data.bones),sum(len(o.data.loop_triangles) for o in copies),sum(not v.groups for o in copies for v in o.data.vertices))
bpy.context.window.scene=src

