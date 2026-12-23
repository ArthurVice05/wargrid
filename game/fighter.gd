extends CharacterBody3D
const GUNS = [
	{"name":"TRGL-7","damage":24,"gap":3,"mag":30,"reload":48,"kick":0.013,"range":70,"spread":0.006},
	{"name":"VPR-9","damage":32,"gap":7,"mag":12,"reload":32,"kick":0.02,"range":50,"spread":0.004},
	{"name":"VLT-9","damage":16,"gap":2,"mag":36,"reload":54,"kick":0.009,"range":36,"spread":0.018}]
var hp:=100
var ammo:=[30,12,36]
var slot:=0
var cooldown:=0
var loading:=0
var kick:=0.0
var pitch:=0.0
var crouched:=false
var ads:=false
var shots:=0
var hits:=0
var rig:=Node3D.new()
var legs:=[Node3D.new(),Node3D.new()]
var col:=CollisionShape3D.new()
var gun:MeshInstance3D
var stride:=0.0
func setup(port, side:int):
	col.shape=CapsuleShape3D.new()
	col.shape.radius=0.38
	add_child(col)
	add_child(rig)
	var cloth:="626442" if side==0 else "a74134"
	for i in 2:
		var s:=i*2-1
		rig.add_child(legs[i])
		legs[i].position=Vector3(s*0.17,0.84,0)
		port.box(legs[i],Vector3(0,-0.36,0),Vector3(0.28,0.71,0.33),cloth)
		port.box(legs[i],Vector3(0,-0.73,-0.04),Vector3(0.29,0.2,0.45),"182028")
		port.box(rig,Vector3(s*0.365,1.31,-0.21),Vector3(0.2,0.24,0.66),cloth)
	port.box(rig,Vector3(0,1.15,0),Vector3(0.6,0.72,0.41),cloth)
	port.box(rig,Vector3(0,1.22,0.2),Vector3(0.52,0.56,0.24),"242932")
	port.box(rig,Vector3(0,1.32,0.33),Vector3(0.23,0.07,0.03),"ffac26")
	port.box(rig,Vector3(0,1.62,0),Vector3(0.39,0.38,0.37),"ab7255")
	port.box(rig,Vector3(0,1.78,0),Vector3(0.48,0.2,0.48),cloth)
	port.box(rig,Vector3(0,1.65,-0.18),Vector3(0.43,0.13,0.09),"15212b")
	gun=port.box(rig,Vector3(0.26,1.36,-0.59),Vector3(0.16,0.18,0.95),"141a20")
	stance(false)

func stance(low:bool):
	crouched=low
	var h:=1.23 if low else 1.9
	col.shape.height=h
	col.position.y=h/2
	rig.scale.y=h/1.9

func eye()->Vector3:
	return position+Vector3.UP*(1.06 if crouched else 1.58)

func ray(origin:Vector3,end:Vector3)->Dictionary:
	return get_world_3d().direct_space_state.intersect_ray(PhysicsRayQueryParameters3D.create(origin,end,1,[get_rid()]))

func simulate(c:Dictionary,dt:float):
	if hp<=0: return
	rotation.y=c.yaw
	pitch=c.pitch
	ads=c.ads
	stance(c.low)
	var v:Vector3=transform.basis*Vector3(c.move.x,0,c.move.y).limit_length()
	v*=2.5 if crouched or ads else (7.0 if c.run else 4.6)
	velocity.x=v.x
	velocity.z=v.z
	velocity.y=6.3 if c.jump and is_on_floor() and not crouched else velocity.y-18*dt
	move_and_slide()
	stride+=v.length()*dt*2.4
	legs[0].rotation.x=sin(stride)*minf(0.55,v.length()*0.1)
	legs[1].rotation.x=-legs[0].rotation.x
	cooldown=maxi(0,cooldown-1)
	kick=move_toward(kick,0,dt*0.095)
	if c.swap and loading==0: slot=(slot+1)%3
	gun.scale.z=[1.0,0.45,0.72][slot]
	var w:Dictionary=GUNS[slot]
	if loading>0:
		loading-=1
		if loading==0: ammo[slot]=w.mag
		return
	if (c.reload or ammo[slot]==0) and ammo[slot]<w.mag:
		loading=w.reload
		return
	if not c.fire or cooldown>0: return
	ammo[slot]-=1
	cooldown=w.gap
	shots+=1
	var spread:float=w.spread*(0.35 if ads else 1.0)
	var dir:=Basis.from_euler(Vector3(pitch+kick+sin(shots*17.0)*spread,rotation.y+cos(shots*13.0)*spread,0))*Vector3.FORWARD
	kick=minf(0.12,kick+w.kick)
	var hit:=ray(eye(),eye()+dir*w.range)
	if hit and hit.collider.has_method("simulate") and hit.collider.hp>0:
		var head:bool=hit.position.y-hit.collider.position.y>hit.collider.col.shape.height*0.8
		hit.collider.hp=maxi(0,hit.collider.hp-int(w.damage*(1.5 if head else 1.0)))
		hits+=1