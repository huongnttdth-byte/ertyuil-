using UnityEngine;
namespace VelocityRush {
    public struct DriveInput {public float throttle,brake,steer;public bool drift,nitro;}
    [RequireComponent(typeof(Rigidbody),typeof(BoxCollider))]
    public class VehicleController:MonoBehaviour {
        public VehicleSpec Spec{get;private set;} public Rigidbody Body{get;private set;} public VehicleVisual Visual{get;private set;} public DriveInput Input;
        public bool EnabledToDrive; public bool Grounded{get;private set;} public bool Boosting{get;private set;} public bool Drifting{get;private set;}
        public float Nitro{get;private set;}=.6f;public float DriftScore{get;private set;} public float ComboScore{get;private set;} public float Multiplier{get;private set;}=1;public float Speed=>Body.linearVelocity.magnitude*3.6f;public float Impact{get;private set;}
        public float SignedSpeed=>Vector3.Dot(Body.linearVelocity,transform.forward);float steerSmoothed,driftGrace,lastAccel,reverseHold;float[] suspension=new float[4];int carLayer=2;
        public void Initialize(int car,int skin){Spec=GameData.Cars[car];Body=GetComponent<Rigidbody>();Body.mass=1250;Body.interpolation=RigidbodyInterpolation.Interpolate;Body.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;Body.constraints=RigidbodyConstraints.FreezeRotationX|RigidbodyConstraints.FreezeRotationZ;Body.centerOfMass=new Vector3(0,-.20f,0);Body.linearDamping=.06f;Body.angularDamping=2.1f;gameObject.layer=carLayer;
            var box=GetComponent<BoxCollider>();box.size=new Vector3(Spec.width*.91f,.62f,Spec.length*.93f);box.center=new Vector3(0,.06f,0);box.material=new PhysicsMaterial("Arcade car contact"){dynamicFriction=.18f,staticFriction=.18f,bounciness=.03f};
            Visual=VehicleFactory.Create(car,skin,transform);var audio=gameObject.AddComponent<VehicleAudio>();audio.Init(this,car);}
        void FixedUpdate(){if(Body==null)return;float dt=Time.fixedDeltaTime;Impact=Mathf.MoveTowards(Impact,0,dt*2);int contacts=0;
            for(int i=0;i<4;i++){var wp=Visual.wheelBase[i];var origin=transform.TransformPoint(new Vector3(wp.x,0,wp.z));if(Physics.Raycast(origin,-transform.up,out var hit,1.1f,~(1<<carLayer),QueryTriggerInteraction.Ignore)){contacts++;float compression=.78f-hit.distance;float damping=Vector3.Dot(Body.GetPointVelocity(origin),transform.up);float force=Mathf.Clamp(compression*32000-damping*4200,0,16000);Body.AddForceAtPosition(transform.up*force,origin);suspension[i]=Mathf.Clamp(-hit.distance+.35f,-.72f,-.18f);}else suspension[i]=-.65f;}
            Grounded=contacts>=2;var v=Body.linearVelocity;float forward=Vector3.Dot(v,transform.forward),side=Vector3.Dot(v,transform.right);float flat=new Vector2(v.x,v.z).magnitude;
            var cmd=EnabledToDrive?Input:default;steerSmoothed=Mathf.MoveTowards(steerSmoothed,cmd.steer,dt*4.5f);if(cmd.brake>.5f&&Mathf.Abs(forward)<2)reverseHold+=dt;else if(cmd.brake<.5f||forward>2)reverseHold=0;
            Boosting=EnabledToDrive&&Grounded&&cmd.nitro&&Nitro>.005f&&forward>3&&cmd.throttle>.1f;if(Boosting)Nitro=Mathf.Max(0,Nitro-dt*.27f);
            if(Grounded){float grip=Spec.grip*(cmd.drift&&flat>8?.26f:1);Body.AddForce(-transform.right*side*grip,ForceMode.Acceleration);
                float limit=Spec.topSpeed*(Boosting?1.26f:1);float drive=cmd.throttle*Spec.acceleration*Mathf.Clamp01((limit-forward)/7);if(Boosting)drive+=9*Mathf.Clamp01((limit-forward)/5);
                if(cmd.brake>0){if(forward>1.1f)drive-=Mathf.Min(forward/dt,cmd.brake*15);else if(reverseHold>.3f&&forward>-8)drive-=cmd.brake*5;}
                if(!EnabledToDrive)drive=-forward*3;lastAccel=drive;Body.AddForce(transform.forward*drive,ForceMode.Acceleration);
                float turn=steerSmoothed*Spec.steering*Mathf.Clamp01(flat/4)*Mathf.Lerp(1,.49f,Mathf.Clamp01(flat/Spec.topSpeed));if(cmd.drift&&flat>8)turn*=1.3f;if(forward<-.4f)turn=-turn;
                var ang=Body.angularVelocity;ang.y=Mathf.Lerp(ang.y,turn*Mathf.Deg2Rad,dt*6);Body.angularVelocity=ang;
                Body.AddForce(-transform.forward*forward*(cmd.throttle>.05f?.06f:.30f),ForceMode.Acceleration);
            }
            var planar=new Vector3(Body.linearVelocity.x,0,Body.linearVelocity.z);float cap=Spec.topSpeed*1.32f;if(planar.magnitude>cap){planar=planar.normalized*cap;Body.linearVelocity=new Vector3(planar.x,Body.linearVelocity.y,planar.z);}
            float angle=Mathf.Atan2(Mathf.Abs(side),Mathf.Max(1,Mathf.Abs(forward)))*Mathf.Rad2Deg;Drifting=EnabledToDrive&&Grounded&&cmd.drift&&forward>7&&angle>9&&angle<72&&Impact<.65f;
            if(Drifting){driftGrace=.7f;Multiplier=Mathf.Min(5,Multiplier+dt*.35f);ComboScore+=dt*angle*flat*.18f*Multiplier;Nitro=Mathf.Clamp01(Nitro+dt*.10f);}else if(ComboScore>0){driftGrace-=dt;if(driftGrace<=0)BankCombo();}
            if(EnabledToDrive&&!Boosting&&forward>15&&Grounded)Nitro=Mathf.Clamp01(Nitro+dt*.012f);
        }
        public void BankCombo(){DriftScore+=ComboScore;ComboScore=0;Multiplier=1;driftGrace=0;}
        void Update(){if(Body!=null)Visual.Animate(SignedSpeed,steerSmoothed,Vector3.Dot(Body.linearVelocity,transform.right),lastAccel,Drifting,Boosting,suspension);}
        void OnCollisionEnter(Collision c){float hit=c.relativeVelocity.magnitude;if(hit>4){Impact=Mathf.Clamp01(hit/18);if(hit>11){ComboScore=0;Multiplier=1;driftGrace=0;var vel=Body.linearVelocity;Body.linearVelocity=new Vector3(vel.x*.74f,vel.y,vel.z*.74f);}GetComponent<VehicleAudio>()?.Crash(Impact);}}
        public void ResetTo(Vector3 pos,Quaternion rot){Body.position=pos;Body.rotation=rot;Body.linearVelocity=Vector3.zero;Body.angularVelocity=Vector3.zero;ComboScore=0;Multiplier=1;Input=default;steerSmoothed=0;}
    }
}
