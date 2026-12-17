using UnityEngine;
namespace VelocityRush {
    public class AIController:MonoBehaviour {
        VehicleController car;TrackManager track;float lane,skill,stuck; public void Init(VehicleController v,TrackManager t,int difficulty,int slot){car=v;track=t;lane=(slot%2==0?1:-1)*1.7f;skill=difficulty==0?.64f:difficulty==2?.94f:.79f;}
        void FixedUpdate(){if(car==null||!car.EnabledToDrive)return;int i=track.Nearest(transform.position);float speed=Mathf.Max(0,car.SignedSpeed);int look=Mathf.Clamp(2+Mathf.FloorToInt(speed/12),2,6);var target=track.At(i+look)+track.Right(i+look)*lane;var local=transform.InverseTransformPoint(target);float angle=Mathf.Atan2(local.x,Mathf.Max(1,local.z))*Mathf.Rad2Deg;float curve=Vector3.Angle(track.Forward(i),track.Forward(i+look+3));float desired=car.Spec.topSpeed*skill*Mathf.Lerp(1,.36f,Mathf.Clamp01(curve/75));
            if(Physics.SphereCast(transform.position+Vector3.up*.15f,.55f,transform.forward,out var hit,Mathf.Max(6,speed*.55f),~(1<<2),QueryTriggerInteraction.Ignore)){desired=Mathf.Min(desired,12);angle+=Vector3.Dot(hit.point-transform.position,transform.right)>0?-18:18;}
            car.Input=new DriveInput{throttle=Mathf.Clamp01((desired-speed)/4),brake=Mathf.Clamp01((speed-desired)/5),steer=Mathf.Clamp(angle/38,-1,1),nitro=curve<12&&speed>20&&skill>.8f,drift=false};
            if(speed<1.5f)stuck+=Time.fixedDeltaTime;else stuck=0;if(stuck>4||transform.position.y<-4){RaceManager.Active?.Recover(car);stuck=0;}}
    }
}
