using UnityEngine;
using System.Collections.Generic;

namespace Wargrid {
public partial class Match {
    static readonly Color amber=new(1,.66f,.085f), ink=new(.043f,.072f,.096f,.94f),steel=new(.13f,.19f,.23f,.94f),cyan=new(.28f,.84f,1),green=new(.54f,.92f,.44f);
    bool interact;
    Vector2 stick;
    readonly Dictionary<int,int> fingers=new();
    readonly string[] actions={"TIRO","MIRA","PULO","BAIXO","ARMA","REC","USAR","LANÇAR","TIPO","SOLTAR","CORRER","II"};
    float scale=>Mathf.Min(Screen.safeArea.width/1280f,Screen.safeArea.height/720f);
    float W=>Screen.safeArea.width/scale;
    float H=>Screen.safeArea.height/scale;
    Rect Key(int i){
        float x=W,y=H;
        return i switch {
            0=>new(x-164,y-244,122,110),1=>new(x-130,y-347,90,80),2=>new(x-253,y-296,78,75),
            3=>new(x-248,y-195,78,76),4=>new(x-135,y-100,99,74),5=>new(x-250,y-100,96,74),
            6=>new(x-370,y-242,100,78),7=>new(x-354,y-149,88,70),8=>new(x-354,y-71,88,58),
            9=>new(35,y-374,105,65),10=>new(157,y-344,110,72),_=>new(x-94,18,70,60)};
    }
    void Controls(float dt){
        var axis=new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical"));
        bool fire=Input.GetMouseButton(0)&&!Application.isMobilePlatform,run=Input.GetKey(KeyCode.LeftShift),low=Input.GetKey(KeyCode.C);
        bool jump=Input.GetKeyDown(KeyCode.Space),swap=Input.GetKeyDown(KeyCode.Q),reload=Input.GetKeyDown(KeyCode.R),drop=Input.GetKeyDown(KeyCode.X),launch=Input.GetKeyDown(KeyCode.G);
        ads=Input.GetMouseButton(1);interact=Input.GetKey(KeyCode.E);
        if(Input.GetKeyDown(KeyCode.F))shoulder=-shoulder;
        if(Input.GetKeyDown(KeyCode.T))selected=(selected+1)%4;
        for(int i=0;i<4;i++)if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i)))selected=i;
        Vector2 look=Application.isMobilePlatform?Vector2.zero:new Vector2(Input.GetAxisRaw("Mouse X"),Input.GetAxisRaw("Mouse Y"))*2.25f;
        for(int n=0;n<Input.touchCount;n++){
            Touch t=Input.GetTouch(n);var safe=Screen.safeArea;Vector2 pos=new Vector2(t.position.x-safe.xMin,safe.yMax-t.position.y)/scale;
            bool began=t.phase==TouchPhase.Began;
            if(began){
                int code=pos.x<W*.4f?-1:-2;
                for(int j=0;j<actions.Length;j++)if(Key(j).Contains(pos)){code=j;break;}
                fingers[t.fingerId]=code;
            }
            if(!fingers.TryGetValue(t.fingerId,out int k))continue;
            if(t.phase==TouchPhase.Ended||t.phase==TouchPhase.Canceled){fingers.Remove(t.fingerId);continue;}
            switch(k){
                case -1:axis=Vector2.ClampMagnitude(new Vector2(pos.x-147,H-148-pos.y)/91,1);break;
                case -2:look+=t.deltaPosition/scale*.155f;break;
                case 0:fire=true;look+=t.deltaPosition/scale*.155f;break;
                case 1:ads=true;break;case 2:jump|=began;break;case 3:low=true;break;
                case 4:swap|=began;break;case 5:reload|=began;break;case 6:interact=true;break;
                case 7:launch|=began;break;case 8:if(began)selected=(selected+1)%4;break;
                case 9:drop|=began;break;case 10:run=true;break;case 11:if(began){paused=true;Unlock(true);}break;
            }
        }
        stick=Vector2.ClampMagnitude(axis,1);yaw+=look.x*(ads?.56f:1);pitch=Mathf.Clamp(pitch-look.y*(ads?.56f:1),-68,68);
        recoil=Mathf.MoveTowards(recoil,0,dt*7);
        var rotation=Quaternion.Euler(0,yaw,0);
        hero.Move(rotation*new Vector3(stick.x,0,stick.y)*(low?2.4f:ads?3.3f:run?7.7f:5.25f),low,jump,yaw,dt);
        if(swap&&rules.carrier!=0){hero.Gun.finish=0;hero.slot=(hero.slot+1)%3;}
        if(drop&&rules.carrier==0){rules.Drop(0,Flat(hero.Pos));hero.dropLock=clock+1.25f;}
        if(reload&&!hero.Gun.Reload(clock)&&hero.Gun.reserve==0)Toast("SEM RESERVA   /   TROQUE DE ARMA");
        if(launch)RequestThrow();
        UpdateThrowPose();
        if(heroVisual)heroVisual.Pose(pitch-recoil,ads,stick.magnitude,dt);
        var aim=Quaternion.Euler(pitch-recoil,yaw,0);
        Vector3 offset=aim*new Vector3(.68f*shoulder,.26f,ads?-1.6f:-3.4f);
        cam.transform.rotation=aim;
        cam.transform.position=hero.Eye+offset.normalized*(Physics.SphereCast(hero.Eye,.16f,offset.normalized,out var h,offset.magnitude,Morro.Mask)?Mathf.Max(.05f,h.distance-.04f):offset.magnitude);
        cam.fieldOfView=Mathf.Lerp(cam.fieldOfView,ads?43:66,dt*14);
        focus=Physics.Raycast(cam.transform.position,cam.transform.forward,out var hit,110,Morro.Mask|(1<<Morro.Body))&&hit.collider.gameObject!=hero.gameObject?hit.point:cam.transform.position+cam.transform.forward*110;
        if(fire)Fire(hero,(focus-hero.Eye).normalized,hero.Gun.spread*(ads?.38f:1));
    }
    GUIStyle style;
    void Panel(Rect r,Color color){GUI.color=color;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=Color.white;}
    void Text(Rect r,string s,int size,Color color,bool left=false){
        style??=new GUIStyle(GUI.skin.label){fontStyle=FontStyle.Bold,clipping=TextClipping.Clip,wordWrap=false};
        style.fontSize=size;style.alignment=left?TextAnchor.MiddleLeft:TextAnchor.MiddleCenter;style.normal.textColor=color;
        GUI.Label(r,s,style);
    }
    bool Button(Rect r,string s,bool hot=false,int size=21){
        bool press=GUI.Button(r,GUIContent.none,GUIStyle.none);
        Panel(r,hot?amber:steel);Text(r,s,size,hot?ink:Color.white);return press;
    }
    void OnGUI(){
        var safe=Screen.safeArea;
        GUI.matrix=Matrix4x4.TRS(new(safe.xMin,Screen.height-safe.yMax,0),Quaternion.identity,Vector3.one*scale);
        float mid=W/2;
        if(!playing){
            Panel(new(0,0,W,86),ink);Panel(new(42,24,9,38),amber);
            Text(new(65,0,410,86),"WARGRID  ///",39,Color.white,true);
            Text(new(W-370,0,350,86),"TREINO     /     CORE WAR",21,amber);
            float y=(H-530)/2+36;
            Panel(new(44,y,503,530),ink);Panel(new(44,y,503,5),amber);
            Text(new(76,y+20,440,36),"01     /     RIO DE JANEIRO",19,amber,true);
            Text(new(76,y+53,440,62),"ALTO DA BOLA",44,Color.white,true);
            Text(new(76,y+116,440,42),"BOTS     /     INCLUINDO ALIADOS",17,cyan,true);
            if(Button(new(76,y+165,66,60),"−"))bots=Mathf.Max(0,bots-1);
            if(Button(new(447,y+165,66,60),"+"))bots=Mathf.Min(31,bots+1);
            Text(new(150,y+158,290,48),bots+" BOTS",28,Color.white);
            Text(new(149,y+200,294,24),(1+bots/2)+" AZUL    ×    "+((bots+1)/2)+" VERMELHO",15,amber);
            for(int i=0;i<5;i++){
                int n=(1<<(i+1))-1;
                if(Button(new(76+i*89,y+238,81,39),((n+1)/2)+" × "+((n+1)/2),bots==n,16))bots=n;
            }
            Text(new(76,y+290,432,38),"DIFICULDADE",17,cyan,true);
            for(int i=0;i<3;i++)if(Button(new(76+i*148,y+332,141,53),Difficulty[i],level==i,17))level=i;
            if(Button(new(76,y+413,437,83),"INICIAR TREINO   »",true,28))Begin(bots,level);
            Panel(new(W-546,H-133,507,96),ink);
            Text(new(W-528,H-127,475,41),"CAMPO  ›  2 TERMINAIS  ›  CENTRAL",22,amber);
            Text(new(W-528,H-89,475,39),"Capture o CORE e defenda cada conexão.",18,Color.white);
            return;
        }
        if(paused||rules.ended){
            Panel(new(0,0,W,H),new Color(0,0,0,.56f));Panel(new(mid-282,H/2-175,564,350),ink);
            string title=paused?"PAUSA":!hero.Alive?"ELIMINADO":rules.winner==0?"VITÓRIA":rules.winner==1?"DERROTA":"EMPATE";
            Text(new(mid-270,H/2-158,540,78),title,46,amber);
            Text(new(mid-270,H/2-80,540,55),hero.kills+" ELIMINAÇÕES    /    "+rules.Count(0)+" CONEXÕES",21,Color.white);
            if(Button(new(mid-205,H/2,410,67),paused?"CONTINUAR":"JOGAR DE NOVO",true)){
                if(paused){paused=false;Unlock(false);}else Begin(bots,level);
            }
            if(Button(new(mid-205,H/2+82,410,60),"VOLTAR AO MENU"))Menu();
            return;
        }
        if(Event.current.type!=EventType.Repaint)return;
        var gun=hero.Gun;
        int seconds=Mathf.Max(0,Mathf.CeilToInt(rules.remaining));
        Panel(new(mid-214,12,428,53),ink);
        Text(new(mid-205,12,115,53),"AZUL  "+aliveBlue,18,cyan);
        Text(new(mid-100,12,200,53),$"{seconds/60:00}:{seconds%60:00}",29,Color.white);
        Text(new(mid+86,12,125,53),"RUBRO  "+aliveRed,18,new(1,.49f,.33f));
        string objective=rules.site>=0?Morro.Names[rules.site]+(rules.contested?"   DISPUTA":"   DEFESA")+"   "+Mathf.CeilToInt((rules.site<4?20:30)-rules.progress)+" s":
            rules.carrier==0?(rules.Count(0)<2?"INSTALE NO TERMINAL":"ATIVE N1 OU N2"):rules.carrier<0?"PEGUE O CORE":"CORE EM TRANSPORTE";
        Panel(new(mid-245,70,490,40),ink);Text(new(mid-245,70,490,40),objective+"     /     "+rules.Count(0)+" DE 2",18,amber);
        if(rules.site>=0)Panel(new(mid-245,108,490*rules.progress/(rules.site<4?20:30),5),cyan);
        if(toastUntil>clock)Text(new(mid-310,119,620,40),notice,20,Color.white);
        Panel(new(24,24,182,182),ink);
        for(int i=0;i<6;i++)MapDot(Morro.Sites[i],Morro.Names[i],i<4?cyan:green);
        MapDot(CorePos,"◆",amber);MapDot(hero.Pos,"+",Color.white);
        foreach(var p in actors)if(p!=hero&&p.team==0&&p.Alive)MapDot(p.Pos,"•",cyan);
        foreach(var mate in actors){
            if(mate==hero||!mate.Alive||mate.team!=hero.team||(mate.Pos-hero.Pos).sqrMagnitude>900)continue;
            var point=cam.WorldToScreenPoint(mate.Pos+Vector3.up*2.16f);
            if(point.z<=0||Smoky(hero.Eye,mate.Eye)||Physics.Linecast(hero.Eye,mate.Eye,Morro.Mask))continue;
            var x1=(point.x-safe.xMin)/scale;
            var y1=(safe.yMax-point.y)/scale;
            if(y1<130||y1>H-135)continue;
            Panel(new(x1-27,y1,54,19),ink);
            Text(new(x1-27,y1,54,19),"BOT "+mate.id,11,cyan);
            Panel(new(x1-27,y1+19,.54f*mate.hp,3),green);
        }
        var target=rules.carrier==0?Destination(hero):CorePos;
        var sp=cam.WorldToScreenPoint(target+Vector3.up*2.7f);
        if(sp.z>0&&!Smoky(hero.Eye,target+Vector3.up)){
            float x=Mathf.Clamp((sp.x-safe.xMin)/scale,92,W-92),y=Mathf.Clamp((safe.yMax-sp.y)/scale,154,H-125);
            Panel(new(x-80,y-17,160,34),ink);Text(new(x-80,y-17,160,34),(rules.carrier==0?"DESTINO":"CORE")+"   "+(int)Vector3.Distance(hero.Pos,target)+" m",16,amber);
        }
        for(int i=-1;i<=1;i+=2){
            Color c=clock<marker?amber:Color.white;
            Panel(new(mid+i*12-5,H/2-1,10,2),c);Panel(new(mid-1,H/2+i*12-5,2,10),c);
        }
        Panel(new(mid-250,H-80,500,64),ink);
        Panel(new(mid-230,H-36,1.6f*hero.hp,7),green);
        Text(new(mid-230,H-76,178,40),"VIDA   "+hero.hp,19,Color.white,true);
        Text(new(mid-68,H-80,308,64),gun.name+"    "+(gun.finish>0?"RECARGA":gun.loaded+" / "+gun.reserve),24,Color.white);
        Panel(new(mid-111,H-118,222,34),ink);
        Text(new(mid-180,H-119,360,33),Types[selected]+"   × "+stock[selected],20,amber);
        if(Application.isMobilePlatform){
            Panel(new(49,H-246,196,196),new Color(0,0,0,.35f));
            Panel(new(116+stick.x*69,H-179-stick.y*69,62,62),amber);
            for(int i=0;i<actions.Length;i++){if(i==9&&rules.carrier!=0)continue;Panel(Key(i),i==0?amber:ink);Text(Key(i),actions[i],15,i==0?ink:Color.white);}
        }else {
            Panel(new(W-305,22,283,108),ink);
            Text(new(W-300,25,275,32),"E  Usar     X  Soltar     Q  Arma",16,Color.white);
            Text(new(W-300,57,275,32),"1–4  Granada     G  Lançar",16,amber);
            Text(new(W-300,89,275,32),"R  Recarga     ESC  Menu",16,Color.white);
        }
        if(hero.hurt>clock)Panel(new(0,0,W,H),new Color(1,.08f,.02f,.17f));
        if(Smoky(cam.transform.position,cam.transform.position))Panel(new(0,0,W,H),new Color(.49f,.51f,.5f,.91f));
        if(hero.blind>clock)Panel(new(0,0,W,H),new Color(1,1,1,Mathf.Clamp01(hero.blind-clock)));
    }
    void MapDot(Vector3 p,string s,Color c)=>Text(new(99+p.x,102-p.z,32,26),s,15,c);
}
}