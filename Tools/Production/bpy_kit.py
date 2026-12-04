"""Local, original metric mesh helpers. Unity coordinates: x, up, forward.

The Unity/FBX basis used here was measured with the asymmetric stage-05 asset.
No network, external assets or private references are loaded by this module.
"""
import bpy
import bmesh
import json
import math
from pathlib import Path
from mathutils import Vector


class KitBuilder:
    def __init__(self, root, name, colors):
        bpy.ops.wm.read_factory_settings(use_empty=True)
        bpy.context.preferences.filepaths.save_version = 0
        bpy.context.scene.unit_settings.system = 'METRIC'
        self.root = Path(root)
        self.name = name
        self.art = self.root / f'EscapeFaculdadeVR/Assets/_EscapeFaculdade/Art/Environment/{name}'
        self.evidence = self.root / 'EscapeFaculdadeVR/Docs/Production/Evidence'
        self.source = self.root / 'SourceArt/Environment'
        for path in (self.art, self.evidence, self.source): path.mkdir(parents=True, exist_ok=True)
        self.materials, self.modules = {}, []
        for name, (color, metallic, roughness) in colors.items():
            material = bpy.data.materials.new(name)
            material.diffuse_color = color
            material.use_nodes = True
            node = material.node_tree.nodes.get('Principled BSDF')
            node.inputs['Base Color'].default_value = color
            node.inputs['Metallic'].default_value = metallic
            node.inputs['Roughness'].default_value = roughness
            self.materials[name] = material

    @staticmethod
    def collision(center, size):
        return {'center': list(center), 'size': list(size)}

    def begin(self, name, colliders=()):
        self.parent = bpy.data.objects.new(name, None)
        bpy.context.scene.collection.objects.link(self.parent)
        self.parts = []
        self.modules.append({'name':name,'root':self.parent,'parts':self.parts,'colliders':list(colliders)})

    def finish(self, obj, name, material, bevel=0):
        obj.name = name
        obj.parent = self.parent
        bpy.context.view_layer.objects.active = obj
        bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
        if bevel:
            modifier = obj.modifiers.new('Physical edge bevel', 'BEVEL')
            modifier.width, modifier.segments = bevel, 2
            bpy.ops.object.modifier_apply(modifier=modifier.name)
        bm = bmesh.new()
        bm.from_mesh(obj.data)
        bmesh.ops.recalc_face_normals(bm,faces=bm.faces)
        bm.to_mesh(obj.data)
        bm.free()
        obj.data.materials.clear()
        obj.data.materials.append(self.materials[material])
        uv = obj.data.uv_layers.active or obj.data.uv_layers.new(name='UVMap')
        for face in obj.data.polygons:
            axes = [a for a in range(3) if a != max(range(3),key=lambda i:abs(face.normal[i]))]
            for index in face.loop_indices:
                pos = obj.data.vertices[obj.data.loops[index].vertex_index].co
                uv.data[index].uv = (pos[axes[0]],pos[axes[1]])
        self.parts.append(obj)
        return obj

    def box(self, name, p, size, material, bevel=.004):
        bpy.ops.mesh.primitive_cube_add(size=1,location=(p[0],p[2],p[1]))
        obj=bpy.context.object
        obj.dimensions=(size[0],size[2],size[1])
        return self.finish(obj,name,material,min(bevel,min(size)*.22))

    def rod(self, name, a, b, radius, material, sides=8):
        start, end=Vector((a[0],a[2],a[1])),Vector((b[0],b[2],b[1]))
        bpy.ops.mesh.primitive_cylinder_add(vertices=sides,radius=radius,depth=(end-start).length,location=(start+end)*.5)
        obj=bpy.context.object
        obj.rotation_euler=(end-start).to_track_quat('Z','Y').to_euler()
        return self.finish(obj,name,material)

    def mesh(self, name, vertices, faces, material):
        mesh=bpy.data.meshes.new(name)
        mesh.from_pydata([(x,z,y) for x,y,z in vertices],[],faces)
        mesh.update()
        obj=bpy.data.objects.new(name,mesh)
        bpy.context.scene.collection.objects.link(obj)
        return self.finish(obj,name,material)

    def rounded_panel(self, name, p, width, height, depth, material, radius=.05, horizontal=False):
        outline=[]
        for cx,cy,start in [(width/2-radius,height/2-radius,0),(-width/2+radius,height/2-radius,90),(-width/2+radius,-height/2+radius,180),(width/2-radius,-height/2+radius,270)]:
            for i in range(5):
                angle=math.radians(start+i*22.5)
                outline.append((cx+radius*math.cos(angle),cy+radius*math.sin(angle)))
        vertices=[]
        for side in (-1,1):
            for x,y in outline:
                q=(p[0]+x,p[1]+(side*depth/2 if horizontal else y),p[2]+(y if horizontal else side*depth/2))
                vertices.append(q)
        n=len(outline)
        faces=[tuple(reversed(range(n))),tuple(range(n,n*2))]
        faces.extend((i,(i+1)%n,(i+1)%n+n,i+n) for i in range(n))
        return self.mesh(name,vertices,faces,material)

    def export(self, prefix):
        report={'blender':bpy.app.version_string,'author':'Original project geometry, generated locally', 'units':'metres, Unity Y up', 'modules':[]}
        for index,module in enumerate(self.modules):
            groups={name:[obj for obj in module['parts'] if obj.data.materials[0] == mat] for name,mat in self.materials.items()}
            merged=[]
            for name,objects in groups.items():
                if not objects: continue
                bpy.ops.object.select_all(action='DESELECT')
                for obj in objects: obj.select_set(True)
                bpy.context.view_layer.objects.active=objects[0]
                if len(objects)>1: bpy.ops.object.join()
                obj=bpy.context.object
                obj.name=module['name']+'_'+name
                bpy.context.scene.cursor.location=(0,0,0)
                bpy.ops.object.origin_set(type='ORIGIN_CURSOR')
                merged.append(obj)
            bpy.ops.object.select_all(action='DESELECT')
            module['root'].select_set(True)
            for obj in merged: obj.select_set(True)
            bpy.context.view_layer.objects.active=module['root']
            bpy.ops.export_scene.fbx(filepath=str(self.art/(module['name']+'.fbx')),use_selection=True,
                object_types={'EMPTY','MESH'},apply_unit_scale=True,apply_scale_options='FBX_SCALE_UNITS',
                axis_forward='-Z',axis_up='Y',bake_space_transform=True,mesh_smooth_type='FACE',use_triangles=True,bake_anim=False)
            triangles=sum(sum(len(p.vertices)-2 for p in obj.data.polygons) for obj in merged)
            report['modules'].append({'name':module['name'],'triangles':triangles,'meshCount':len(merged),'colliders':module['colliders']})
            module['root'].location=(index%5*2.8,index//5*2.8,0)
        report['totalTriangles']=sum(m['triangles'] for m in report['modules'])
        (self.art/'inventory.json').write_text(json.dumps(report,indent=2),encoding='utf-8')
        (self.evidence/(prefix+'_blender_inventory.json')).write_text(json.dumps(report,indent=2),encoding='utf-8')
        scene=bpy.context.scene
        bpy.ops.object.camera_add(location=(18,-15,16))
        scene.camera=bpy.context.object
        scene.camera.rotation_euler=(Vector((5.6,5.6,.7))-scene.camera.location).to_track_quat('-Z','Y').to_euler()
        scene.camera.data.type='ORTHO'
        scene.camera.data.ortho_scale=21
        scene.world=bpy.data.worlds.new('Neutral world')
        scene.world.use_nodes=True
        scene.world.node_tree.nodes['Background'].inputs[1].default_value=.8
        for position,energy in [((0,-2,10),1400),((10,7,9),1200)]:
            bpy.ops.object.light_add(type='AREA',location=position)
            light=bpy.context.object
            light.data.energy,light.data.size=energy,10
            light.rotation_euler=(Vector((5,5,0))-light.location).to_track_quat('-Z','Y').to_euler()
        scene.render.engine='CYCLES'
        scene.cycles.samples=24
        scene.cycles.use_denoising=True
        scene.render.resolution_x,scene.render.resolution_y,scene.render.resolution_percentage=1600,1200,100
        scene.render.filepath=str(self.evidence/(prefix+'_blender_kit.png'))
        bpy.ops.wm.save_as_mainfile(filepath=str(self.source/(self.name+'Kit.blend')))
        bpy.ops.render.render(write_still=True)
        print(self.name.upper()+'_EXPORTED',len(self.modules),report['totalTriangles'])
