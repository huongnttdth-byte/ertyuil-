using UnityEngine;
namespace VelocityRush {
    public class VehicleAudio:MonoBehaviour {
        VehicleController car;AudioSource engine,skid,fx;AudioClip crash,boost;bool prevBoost;public void Init(VehicleController v,int index){car=v;engine=Source("engine",true);engine.pitch=.72f+index*.09f;engine.volume=.25f;engine.Play();skid=Source("drift",true);skid.volume=0;skid.Play();fx=Source(null,false);crash=Resources.Load<AudioClip>("Audio/crash");boost=Resources.Load<AudioClip>("Audio/nitro");}
        AudioSource Source(string clip,bool loop){var a=gameObject.AddComponent<AudioSource>();a.clip=clip==null?null:Resources.Load<AudioClip>("Audio/"+clip);a.loop=loop;a.playOnAwake=false;a.spatialBlend=.9f;a.minDistance=5;a.maxDistance=55;a.rolloffMode=AudioRolloffMode.Linear;return a;}
        void Update(){if(car==null)return;engine.pitch=Mathf.Lerp(engine.pitch,.62f+Mathf.Abs(car.SignedSpeed)/car.Spec.topSpeed*1.8f+(car.Boosting?.25f:0),Time.deltaTime*7);engine.volume=car.EnabledToDrive?.30f:.12f;skid.volume=Mathf.MoveTowards(skid.volume,car.Drifting?.26f:0,Time.deltaTime*3);if(car.Boosting&&!prevBoost&&boost!=null)fx.PlayOneShot(boost,.6f);prevBoost=car.Boosting;}
        public void Crash(float strength){if(crash!=null)fx.PlayOneShot(crash,strength*.65f);}
    }
}
