extends Control
const KEYS={"left":KEY_A,"right":KEY_D,"up":KEY_W,"down":KEY_S,"run":KEY_SHIFT,"low":KEY_C,"jump":KEY_SPACE,"reload":KEY_R,"swap":KEY_Q,"use":KEY_E,"shoulder":KEY_F}
const BUTTONS={"fire":[120,170,65,"TIRO"],"ads":[110,315,44,"MIRA"],"jump":[240,220,42,"PULO"],"low":[240,115,42,"BAIXO"],"swap":[350,72,38,"ARMA"],"reload":[115,54,40,"REC"],"run":[108,305,42,"CORRE"]}
var fingers:={}
var stick:=Vector2.ZERO
var yaw:=0.0
var pitch:=-0.04
var sensitivity:=0.003
var shoulder:=1
var mobile:=OS.has_feature("mobile")
var playing:=false
var edge:={}
var info:=""
var status:=""
var reticle:=Vector2.ZERO
var confirmed:=0.0
var amber:=Color("ffac26")
var ink:=Color("141a20dd")
signal start
func _ready():
	set_anchors_and_offsets_preset(PRESET_FULL_RECT)
	for action in KEYS:
		InputMap.add_action(action)
		var key:=InputEventKey.new()
		key.physical_keycode=KEYS[action]
		InputMap.action_add_event(action,key)
	for action in ["fire","ads"]:
		InputMap.add_action(action)
		var mouse:=InputEventMouseButton.new()
		mouse.button_index=MOUSE_BUTTON_LEFT if action=="fire" else MOUSE_BUTTON_RIGHT
		InputMap.action_add_event(action,mouse)
	Input.emulate_mouse_from_touch=false

func center(k:String)->Vector2:
	var b:Array=BUTTONS[k]
	return Vector2(b[0] if k=="run" else size.x-b[0],size.y-b[1])

func look(delta:Vector2):
	yaw-=delta.x*sensitivity
	pitch=clampf(pitch-delta.y*sensitivity,-1.1,1.05)

func _input(e):
	if not playing:
		if (e is InputEventScreenTouch or e is InputEventMouseButton or (e is InputEventKey and e.keycode==KEY_ENTER)) and e.pressed:
			mobile=e is InputEventScreenTouch
			start.emit()
		return
	if e.is_action_pressed("ui_cancel"):
		Input.mouse_mode=Input.MOUSE_MODE_VISIBLE
	if e is InputEventMouseButton and e.pressed and not mobile: Input.mouse_mode=Input.MOUSE_MODE_CAPTURED
	if e is InputEventMouseMotion and Input.mouse_mode==Input.MOUSE_MODE_CAPTURED: look(e.relative)
	if e is InputEventScreenTouch:
		mobile=true
		if not e.pressed:
			if fingers.get(e.index)=="stick": stick=Vector2.ZERO
			fingers.erase(e.index)
			return
		for k in BUTTONS:
			if e.position.distance_to(center(k))<=BUTTONS[k][2]+6:
				fingers[e.index]=k
				edge[k]=true
				return
		fingers[e.index]="stick" if e.position.x<size.x*0.38 else "look"
		if fingers[e.index]=="stick": stick=((e.position-Vector2(145,size.y-145))/95).limit_length()
	if e is InputEventScreenDrag:
		if fingers.get(e.index)=="look": look(e.relative)
		if fingers.get(e.index)=="stick": stick=((e.position-Vector2(145,size.y-145))/95).limit_length()

func sample()->Dictionary:
	var c:={"move":stick if mobile else Input.get_vector("left","right","up","down"),"yaw":yaw,"pitch":pitch}
	for k in BUTTONS:
		c[k]=(edge.has(k) or Input.is_action_just_pressed(k)) if k in ["jump","swap","reload"] else (fingers.values().has(k) or Input.is_action_pressed(k) or edge.has(k))
	edge.clear()
	if Input.is_action_just_pressed("shoulder"): shoulder*=-1
	return c

func label(p:Vector2,t:String,n:int,color:=Color.WHITE):
	var width:=ThemeDB.fallback_font.get_string_size(t,HORIZONTAL_ALIGNMENT_LEFT,-1,n).x
	draw_string(ThemeDB.fallback_font,p-Vector2(width/2,0),t,HORIZONTAL_ALIGNMENT_LEFT,-1,n,color)

func _draw():
	var mid:=size/2
	if not playing:
		draw_rect(Rect2(0,0,size.x,size.y),Color("0a101976"))
		draw_rect(Rect2(mid-Vector2(370,175),Vector2(740,350)),ink)
		draw_rect(Rect2(mid-Vector2(370,175),Vector2(740,6)),amber)
		label(mid+Vector2(0,-82),"WARGRID",64)
		label(mid+Vector2(0,-27),status,25,amber)
		label(mid+Vector2(0,20),"CAIS 03    /    X1   •   MELHOR DE 5    /    45 s",19)
		draw_rect(Rect2(mid+Vector2(-200,58),Vector2(400,74)),amber)
		label(mid+Vector2(0,106),"JOGAR   »",32,Color("141a20"))
		return
	draw_rect(Rect2(mid.x-245,14,490,72),ink)
	label(Vector2(mid.x,45),status,23,amber)
	label(Vector2(mid.x,73),"CAIS 03    /    DUELO",16)
	draw_rect(Rect2(mid.x-220,size.y-64,440,52),ink)
	label(Vector2(mid.x,size.y-30),info,21)
	for d in [Vector2.UP,Vector2.DOWN,Vector2.LEFT,Vector2.RIGHT]:
		draw_line(reticle+d*5,reticle+d*14,amber if confirmed>0 else Color.WHITE,3)
	if mobile:
		var base:=Vector2(145,size.y-145)
		draw_circle(base,100,ink)
		draw_circle(base+stick*74,35,amber)
		for k in BUTTONS:
			draw_circle(center(k),BUTTONS[k][2],ink)
			draw_circle(center(k),BUTTONS[k][2],amber,false,2)
			label(center(k)+Vector2(0,6),BUTTONS[k][3],16)
	else: label(Vector2(mid.x,size.y-83),"WASD mover    SHIFT correr    C agachar    Q arma    R recarregar    F ombro",16)