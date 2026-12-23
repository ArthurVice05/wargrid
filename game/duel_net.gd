extends Node
const BUILD="duel-1"
const FLAGS=["fire","ads","jump","run","low","reload","swap"]
var host
var peers:=[0,0]
var last:=[-1,-1]
var pending:=[{},{}]
var seq:=0
var clock:=0
var ready_to_play:=false
var harness:=false
var port:=27831
var socket:=ENetMultiplayerPeer.new()

func configure(arena,args:PackedStringArray):
	host=arena
	harness="--harness" in args
	var ip:="127.0.0.1"
	for a in args:
		if a.begins_with("--ip="): ip=a.trim_prefix("--ip=")
		if a.begins_with("--port="): port=int(a.trim_prefix("--port="))
	if host.server:
		socket.set_bind_ip(ip)
		if socket.create_server(port,2)!=OK:
			get_tree().quit(2)
			return
		multiplayer.peer_disconnected.connect(lost)
		print("READY server ",ip," ",port)
	else:
		multiplayer.connected_to_server.connect(func(): join.rpc_id(1,BUILD))
		multiplayer.server_disconnected.connect(func(): host.pad.status="SERVIDOR DESCONECTADO"; host.active=false; host.pad.playing=false; host.pad.queue_redraw())
		if socket.create_client(ip,port)!=OK: get_tree().quit(2)
		host.pad.status="AGUARDANDO ADVERSÁRIO"
	multiplayer.multiplayer_peer=socket

func lost(id:int):
	var i:=peers.find(id)
	if i<0: return
	peers[i]=0
	last[i]=-1
	pending[i]={}
	if not ready_to_play: return
	ready_to_play=false
	host.active=false
	for peer in peers:
		if peer: pause_game.rpc_id(peer)

@rpc("authority","call_remote","reliable",1)
func pause_game():
	host.active=false
	host.pad.playing=false
	host.pad.status="RIVAL DESCONECTADO"
	host.pad.queue_redraw()
	ready_to_play=false

@rpc("any_peer","call_remote","reliable",1)
func join(build:String):
	if not host.server: return
	var id:=multiplayer.get_remote_sender_id()
	if build!=BUILD or peers.has(id) or not peers.has(0):
		socket.disconnect_peer(id)
		return
	peers[peers.find(0)]=id
	if not peers.has(0):
		host.begin()
		ready_to_play=true
		for i in 2: assign.rpc_id(peers[i],i)
		print("PASS handshake 2")

@rpc("authority","call_remote","reliable",1)
func assign(i:int):
	host.me=i
	host.begin()
	ready_to_play=true
	print("SLOT ",i)

func valid(n:int,move:Vector2,yaw:float,pitch:float,flags:int,i:int)->bool:
	return i>=0 and n>last[i] and n-last[i]<1024 and move.is_finite() and move.length_squared()<=1.001 and is_finite(yaw) and absf(yaw)<10000 and is_finite(pitch) and absf(pitch)<=1.11 and flags>=0 and flags<128

@rpc("any_peer","call_remote","unreliable_ordered",0)
func command(n:int,move:Vector2,yaw:float,pitch:float,flags:int):
	if not host.server or not ready_to_play: return
	var i:=peers.find(multiplayer.get_remote_sender_id())
	if not valid(n,move,yaw,pitch,flags,i): return
	last[i]=n
	var data:={"move":move,"yaw":yaw,"pitch":pitch,"expires":clock+6}
	for j in FLAGS.size(): data[FLAGS[j]]=bool(flags & (1<<j))
	pending[i]=data

func consume(i:int)->Dictionary:
	var c:Dictionary=pending[i]
	if c.is_empty() or c.expires<clock:
		c={"move":Vector2.ZERO,"yaw":host.players[i].rotation.y,"pitch":0.0}
		for flag in FLAGS: c[flag]=false
	var out:=c.duplicate()
	for key in ["swap","jump","reload"]: c[key]=false
	return out

func send_input():
	if not ready_to_play: return
	var c:Dictionary=host.pad.sample()
	if harness: c.fire=true
	var flags:=0
	for j in FLAGS.size():
		if c[FLAGS[j]]: flags|=1<<j
	seq+=1
	command.rpc_id(1,seq,c.move,c.yaw,c.pitch,flags)

func broadcast():
	clock+=1
	if clock%2: return
	for i in 2:
		var list:=[]
		var a=host.players[i]
		for b in host.players:
			if a!=b and a.ray(a.eye(),b.eye()).get("collider")!=b:
				list.append([])
			else:
				list.append([b.position,b.rotation.y,b.pitch,b.hp,b.slot,b.ammo,b.loading,b.ads,b.crouched,b.kick,b.hits,b.shots])
		snapshot.rpc_id(peers[i],list,host.score,host.ticks,host.wait,host.round_no)

@rpc("authority","call_remote","unreliable_ordered",0)
func snapshot(list:Array,scores:Array,time:int,delay:int,round_id:int):
	if not ready_to_play: return
	if round_id!=host.round_no:
		host.pad.yaw=0 if host.me==0 else PI
		host.pad.pitch=0
	host.round_no=round_id
	host.score=scores
	host.ticks=time
	host.wait=delay
	for i in 2:
		var p=host.players[i]
		var row:Array=list[i]
		p.visible=not row.is_empty()
		p.col.set_deferred("disabled",row.is_empty())
		if row.is_empty(): continue
		p.position=row[0]
		p.rotation.y=row[1]
		p.pitch=row[2]
		p.hp=row[3]
		p.slot=row[4]
		p.ammo=row[5]
		p.loading=row[6]
		p.ads=row[7]
		p.stance(row[8])
		p.kick=row[9]
		if i==host.me and p.hits<row[10]: host.pad.confirmed=0.15
		p.hits=row[10]
		if p.shots<row[11]:
			host.audio.position=p.eye()
			host.audio.play()
		p.shots=row[11]
	if harness and scores.max()>0 and not has_meta("pass"):
		set_meta("pass",true)
		print("PASS authoritative round ",scores)

func finish():
	finished.rpc(host.score)
	print("PASS match ",host.score)
	ready_to_play=false
	if harness:
		await get_tree().create_timer(1).timeout
		get_tree().quit()

@rpc("authority","call_remote","reliable",1)
func finished(scores:Array):
	ready_to_play=false
	host.score=scores
	host.active=false
	host.pad.playing=false
	Input.mouse_mode=Input.MOUSE_MODE_VISIBLE
	host.pad.status=host.outcome()+"   %d × %d"%[scores[host.me],scores[1-host.me]]
	host.pad.queue_redraw()
	print("PASS result ",scores)
	if harness:
		await get_tree().create_timer(0.2+host.me*0.25).timeout
		get_tree().quit()