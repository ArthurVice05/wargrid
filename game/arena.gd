extends Node3D
const Fighter=preload("res://fighter.gd")
var port:=preload("res://port.gd").new()
var pad:=preload("res://pad.gd").new()
var camera:=Camera3D.new()
var players:Array[Fighter]=[]
var score:=[0,0]
var round_no:=0
var ticks:=0
var wait:=0
var active:=false
var me:=0
var net:=preload("res://duel_net.gd").new()
var server:=false
var client:=false
var audio:=AudioStreamPlayer3D.new()
func _ready():
	Engine.max_fps=30 if OS.has_feature("mobile") else 60
	add_child(port)
	for i in 2:
		var p:=Fighter.new()
		add_child(p)
		p.setup(port,i)
		players.append(p)
	add_child(camera)
	var layer:=CanvasLayer.new()
	add_child(layer)
	layer.add_child(pad)
	var args:=OS.get_cmdline_user_args()
	server="--server" in args
	client="--client" in args
	if not client and not server: pad.start.connect(begin)
	pad.status="TREINO OFFLINE    /    ADVERSÁRIO BOT"
	reset_round()
	camera.position=Vector3(10,6,18)
	camera.look_at(Vector3(0,1,0))
	add_child(audio)
	var wav:=AudioStreamWAV.new()
	wav.format=AudioStreamWAV.FORMAT_8_BITS
	wav.mix_rate=22050
	var bytes:=PackedByteArray()
	for i in 3500: bytes.append(int(110*sin(i*i*0.37)*exp(-i/600.0)) & 255)
	wav.data=bytes
	audio.stream=wav
	if server or client:
		add_child(net)
		net.configure(self,args)
	if "--preview" in OS.get_cmdline_user_args():
		begin()
		for i in 12: await RenderingServer.frame_post_draw
		get_viewport().get_texture().get_image().save_png(ProjectSettings.globalize_path("res://../preview.png"))
		get_tree().quit()
	if "--test" in OS.get_cmdline_user_args(): smoke()

func begin():
	score=[0,0]
	round_no=1
	active=true
	pad.playing=true
	if not pad.mobile and not server: Input.mouse_mode=Input.MOUSE_MODE_CAPTURED
	reset_round()

func reset_round():
	ticks=1350
	wait=0
	for i in 2:
		var p:=players[i]
		p.position=Vector3(0,0.02,16 if i==0 else -16)
		p.rotation.y=0 if i==0 else PI
		p.velocity=Vector3.ZERO
		p.hp=100
		p.ammo=[30,12,36]
		p.loading=0
		p.cooldown=0
		p.kick=0
		p.slot=0
		p.shots=0
		p.pitch=0
		p.stance(false)
		p.reset_physics_interpolation()
	pad.yaw=0 if me==0 else PI
	pad.pitch=0

func bot()->Dictionary:
	var b:=players[1]
	var diff:=players[0].eye()-b.eye()
	var d:=diff.length()
	var visible:bool=b.ray(b.eye(),players[0].eye()).get("collider")==players[0]
	var t:=1350-ticks
	return {"yaw":atan2(-diff.x,-diff.z)+0.034*sin(t*0.136),"pitch":atan2(diff.y,Vector2(diff.x,diff.z).length()),"move":Vector2(0.48*sin(t*0.09) if visible else 0.9,-0.65 if d>14 or not visible else 0.0),"fire":visible and t>80 and t%14==0,"swap":false,"low":false,"jump":not visible and t%45==0,"run":false,"ads":false,"reload":false}

func _physics_process(dt):
	if not active: return
	if client:
		net.send_input()
		return
	if server: net.broadcast()
	if wait>0:
		wait-=1
		if wait==0:
			if score.max()>=3 or round_no>=5:
				active=false
				if server: net.finish()
				pad.playing=false
				Input.mouse_mode=Input.MOUSE_MODE_VISIBLE
				pad.status=outcome()+"   •   %d × %d"%[score[me],score[1-me]]
				pad.queue_redraw()
			else:
				round_no+=1
				reset_round()
		return
	var commands:=[net.consume(0),net.consume(1)] if server else [pad.sample(),bot()]
	for index in 2:
		var i:int=(index+round_no)%2
		var p:=players[i]
		var before:=p.shots
		var hits:=p.hits
		p.simulate(commands[i],dt)
		if before!=p.shots:
			audio.position=p.eye()
			audio.play()
		if i==me and hits!=p.hits: pad.confirmed=0.16
	ticks-=1
	if players[0].hp<=0 or players[1].hp<=0 or ticks<=0:
		if players[0].hp<=0: score[1]+=1
		elif players[1].hp<=0: score[0]+=1
		wait=45

func outcome()->String:
	if score[0]==score[1]: return "EMPATE"
	return "VITÓRIA" if score[me]>score[1-me] else "DERROTA"

func _process(dt):
	if not active or server: return
	var p:=players[me]
	camera.rotation=Vector3(p.pitch+p.kick,p.rotation.y,0)
	var eye:=p.eye()
	var goal:=eye+camera.basis*Vector3(0.65*pad.shoulder,0.31,1.45 if p.ads else 3.15)
	var wall:=p.ray(eye,goal)
	camera.position=eye.lerp(wall.position,0.88) if wall else goal
	camera.fov=lerpf(camera.fov,46 if p.ads else 68,minf(dt*14,1))
	var far:=eye-camera.basis.z*65
	pad.reticle=camera.unproject_position(p.ray(eye,far).get("position",far))
	pad.confirmed-=dt
	pad.info="HP %03d    /    %s    •    %s"%[p.hp,p.GUNS[p.slot].name,"RECARGA" if p.loading else str(p.ammo[p.slot])+" / "+str(p.GUNS[p.slot].mag)]
	pad.status="VOCÊ  %d     •     %02d s     •     %d  BOT"%[score[me],ceili(ticks/30.0),score[1-me]]
	if client: pad.status=pad.status.replace("BOT","RIVAL")
	if wait: pad.status="FIM DO ROUND    /    %d × %d"%[score[me],score[1-me]]
	pad.queue_redraw()

func smoke():
	await get_tree().physics_frame
	await get_tree().physics_frame
	begin()
	var p:=players[0]
	var c:=pad.sample()
	c.fire=true
	p.simulate(c,1.0/30)
	assert(players[1].hp<100 and p.ammo[0]==29)
	p.simulate(c,1.0/30)
	assert(p.ammo[0]==29)
	c.fire=false
	c.reload=true
	p.simulate(c,1.0/30)
	c.reload=false
	for i in 48: p.simulate(c,1.0/30)
	assert(p.ammo[0]==30)
	c.move=Vector2(10,0)
	for i in 150: p.simulate(c,1.0/30)
	assert(p.position.x<16 and p.position.x>5)
	p.position=Vector3(9,0,17)
	players[1].position=Vector3(9,0,6)
	assert(p.ray(p.eye(),players[1].eye()).get("collider") is StaticBody3D)
	assert(p.ammo[0]==30)
	for i in 2:
		c.swap=true
		p.simulate(c,1.0/30)
		c.swap=false
		c.fire=true
		p.simulate(c,1.0/30)
		assert(p.ammo[p.slot]==p.GUNS[p.slot].mag-1)
		c.fire=false
		for j in 8: p.simulate(c,1.0/30)
	print("PASS DUEL")
	get_tree().quit()