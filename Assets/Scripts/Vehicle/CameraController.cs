using UnityEngine;
namespace VelocityRush {
    public class CameraController:MonoBehaviour {public VehicleController Target;Camera cam;Vector3 velocity;bool ready;int view;public void Toggle(){view=(view+1)%2;}
        void LateUpdate(){if(Target==null)return;if(cam==null)cam=GetComponent<Camera>();var t=Target.transform;var anchor=t.position+Vector3.up*1.2f;var dir=t.forward;var flat=Target.Body.linearVelocity;flat.y=0;if(flat.sqrMagnitude>35&&Vector3.Dot(flat,dir)>0)dir=Vector3.Slerp(dir,flat.normalized,.23f);
            var goal=anchor-dir*(view==0?7.8f:4.9f)+Vector3.up*(view==0?3.25f:1.85f);var delta=goal-anchor;if(Physics.SphereCast(anchor,.25f,delta.normalized,out var hit,delta.magnitude,~(1<<2),QueryTriggerInteraction.Ignore))goal=anchor+delta.normalized*Mathf.Max(.7f,hit.distance-.25f);
            if(!ready){transform.position=goal;ready=true;}else transform.position=Vector3.SmoothDamp(transform.position,goal,ref velocity,.095f);var look=anchor+dir*4;var r=Quaternion.LookRotation(look-transform.position);transform.rotation=Quaternion.Slerp(transform.rotation,r,Time.deltaTime*12);if(Target.Impact>.1f)transform.position+=transform.right*Mathf.Sin(Time.time*52)*Target.Impact*.09f;cam.fieldOfView=Mathf.Lerp(cam.fieldOfView,Target.Boosting?75:63,Time.deltaTime*5);}
    }
}
