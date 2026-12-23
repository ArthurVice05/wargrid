extends SceneTree
func _init():
	var n=preload("res://duel_net.gd").new()
	assert(n.valid(1,Vector2.ZERO,0,0,0,0))
	assert(not n.valid(1,Vector2(2,0),0,0,0,0))
	assert(not n.valid(1,Vector2.ZERO,NAN,0,0,0))
	assert(not n.valid(1,Vector2.ZERO,0,0,128,0))
	assert(not n.valid(1,Vector2.ZERO,0,0,0,-1))
	n.last[0]=7
	assert(not n.valid(7,Vector2.ZERO,0,0,0,0))
	n.socket.close()
	n.free()
	call_deferred("touch")
func touch():
	var pad=preload("res://pad.gd").new()
	root.add_child(pad)
	pad.set_anchors_preset(Control.PRESET_TOP_LEFT)
	pad.playing=true
	for width in [1280,1440,1600]:
		pad.size=Vector2(width,720)
		for i in 3:
			var e:=InputEventScreenTouch.new()
			e.index=i
			e.pressed=true
			e.position=[Vector2(145,480),Vector2(700,300),pad.center("fire")][i]
			pad._input(e)
		var drag:=InputEventScreenDrag.new()
		drag.index=1
		drag.relative=Vector2(20,10)
		pad._input(drag)
		var c:Dictionary=pad.sample()
		assert(c.fire and c.move.y<0 and c.yaw<0)
		for i in 3:
			var e:=InputEventScreenTouch.new()
			e.index=i
			e.pressed=false
			pad._input(e)
		assert(not pad.sample().fire and pad.stick==Vector2.ZERO)
	print("PASS input + multitouch")
	quit()