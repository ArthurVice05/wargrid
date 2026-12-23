using UnityEngine;

namespace Wargrid {
public sealed class OperatorPresentation : MonoBehaviour {
    Animator rig;
    Operator owner;
    Transform prop, smoke, leftGrip;
    GameObject[] weapons;
    Quaternion rightRest, leftRest;
    Transform rightShoulder, leftShoulder;
    float rightReach,leftReach;
    // Os três clipes Humanoid têm aproximadamente -35 graus de yaw no quadril.
    const float ClipYawCorrection=35f;
    float pitch, kick, throwTime=-1f;
    bool aiming;
    int shownSlot=-1;
    public const float ReleaseTime=.24f;

    public bool Setup(Operator actor,Morro map,OperatorPresentation fitted=null){
        rig=GetComponent<Animator>();
        var skin=GetComponentInChildren<SkinnedMeshRenderer>();
        if(!rig||!skin||!rig.isHuman||!rig.runtimeAnimatorController)return false;
        owner=actor;
        rig.applyRootMotion=false;
        rig.cullingMode=actor.id==0?AnimatorCullingMode.AlwaysAnimate:AnimatorCullingMode.CullUpdateTransforms;
        rig.Rebind();
        if(fitted){
            transform.localPosition=fitted.transform.localPosition;
            transform.localRotation=fitted.transform.localRotation;
            transform.localScale=fitted.transform.localScale;
        }else{
            if(!Fit(actor,skin))return false;
            transform.localRotation=Quaternion.AngleAxis(ClipYawCorrection,Vector3.up)*transform.localRotation;
        }
        rightShoulder=rig.GetBoneTransform(HumanBodyBones.RightUpperArm);
        leftShoulder=rig.GetBoneTransform(HumanBodyBones.LeftUpperArm);
        var rightHand=rig.GetBoneTransform(HumanBodyBones.RightHand);
        var leftHand=rig.GetBoneTransform(HumanBodyBones.LeftHand);
        if(!rightShoulder||!leftShoulder||!rightHand||!leftHand)return false;
        rightReach=ArmReach(rightShoulder,rig.GetBoneTransform(HumanBodyBones.RightLowerArm),rightHand);
        leftReach=ArmReach(leftShoulder,rig.GetBoneTransform(HumanBodyBones.LeftLowerArm),leftHand);
        var bindSpace=Quaternion.Inverse(actor.transform.rotation*Quaternion.AngleAxis(ClipYawCorrection,Vector3.up));
        rightRest=Quaternion.FromToRotation(Vector3.right,Vector3.forward)*bindSpace*rightHand.rotation;
        leftRest=Quaternion.FromToRotation(Vector3.left,Vector3.forward)*bindSpace*leftHand.rotation;
        prop=new GameObject("Visual da arma").transform;prop.SetParent(actor.transform,false);
        leftGrip=new GameObject("Apoio esquerdo").transform;leftGrip.SetParent(prop,false);
        weapons=new GameObject[3];
        palette=map;
        if(actor.id==0){smoke=BuildSmoke(map,actor.transform);smoke.gameObject.SetActive(false);}
        crouchPose=new CrouchPose(rig,actor);
        AddTeamPatches(actor,map);
        UpdateWeapon();
        foreach(var renderer in actor.suit.GetComponentsInChildren<Renderer>(true))renderer.enabled=false;
        Pose(0,false,0,0);
        return true;
    }
    static float ArmReach(Transform shoulder,Transform elbow,Transform hand){
        return elbow?(Vector3.Distance(shoulder.position,elbow.position)+Vector3.Distance(elbow.position,hand.position))*.94f:
            Vector3.Distance(shoulder.position,hand.position)*.94f;
    }

    Morro palette;
    bool Fit(Operator actor,SkinnedMeshRenderer skin){
        var front=actor.transform.InverseTransformDirection(
            rig.GetBoneTransform(HumanBodyBones.LeftToes).position-rig.GetBoneTransform(HumanBodyBones.LeftFoot).position+
            rig.GetBoneTransform(HumanBodyBones.RightToes).position-rig.GetBoneTransform(HumanBodyBones.RightFoot).position);
        if(new Vector2(front.x,front.z).sqrMagnitude>.00001f)
            transform.localRotation=Quaternion.AngleAxis(-Mathf.Atan2(front.x,front.z)*Mathf.Rad2Deg,Vector3.up)*transform.localRotation;
        var baked=new Mesh();
        skin.BakeMesh(baked);
        float min=float.PositiveInfinity,max=float.NegativeInfinity;
        foreach(var v in baked.vertices){
            float y=actor.transform.InverseTransformPoint(skin.transform.TransformPoint(v)).y;
            min=Mathf.Min(min,y);max=Mathf.Max(max,y);
        }
        Destroy(baked);
        if(!(max-min>.01f))return false;
        float scale=actor.motor.height/(max-min);
        transform.localScale*=scale;
        transform.localPosition-=Vector3.up*min*scale;
        return true;
    }

    void AddTeamPatches(Operator actor,Morro map){
        string color=actor.team==0?"55B9EF":"F36849";
        var chest=rig.GetBoneTransform(HumanBodyBones.Chest);
        if(!chest)return;
        var patch=map.Part(actor.transform,new Vector3(0,1.36f,-.28f),new Vector3(.135f,.035f,.025f),color);
        patch.name="Faixa da equipe";
        patch.SetParent(chest,true);
        var front=map.Part(actor.transform,new Vector3(0,1.37f,.205f),new Vector3(.115f,.03f,.027f),color);
        front.name="Faixa frontal da equipe";
        front.SetParent(chest,true);
    }

    void UpdateWeapon(){
        if(shownSlot==owner.slot)return;
        if(shownSlot>=0)weapons[shownSlot].SetActive(false);
        shownSlot=owner.slot;
        if(!weapons[shownSlot])weapons[shownSlot]=BuildWeapon(palette,prop,shownSlot).gameObject;
        weapons[shownSlot].SetActive(true);
    }

    CrouchPose crouchPose;

    public void Pose(float lookPitch,bool ads,float speed,float dt){
        UpdateWeapon();
        pitch=lookPitch;aiming=ads;kick=Mathf.MoveTowards(kick,0f,dt*5f);
        rig.SetFloat("Speed",speed);rig.SetBool("IsCrouching",owner.low);
        crouchPose?.Update(owner.low,owner.motor.isGrounded,owner.motor.velocity,dt);
    }
    public void Fire(){kick=1f;}
    public void ThrowPose(float elapsed){throwTime=elapsed;}

    void OnAnimatorIK(int layer){
        if(!owner)return;
        bool throwing=throwTime>=0f&&throwTime<.56f;
        prop.gameObject.SetActive(!throwing);
        if(smoke)smoke.gameObject.SetActive(throwing&&throwTime<ReleaseTime);
        var shoulder=rightShoulder.position;
        var other=leftShoulder.position;
        var axes=owner.transform;
        float angle=Mathf.Clamp(pitch,-48f,48f);
        var rotation=axes.rotation*Quaternion.Euler(angle-5f*kick+(aiming?0:7f),aiming?0:-10f,0);
        var grip=shoulder+axes.right*.04f+axes.rotation*Quaternion.Euler(angle,0,0)*new Vector3(0,aiming?-.14f:-.19f,.24f-kick*.04f);
        if(throwing){
            var ready=shoulder+axes.rotation*new Vector3(.13f,.02f,.21f);
            var wind=shoulder+axes.rotation*new Vector3(.18f,.29f,-.15f);
            var outPose=shoulder+axes.rotation*new Vector3(.12f,.16f,.43f);
            var end=shoulder+axes.rotation*new Vector3(.10f,-.24f,.24f);
            grip=throwTime<.14f?Vector3.Lerp(ready,wind,Mathf.SmoothStep(0,1,throwTime/.14f)):
                throwTime<ReleaseTime?Vector3.Lerp(wind,outPose,Mathf.SmoothStep(0,1,(throwTime-.14f)/(ReleaseTime-.14f))):
                Vector3.Lerp(outPose,end,Mathf.SmoothStep(0,1,(throwTime-ReleaseTime)/(.56f-ReleaseTime)));
        }
        grip=shoulder+Vector3.ClampMagnitude(grip-shoulder,rightReach);
        prop.SetPositionAndRotation(grip,rotation);
        leftGrip.localPosition=shownSlot==1?new Vector3(-.075f,-.02f,.05f):new Vector3(-.10f,.005f,.15f);
        var support=throwing?other+axes.rotation*new Vector3(-.07f,-.23f,.16f):leftGrip.position;
        support=other+Vector3.ClampMagnitude(support-other,leftReach);
        SetHand(AvatarIKGoal.RightHand,AvatarIKHint.RightElbow,grip,rotation*Quaternion.Euler(0,0,-48f)*rightRest,shoulder+axes.rotation*new Vector3(.21f,-.29f,-.05f));
        SetHand(AvatarIKGoal.LeftHand,AvatarIKHint.LeftElbow,support,rotation*Quaternion.Euler(0,0,48f)*leftRest,other+axes.rotation*new Vector3(-.24f,-.30f,.04f));
    }

    void LateUpdate(){
        if(!owner)return;
        // O Animator e o IK das mãos já rodaram. A arma acompanha o mesmo ajuste do quadril.
        if(crouchPose!=null)prop.position+=crouchPose.Apply();
        if(!smoke||!smoke.gameObject.activeSelf)return;
        var hand=rig.GetBoneTransform(HumanBodyBones.RightHand);
        smoke.SetPositionAndRotation(Vector3.Lerp(hand.position,prop.position,.4f)+owner.transform.forward*.045f,owner.transform.rotation);
    }

    void SetHand(AvatarIKGoal hand,AvatarIKHint elbow,Vector3 position,Quaternion rotation,Vector3 hint){
        rig.SetIKPositionWeight(hand,1);rig.SetIKRotationWeight(hand,.8f);
        rig.SetIKPosition(hand,position);rig.SetIKRotation(hand,rotation);
        rig.SetIKHintPositionWeight(elbow,.75f);rig.SetIKHintPosition(elbow,hint);
    }

    static Transform BuildWeapon(Morro map,Transform parent,int slot)=>WeaponVisuals.Build(map,parent,slot);

    public static Transform BuildSmoke(Morro map,Transform parent){
        var root=new GameObject("Granada de fumaça").transform;root.SetParent(parent,false);
        map.Part(root,Vector3.zero,new(.103f,.066f,.103f),"59625D",PrimitiveType.Cylinder);
        map.Part(root,new(0,.041f,0),new(.112f,.014f,.112f),"2C3538",PrimitiveType.Cylinder);
        map.Part(root,new(0,-.051f,0),new(.111f,.014f,.111f),"2C3538",PrimitiveType.Cylinder);
        map.Part(root,new(0,.012f,0),new(.107f,.009f,.107f),"BDBCAE",PrimitiveType.Cylinder);
        map.Part(root,new(0,.077f,0),new(.057f,.026f,.057f),"D39B39",PrimitiveType.Cylinder);
        return root;
    }
}
}
