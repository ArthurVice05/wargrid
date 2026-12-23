extends RefCounted

enum MatchPhase { WAITING, COUNTDOWN, LIVE, FINISHED, VOID }
enum CoreState { AVAILABLE, CARRIED, DROPPED, DOCKED_RELAY, DOCKED_COMMAND, CAPTURED_FINAL }
const HZ = 30
var phase := MatchPhase.LIVE
var state := CoreState.AVAILABLE
var carrier := -1
var owner := -1
var dock := ""
var progress := 0
var tick := 0
var thief := -1
var removal := 0
var position := Vector3.ZERO
var relays := {}
var events := []
var result := {}
var gate := false
var match_id := "offline"

func record(kind:String, actor:int):
	events.append({"match_id":match_id,"server_tick":tick,"event_seq":events.size()+1,"type":kind,"actor":actor,"team":owner,"dock":dock,"rule_version":1,"result":result.duplicate()})

func take(id:int, in_reach:bool):
	if phase != MatchPhase.LIVE or not in_reach or id < 0 or state not in [CoreState.AVAILABLE,CoreState.DROPPED]:
		return false
	carrier = id
	state = CoreState.CARRIED
	record("take",id)
	return true

func drop(id:int, at:Vector3, safe:bool):
	if phase != MatchPhase.LIVE or state != CoreState.CARRIED or carrier != id: return
	position = at if safe and at.is_finite() else Vector3.ZERO
	carrier = -1
	state = CoreState.DROPPED
	record("drop" if position == at and safe else "recover",id)

func install(id:int, team:int, site:String, in_reach:bool):
	if phase != MatchPhase.LIVE or state != CoreState.CARRIED or carrier != id or not in_reach: return false
	var secured:Array = relays.get(team,[])
	var command := site in ["N1","N2"]
	if command and secured.size() < 2: return false
	if not command and (site not in ["A","B","C","D"] or site in secured or secured.size() >= 2): return false
	dock = site
	owner = team
	carrier = -1
	state = CoreState.DOCKED_COMMAND if command else CoreState.DOCKED_RELAY
	record("dock",id)
	return true

func finish(team:int):
	if phase != MatchPhase.LIVE: return
	phase = MatchPhase.FINISHED
	result = {"winner":team,"tick":tick}
	record("finish",-1)

# Called once per authoritative tick. Server supplies living teams and validated removal candidate.
func step(teams:Array, candidate:int=-1, team:int=-1):
	if phase != MatchPhase.LIVE: return
	tick += 1
	if tick >= HZ*420:
		finish(-1)
		return
	if dock.is_empty(): return
	var alone := teams.size()==1
	if candidate >= 0 and alone and teams[0]==team:
		removal = removal+1 if thief==candidate else 1
		thief = candidate
		if removal == HZ*2:
			record("abort" if team==owner else "steal",candidate)
			carrier = candidate
			state = CoreState.CARRIED
			clear_dock()
		return
	thief = -1
	removal = 0
	if not alone or teams[0]!=owner: return
	progress += 1
	if state == CoreState.DOCKED_COMMAND and progress >= 30*HZ:
		state = CoreState.CAPTURED_FINAL
		finish(owner)
	elif state == CoreState.DOCKED_RELAY and progress >= 20*HZ:
		if not relays.has(owner): relays[owner]=[]
		relays[owner].append(dock)
		gate = gate or dock=="B"
		record("relay",-1)
		state = CoreState.DROPPED
		clear_dock()

func clear_dock():
	dock = ""
	owner = -1
	progress = 0
	thief = -1
	removal = 0