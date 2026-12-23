using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Random=UnityEngine.Random;

namespace Wargrid {
public partial class Match:MonoBehaviour {
    public static Match Instance;
    public List<Operator> actors=new();
    public CoreRules rules;
    Morro map; Streets streets; Transform round,core;
    Camera cam; Operator hero;
    [SerializeField] GameObject heroVisualPrefab;
    OperatorPresentation heroVisual;
    readonly List<OperatorPresentation> operatorVisuals=new();
    AudioClip report; AudioSource[] voices=new AudioSource[10];int voice;
    float clock,yaw,pitch,recoil,marker,toastUntil,shoulder=1;
    string notice="";
    bool playing,paused,ads;
    int bots=7,level=1;
    Vector3 focus;
    int aliveBlue,aliveRed;
    static readonly string[] Difficulty={"RECRUTA","TÁTICO","VETERANO"};
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot(){if(!Instance)new GameObject("WARGRID").AddComponent<Match>();}
    void Awake(){
        Instance=this;Application.targetFrameRate=Application.isMobilePlatform?30:60;
        Screen.orientation=ScreenOrientation.LandscapeLeft;
        QualitySettings.vSyncCount=0;QualitySettings.shadowDistance=Application.isMobilePlatform?28:65;
        cam=Camera.main;
        if(!cam){cam=new GameObject("Camera").AddComponent<Camera>();cam.gameObject.AddComponent<AudioListener>();}
        cam.nearClipPlane=.055f;cam.farClipPlane=340;cam.backgroundColor=new Color(.44f,.74f,.93f);
        cam.clearFlags=CameraClearFlags.Skybox;
        var sun=new GameObject("Sol").AddComponent<Light>();sun.type=LightType.Directional;
        sun.transform.rotation=Quaternion.Euler(44,-38,0);sun.color=new Color(1,.89f,.73f);sun.intensity=.92f;
        sun.shadows=LightShadows.Hard;sun.shadowStrength=.72f;RenderSettings.sun=sun;
        RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new Color(.39f,.43f,.49f);
        RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Linear;RenderSettings.fogStartDistance=52;RenderSettings.fogEndDistance=205;
        RenderSettings.fogColor=new Color(.76f,.83f,.87f);
        map=new Morro(transform);streets=new Streets();
        mist=Cloud(false);flame=Cloud(true);
        report=AudioClip.Create("Estalo",5500,1,22050,false);
        float[] samples=new float[5500];for(int i=0;i<samples.Length;i++)samples[i]=(Random.value-.5f)*Mathf.Exp(-i/900f);
        report.SetData(samples,0);
        for(int i=0;i<voices.Length;i++){voices[i]=new GameObject("Audio").AddComponent<AudioSource>();voices[i].spatialBlend=.8f;voices[i].minDistance=4;}
        bots=PlayerPrefs.GetInt("bots",7);level=PlayerPrefs.GetInt("level",1);
        Menu();
    }
    void Sound(Vector3 p,float speed){
        var a=voices[voice++%voices.Length];a.transform.position=p;a.pitch=speed;a.PlayOneShot(report,.52f);
    }
    void Unlock(bool free){
        Cursor.lockState=free||Application.isMobilePlatform?CursorLockMode.None:CursorLockMode.Locked;
        Cursor.visible=free;
    }
    void Menu(){
        playing=paused=false;Unlock(true);
        if(round)round.gameObject.SetActive(false);
        cam.transform.position=new Vector3(29,24,-44);cam.transform.LookAt(new Vector3(-11,1,4));cam.fieldOfView=58;
    }
    public void Begin(int total,int difficulty){
        bots=Mathf.Clamp(total,0,31);level=Mathf.Clamp(difficulty,0,2);
        PlayerPrefs.SetInt("bots",bots);PlayerPrefs.SetInt("level",level);
        if(round){round.gameObject.SetActive(false);Destroy(round.gameObject);}
        round=new GameObject("Treino").transform;
        effects.Clear();actors.Clear();fingers.Clear();rules=new CoreRules();
        clock=yaw=marker=nextThrow=recoil=toastUntil=0;pitch=4;selected=0;stock=new[]{2,1,2,1};
        heroVisual=null;smokePoseAt=-1f;pendingSmoke=false;
        operatorVisuals.Clear();
        for(int i=0;i<=bots;i++){
            var p=new GameObject(i==0?"Você":"BOT "+i).AddComponent<Operator>();
            p.transform.SetParent(round);p.Setup(map,i,i%2,Morro.Spawn(i%2,i/2));actors.Add(p);
            OperatorPresentation presentation=null;
            if(heroVisualPrefab){
                var visual=Instantiate(heroVisualPrefab,p.transform);
                presentation=visual.AddComponent<OperatorPresentation>();
                if(!presentation.Setup(p,map,heroVisual)){visual.SetActive(false);Destroy(visual);presentation=null;}
            }
            operatorVisuals.Add(presentation);
            if(i==0)heroVisual=presentation;
        }
        hero=actors[0];
        core=map.Part(round,new(0,1,0),Vector3.one*.72f,"FFA314");
        map.Part(core,Vector3.zero,Vector3.one*1.18f,"332D25").localRotation=Quaternion.Euler(0,45,0);
        playing=true;paused=false;Unlock(false);Physics.SyncTransforms();
        Toast("CAPTURE O CORE NO CAMPO");
    }
    void Toast(string s){notice=s;toastUntil=clock+2.4f;}
    void Update(){
        if(!playing||rules.ended)return;
        if(Input.GetKeyDown(KeyCode.Escape)){paused=!paused;Unlock(paused);}
        if(paused)return;
        float dt=Mathf.Min(Time.deltaTime,.065f);clock+=dt;
        Controls(dt);aliveBlue=aliveRed=0;
        foreach(var p in actors){
            if(!p.Alive)continue;
            if(p.team==0)aliveBlue++;else aliveRed++;
            p.Gun.Tick(clock);
            if(p.id!=0)Brain(p,dt);
        }
        Effects(dt);Objective(dt);
        if(!hero.Alive){rules.ended=true;Toast("ELIMINADO");}
        if(rules.ended)Unlock(true);
    }
    void Damage(Operator p,int amount,Operator by){
        if(!p.Alive||(p.team==by.team&&p!=by))return;
        p.hp=Mathf.Max(0,p.hp-amount);p.hurt=clock+.28f;
        if(by==hero&&p!=hero)marker=clock+.14f;
        if(p.Alive)return;
        if(p!=by)by.kills++;
        rules.Drop(p.id,Flat(p.Pos));p.gameObject.SetActive(false);
        if(by==hero&&p!=hero)Toast("BOT "+p.id+" ELIMINADO");
    }
    void Fire(Operator p,Vector3 dir,float error){
        var g=p.Gun;
        if(g.loaded==0){g.Reload(clock);return;}
        if(!g.Fire(clock))return;
        Sound(p.Eye,1+p.slot*.1f);
        if(p==hero)recoil=Mathf.Min(6,recoil+(ads?.58f:1.05f));if(p.id>=0&&p.id<operatorVisuals.Count&&operatorVisuals[p.id])operatorVisuals[p.id].Fire();
        dir=(dir+Random.insideUnitSphere*error).normalized;
        if(Physics.Raycast(p.Eye,dir,out var hit,110,Morro.Mask|(1<<Morro.Body))){
            var victim=hit.collider.GetComponent<Operator>();
            if(victim&&victim!=p)Damage(victim,hit.point.y>victim.Eye.y-.12f?Mathf.RoundToInt(g.damage*1.45f):g.damage,p);
        }
    }
    static Vector3 Flat(Vector3 v)=>new(v.x,0,v.z);
    Vector3 CorePos=>rules.carrier>=0?actors[rules.carrier].Pos:rules.ground;
    bool Near(Operator p,Vector3 point)=>Flat(p.Pos-point).sqrMagnitude<8 && !Physics.Linecast(p.Eye,point+Vector3.up*1.6f,Morro.Mask);
    void Objective(float dt){
        bool blue=false,red=false;int removal=-1;
        foreach(var p in actors){
            if(!p.Alive)continue;
            bool use=p!=hero||interact;
            if(rules.site>=0){
                if(Flat(p.Pos-rules.ground).sqrMagnitude>49)continue;
                if(p.team==0)blue=true;else red=true;
                if(use&&p.team!=rules.owner&&Near(p,rules.ground)&&removal<0)removal=p.id;
            }else if(use&&rules.carrier==p.id){
                for(int i=0;i<6;i++)if(Near(p,Morro.Sites[i])&&rules.Dock(p.id,p.team,i,Morro.Sites[i])){
                    Toast("DEFENDA  /  "+Morro.Names[i]);break;
                }
            }else if(use&&rules.carrier<0&&clock>=p.dropLock&&Near(p,rules.ground)&&rules.Take(p.id)){
                p.slot=1;Toast(p==hero?"CORE COM VOCÊ  /  PISTOLA": "CORE CAPTURADO");
            }
        }
        int previous=rules.site;
        rules.Step(dt,rules.owner==0?blue:red,rules.owner==0?red:blue,removal);
        if(previous>=0&&rules.site<0)Toast(rules.carrier>=0?"CORE ROUBADO":"CONEXÃO COMPLETA");
        if(rules.carrier>=0)actors[rules.carrier].slot=1;
        core.position=CorePos+Vector3.up*(rules.carrier>=0?2.25f:rules.site>=0?1.95f:1.04f);
        core.rotation=Quaternion.Euler(35,clock*64,45);
    }
    Vector3 Destination(Operator p){
        if(rules.carrier!=p.id)return CorePos;
        float best=float.MaxValue;Vector3 point=CorePos;
        for(int i=0;i<6;i++)if(rules.Allowed(p.team,i)){
            float d=(p.Pos-Morro.Sites[i]).sqrMagnitude;
            if(d<best){best=d;point=Morro.Sites[i];}
        }
        return point;
    }
    void Brain(Operator p,float dt){
        if(clock<p.blind){p.target=-1;return;}
        if(p.Gun.loaded==0&&!p.Gun.Reload(clock)&&p.Gun.reserve==0&&rules.carrier!=p.id)
            for(int i=0;i<3;i++)if(p.guns[i].loaded+p.guns[i].reserve>0){p.slot=i;break;}
        if(clock>=p.think){
            p.think=clock+.19f+Random.value*.09f;
            int enemy=-1;float best=Mathf.Pow(32+level*13,2);
            foreach(var q in actors){
                if(!q.Alive||q.team==p.team)continue;
                var delta=q.Eye-p.Eye;float dist=delta.sqrMagnitude;
                if(dist>best||dist>100&&Vector3.Dot(p.transform.forward,delta.normalized)<-.15f)continue;
                if(Smoky(p.Eye,q.Eye)||Physics.Linecast(p.Eye,q.Eye,Morro.Mask))continue;
                best=dist;enemy=q.id;
            }
            if(enemy!=p.target)p.shootAt=clock+(level==0?.92f:level==1?.49f:.21f);
            p.target=enemy;
            Vector3 dest=Destination(p);
            if(enemy>=0){p.seen=actors[enemy].Pos;p.lastSeen=clock;}
            if(enemy<0&&p.lastSeen>0&&clock-p.lastSeen<2.5f&&rules.carrier!=p.id)dest=p.seen;
            if(rules.carrier!=p.id&&(rules.carrier>=0||rules.site>=0)&&p.id%3!=1)
                dest+=Quaternion.Euler(0,p.id*137,0)*Vector3.forward*4.3f;
            if(p.hp<38||p.Gun.finish>clock){
                if(enemy>=0){
                    var away=Flat(p.Pos-p.seen).normalized;
                    for(int k=0;k<7;k++){
                        var cover=p.Pos+Quaternion.Euler(0,(k%2==0?1:-1)*k*28,0)*away*6;
                        if(!Physics.CheckSphere(cover+Vector3.up,.6f,Morro.Mask)&&Physics.Linecast(p.seen+Vector3.up*1.5f,cover+Vector3.up,Morro.Mask)){dest=cover;break;}
                    }
                }
            }
            p.goal=dest;
            var deltaGoal=Flat(dest-p.Pos);
            bool blocked=Physics.SphereCast(p.Pos+Vector3.up,.42f,deltaGoal.normalized,out _,deltaGoal.magnitude,Morro.Mask);
            p.heading=Flat((blocked?streets.Next(p.Pos,dest):dest)-p.Pos).normalized;
            if(deltaGoal.sqrMagnitude<3)p.heading=Vector3.zero;
            if((p.old-p.Pos).sqrMagnitude<.02f&&deltaGoal.sqrMagnitude>6)p.stuck=clock+.36f;
            p.old=p.Pos;
        }
        Vector3 move=p.heading*(p.target<0?5.9f:3.3f),face=p.heading;
        float lookPitch=0;
        if(p.target>=0){
            var q=actors[p.target];var aim=q.Eye-Vector3.up*.28f-p.Eye;face=Flat(aim);
            lookPitch=-Mathf.Atan2(aim.y,face.magnitude)*Mathf.Rad2Deg;
            if(q.Alive&&clock>=p.shootAt&&!Smoky(p.Eye,q.Eye)&&!Physics.Linecast(p.Eye,q.Eye,Morro.Mask)){
                Fire(p,aim.normalized,(level==0?.13f:level==1?.065f:.032f)+p.Gun.spread);
                if(p.Gun.loaded%5==0)p.shootAt=clock+.52f;
            }
            if(rules.carrier!=p.id&&aim.sqrMagnitude<350)move=Vector3.Cross(Vector3.up,face.normalized)*Mathf.Sin(clock*2+p.id)*3;
        }
        if(face.sqrMagnitude>.01f)p.angle=Mathf.Atan2(face.x,face.z)*Mathf.Rad2Deg;
        p.Move(move,false,clock<p.stuck,p.angle,dt);
        if(operatorVisuals[p.id])operatorVisuals[p.id].Pose(lookPitch,p.target>=0,move.magnitude/5.9f,dt);
    }
}
}