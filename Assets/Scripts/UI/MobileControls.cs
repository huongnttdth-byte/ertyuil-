using UnityEngine;
namespace VelocityRush {
    // A responsive landscape touch surface, independent of the vehicle physics.
    public sealed class MobileControls : MonoBehaviour {
        HoldButton left,right,gas,brake,drift,nitro;
        HoldButton[] buttons; RectTransform area; bool enabledForRace=true;
        float lastWidth=-1,lastHeight=-1;
        public void Setup(){
            area=(RectTransform)transform;
            var p=SaveManager.Data;float X(float x)=>p.mirrorControls?1-x:x;
            var steering=new Color(.08f,.22f,.34f);var throttle=new Color(.02f,.40f,.26f);
            left=Ui.Hold(area,"LEFT",X(.075f),.12f,150,132,steering);
            right=Ui.Hold(area,"RIGHT",X(.205f),.12f,150,132,steering);
            // Mirroring swaps sides, but steering directions stay natural within the cluster.
            if(p.mirrorControls){left.GetComponent<RectTransform>().anchorMin=left.GetComponent<RectTransform>().anchorMax=new Vector2(.795f,.12f);right.GetComponent<RectTransform>().anchorMin=right.GetComponent<RectTransform>().anchorMax=new Vector2(.925f,.12f);}
            drift=Ui.Hold(area,"DRIFT",X(.14f),.30f,190,88,new Color(.36f,.17f,.48f));
            brake=Ui.Hold(area,"BRAKE",X(.765f),.12f,150,132,new Color(.54f,.15f,.18f));
            gas=Ui.Hold(area,"GAS",X(.905f),.12f,170,132,throttle);
            nitro=Ui.Hold(area,"NITRO",X(.835f),.30f,190,88,new Color(.03f,.35f,.62f));
            buttons=new[]{left,right,gas,brake,drift,nitro};
            if(p.autoThrottle)Ui.Text(area,"AUTO GAS ON",.5f,.18f,340,32,20,Ui.Accent);
            Resize();
        }
        void LateUpdate()=>Resize();
        void Resize(){if(area==null||buttons==null)return;var r=area.rect;if(r.width<=0||r.height<=0)return;if(r.width==lastWidth&&r.height==lastHeight)return;lastWidth=r.width;lastHeight=r.height;
            // Scale relative to available safe area; prevents overlapping adjacent buttons on narrow screens.
            float scale=Mathf.Min(r.width/1600f,r.height/900f)*SaveManager.Data.controlScale;
            foreach(var b in buttons)b.transform.localScale=Vector3.one*scale;
        }
        public DriveInput Read()=>enabledForRace&&buttons!=null?Compose(left.Held,right.Held,gas.Held,brake.Held,drift.Held,nitro.Held,SaveManager.Data.autoThrottle):default;
        public static DriveInput Compose(bool left,bool right,bool gas,bool brake,bool drift,bool nitro,bool autoGas){
            return new DriveInput{steer=(right?1:0)-(left?1:0),throttle=!brake&&(gas||autoGas)?1:0,brake=brake?1:0,drift=drift,nitro=nitro};
        }
        public void ReleaseAll(){if(buttons!=null)foreach(var b in buttons)b.Release();}
        public void SetRaceEnabled(bool value){ReleaseAll();enabledForRace=value;gameObject.SetActive(value);}
        void OnDisable()=>ReleaseAll();
        void OnApplicationPause(bool paused){if(paused)ReleaseAll();}
        void OnApplicationFocus(bool focused){if(!focused)ReleaseAll();}
    }
}
