extends Node3D
var mats := {}
func box(parent:Node3D, p:Vector3, size:Vector3, tint:String, solid:=false) -> MeshInstance3D:
	var m := MeshInstance3D.new()
	var mesh := BoxMesh.new()
	mesh.size=size
	m.mesh=mesh
	if not mats.has(tint):
		var mat := StandardMaterial3D.new()
		mat.albedo_color=Color(tint)
		mat.roughness=0.85
		mats[tint]=mat
	m.material_override=mats[tint]
	parent.add_child(m)
	m.position=p
	if solid:
		var body:=StaticBody3D.new()
		m.add_child(body)
		var col:=CollisionShape3D.new()
		var shape:=BoxShape3D.new()
		shape.size=size
		col.shape=shape
		body.add_child(col)
	return m

func _ready():
	var sun:=DirectionalLight3D.new()
	sun.rotation_degrees=Vector3(-42,-35,0)
	sun.light_color=Color("ffe2b5")
	sun.light_energy=1.25
	sun.shadow_enabled=not OS.has_feature("mobile")
	sun.directional_shadow_max_distance=52.0
	add_child(sun)
	var world:=WorldEnvironment.new()
	var env:=Environment.new()
	env.background_mode=Environment.BG_SKY
	env.sky=Sky.new()
	var sky:=ProceduralSkyMaterial.new()
	sky.sky_top_color=Color("426487")
	sky.sky_horizon_color=Color("ffc190")
	env.sky.sky_material=sky
	env.ambient_light_source=Environment.AMBIENT_SOURCE_COLOR
	env.ambient_light_color=Color("cedfff")
	env.ambient_light_energy=0.65
	world.environment=env
	add_child(world)
	box(self,Vector3(0,-0.2,0),Vector3(32,0.4,44),"495460",true)
	for s in [-1,1]:
		box(self,Vector3(0,2,22*s),Vector3(33,4,1),"343e4c",true)
		box(self,Vector3(16*s,2,0),Vector3(1,4,44),"344456",true)
		box(self,Vector3(15.4*s,3.5,0),Vector3(0.2,0.16,44),"ffac26")
		box(self,Vector3(0,3.5,21.4*s),Vector3(32,0.16,0.2),"ffac26")
		for z in range(-19,21,4):
			box(self,Vector3(2*s,0.01,z),Vector3(0.12,0.02,2),"fabc48")
			box(self,Vector3(15.4*s,2,z),Vector3(0.25,4,0.4),"212c38")
		for j in range(-4,5):
			box(self,Vector3(8*s,0.004,j*5),Vector3(15.7,0.008,0.033),"303b46")
		for z in [-12,0,12]:
			var p:=Vector3(9*s,1.5,z)
			box(self,p,Vector3(4,3,6),"a94b32" if z else "235573",true)
			for i in range(-5,6):
				box(self,p+Vector3(-2*s,0,i*0.5),Vector3(0.12,2.8,0.09),"253644")
			box(self,p+Vector3(0,1.5,0),Vector3(4.1,0.1,6.1),"26323a")
		for z in [-6,6]:
			box(self,Vector3(4*s,0.65,z),Vector3(3,1.3,1.5),"78818a",true)
			box(self,Vector3(4*s,1.24,z),Vector3(3.04,0.15,1.54),"ffac26")
		var tower:=Vector3(19*s,0,-24*s)
		for x in [-2,2]:
			box(self,tower+Vector3(x,7,0),Vector3(0.7,14,1),"cd6828")
		box(self,tower+Vector3(-5*s,14,0),Vector3(19,1,1.5),"ee8b28")
		box(self,tower+Vector3(-11*s,11,0),Vector3(0.1,6,0.1),"242c39")
		box(self,tower+Vector3(-11*s,8,0),Vector3(4,2,2),"39495b")
		var sign:=Label3D.new()
		sign.text="D – 03    ///    DISTRITO ZERO"
		sign.font_size=96
		sign.pixel_size=0.009
		sign.position=Vector3(0,2.65,21.42*s)
		sign.rotation.y=PI if s>0 else 0
		add_child(sign)