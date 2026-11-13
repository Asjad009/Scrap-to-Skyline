"""Controlled derivative of the existing low-poly Quaternius worker. No source FBX changes."""
import bpy, json, math
from mathutils import Matrix,Vector
from pathlib import Path

ROOT=Path(__file__).resolve().parents[2]
PROJECT=ROOT
EV=Path(__file__).resolve().parent
ART=PROJECT/'Assets/Games/ScrapToSkyline/Content/Art/Worker'
SOURCE=Path(__file__).resolve().parent
SOURCE.mkdir(parents=True,exist_ok=True)
data=json.loads((EV/'worker-baseline.json').read_text())
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
scene=bpy.context.scene;scene.unit_settings.system='METRIC';scene.unit_settings.scale_length=1

# The existing mesh is in source Z-up coordinates. Inverse Unity bindposes reproduce
# its exact rest skeleton; Unity's prefab/Avatar hierarchy remains the runtime authority.
arm_data=bpy.data.armatures.new('Worker_OriginalRestRig')
rig=bpy.data.objects.new('WorkerRig',arm_data);scene.collection.objects.link(rig)
bpy.context.view_layer.objects.active=rig;rig.select_set(True)
bpy.ops.object.mode_set(mode='EDIT')
for i,b in enumerate(data['bones']):
 m=Matrix([[b['bindpose'][f'e{r}{c}'] for c in range(4)] for r in range(4)]).inverted()
 bone=arm_data.edit_bones.new(b['name']);bone.head=m.translation
 children=[j for j,c in enumerate(data['bones']) if c['parent']==i]
 length=0.04
 if children:
  cb=data['bones'][children[0]]['bindpose'];cm=Matrix([[cb[f'e{r}{c}'] for c in range(4)] for r in range(4)]).inverted()
  length=max(0.015,(cm.translation-m.translation).length)
 bone.tail=m@Vector((0,length,0));bone.matrix=m
 if b['parent']>=0:bone.parent=arm_data.edit_bones[data['bones'][b['parent']]['name']]
bpy.ops.object.mode_set(mode='OBJECT');rig.show_in_front=True

verts=[tuple(v[k] for k in 'xyz') for v in data['vertices']]
faces=[data['triangles'][i:i+3] for i in range(0,len(data['triangles']),3)]
mesh=bpy.data.meshes.new('Worker_Workwear_Mesh');mesh.from_pydata(verts,[],faces);mesh.update()
worker=bpy.data.objects.new('Worker_Workwear',mesh);scene.collection.objects.link(worker)
worker.parent=rig;modifier=worker.modifiers.new('Original two-influence skin','ARMATURE');modifier.object=rig
for b in data['bones']:worker.vertex_groups.new(name=b['name'])
for i,w in enumerate(data['weights']):
 for index,weight in [(w['a'],w['wa']),(w['b'],w['wb'])]:
  if weight>0:worker.vertex_groups[index].add([i],weight,'REPLACE')

# Preserve an editable, hidden comparison mesh in the .blend only.
baseline=worker.copy();baseline.data=mesh.copy();baseline.name='Baseline_REFERENCE_only';scene.collection.objects.link(baseline)
baseline.hide_render=True;baseline.hide_set(True)
uv=mesh.uv_layers.new(name='WorkwearAtlas')
def dominant(index):
 w=data['weights'][index];return data['bones'][w['a'] if w['wa']>=w['wb'] else w['b']]['name']

changed=[]
for i,vertex in enumerate(mesh.vertices):
 original=vertex.co.copy();bone=dominant(i);x,y,z=vertex.co
 # A modest cloth volume replaces the pinched superhero waist; joints and head stay fixed.
 if bone.startswith('spine') or bone=='pelvis':
  cloth=max(0,1-abs(z-1.15)/0.32)
  vertex.co.x*=1+0.075*cloth;vertex.co.y*=1+0.10*cloth
 if bone.startswith('upperarm'):
  # Expand the sleeve cross-section around the existing shoulder/elbow line, not bone length.
  vertex.co.y*=1.075
 if bone.startswith(('foot','ball')) or (bone.startswith('calf') and z<0.23):
  center=0.1143 if x>0 else -0.1143
  vertex.co.x=center+(x-center)*1.12
  vertex.co.y*=1.06
 if (vertex.co-original).length>1e-7:changed.append((vertex.co-original).length)

original_image=bpy.data.images.load(str(ART/'Materials/T_Worker_BaseColor.png'))
original_pixels=list(original_image.pixels[:]);ow,oh=original_image.size
size=512;pixels=[0.0]*(size*size*4)
palette={'teal':(0.102,0.482,0.522,1),'darkteal':(0.065,0.30,0.34,1),'pants':(0.149,0.275,0.325,1),
 'boots':(0.12,0.125,0.14,1),'gloves':(0.78,0.55,0.30,1),'skin':(0.922,0.725,0.588,1),
 'orange':(0.96,0.51,0.125,1),'silver':(0.83,0.85,0.86,1)}
for y in range(size):
 height=(y+0.5)/size*1.9
 for x in range(size):
  if x<256:
   ox=min(ow-1,int(x/256*ow));oy=min(oh-1,int(y/size*oh));color=original_pixels[(oy*ow+ox)*4:(oy*ow+ox)*4+4]
  elif x<384:
   color=palette['teal']
   if 1.265<height<1.325:color=palette['orange']
   elif 1.250<height<1.265 or 1.325<height<1.340:color=palette['silver']
   elif 0.960<height<1.0:color=palette['darkteal']
  elif x<416:color=palette['pants']
  elif x<448:color=palette['boots']
  elif x<480:color=palette['gloves']
  else:color=palette['skin']
  pixels[(y*size+x)*4:(y*size+x)*4+4]=color
atlas=bpy.data.images.new('Worker Workwear Atlas',width=size,height=size,alpha=True)
atlas.pixels[:]=pixels;atlas.filepath_raw=str(ART/'Materials/T_Worker_Workwear.png');atlas.file_format='PNG';atlas.save();atlas.pack()
for face in mesh.polygons:
 names=[dominant(i) for i in face.vertices];cx=sum(verts[i][0] for i in face.vertices)/3;cz=sum(verts[i][2] for i in face.vertices)/3
 is_head=cz>1.54 and abs(cx)<0.18
 if is_head:kind='head'
 elif any(n.startswith(('hand','index','middle','pinky','ring','thumb')) for n in names):kind='gloves'
 elif any(n.startswith(('foot','ball')) for n in names) or (cz<0.23):kind='boots'
 elif any(n.startswith(('thigh','calf')) for n in names) or cz<0.96:kind='pants'
 elif any(n.startswith('neck') for n in names) and abs(cx)<0.13 and cz>1.47:kind='skin'
 else:kind='teal'
 for loop in face.loop_indices:
  idx=mesh.loops[loop].vertex_index;v=mesh.vertices[idx].co
  if kind=='head':coord=(data['uv'][idx]['x']*0.5,data['uv'][idx]['y'])
  else:coord=({'teal':0.625,'pants':0.78125,'boots':0.84375,'gloves':0.90625,'skin':0.96875}[kind],max(0.01,min(0.99,v.z/1.9)))
  uv.data[loop].uv=coord
 face.use_smooth=True
mesh.update()
mat=bpy.data.materials.new('MAT_Worker_Workwear');mat.use_nodes=True
nodes=mat.node_tree.nodes;bsdf=nodes.get('Principled BSDF');bsdf.inputs['Roughness'].default_value=0.83
tex=nodes.new('ShaderNodeTexImage');tex.image=atlas;mat.node_tree.links.new(tex.outputs['Color'],bsdf.inputs['Base Color']);mesh.materials.append(mat)
worker['Change log']='Cloth volume at waist/torso; thicker sleeves; broader boots; clean teal mapped workwear with orange/silver band; smooth normals. Original rest rig and normalized two-weight skin retained.'
worker['Original triangle count']=len(faces);worker['Changed original vertices']=len(changed)
worker['Runtime scale']=1.4/1.81007
rig['Provenance']='Quaternius CC0 original bones reconstructed from current Worker prefab bindposes. Original source FBXs preserved.'

# Export per-corner UVs and normals with only seam duplication. Bindposes/bone order stay exact.
out={k:v for k,v in data.items() if k not in ('vertices','normals','uv','triangles','weights')}
for key in ('vertices','normals','uv','triangles','weights'):out[key]=[]
lookup={}
for face in mesh.polygons:
 for loop in face.loop_indices:
  index=mesh.loops[loop].vertex_index;coord=uv.data[loop].uv;normal=mesh.corner_normals[loop].vector
  key=(index,round(coord.x,6),round(coord.y,6))
  if key not in lookup:
   lookup[key]=len(out['vertices']);v=mesh.vertices[index].co
   out['vertices'].append(dict(zip('xyz',v)));out['normals'].append(dict(zip('xyz',normal)));out['uv'].append(dict(zip('xy',coord)));out['weights'].append(data['weights'][index])
  out['triangles'].append(lookup[key])
(SOURCE/'WorkerPolished.mesh.json').write_text(json.dumps(out,separators=(',',':')))
(ART/'Source/WorkerPolished.mesh.json').write_text(json.dumps(out,separators=(',',':')))

# FBX is a self-contained compatible exchange export; Unity runtime keeps its existing Avatar.
bpy.ops.object.select_all(action='DESELECT');worker.select_set(True);rig.select_set(True);bpy.context.view_layer.objects.active=worker
bpy.ops.export_scene.fbx(filepath=str(ART/'Source/WorkerPolished.fbx'),use_selection=True,object_types={'ARMATURE','MESH'},add_leaf_bones=False,bake_anim=False,axis_forward='-Z',axis_up='Y',use_mesh_modifiers=False)
scene.world.color=(0.25,0.25,0.25)
for area in bpy.context.screen.areas:
 if area.type=='VIEW_3D':area.spaces.active.shading.type='MATERIAL'
bpy.ops.wm.save_as_mainfile(filepath=str(SOURCE/'WorkerPolished.blend'))
receipt={'blender':bpy.app.version_string,'triangles':len(faces),'originalVertices':len(verts),'runtimeVertices':len(out['vertices']),
 'changedOriginalVertices':len(changed),'maxVertexDisplacement':max(changed),'bones':len(data['bones']),'materialSlots':len(mesh.materials),'maxInfluences':2,
 'meshBoundsZ':[min(v.co.z for v in mesh.vertices),max(v.co.z for v in mesh.vertices)],'edits':worker['Change log'],
 'blend':str(SOURCE/'WorkerPolished.blend'),'fbx':str(ART/'Source/WorkerPolished.fbx')}
(EV/'blender-production.json').write_text(json.dumps(receipt,indent=2));print(json.dumps(receipt))
