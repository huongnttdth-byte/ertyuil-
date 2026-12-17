using System.Collections.Generic;
using UnityEngine;
namespace VelocityRush {
    public class RaceManager:MonoBehaviour {
        class Entry {public VehicleController car;public LapProgress progress=new LapProgress();public int finish;}
        public static RaceManager Active{get;private set;}public TrackManager Track{get;private set;}public VehicleController Player{get;private set;}public CameraController Camera{get;private set;}readonly List<Entry> entries=new List<Entry>();RaceHud hud;float countdown=3,elapsed;bool paused,finished;int finishers;int laps;float playerStuck;
        public void Setup(){Active=this;Art.Lights(false);Track=new GameObject("Neon City circuit").AddComponent<TrackManager>();Track.Build();laps=GameData.Mode==RaceMode.QuickRace?2:1;var p=SaveManager.Data;Player=Spawn(p.selectedCar,p.selectedSkin,0);if(GameData.Mode==RaceMode.QuickRace)for(int i=1;i<4;i++){var ai=Spawn(i%GameData.Cars.Length,0,i);ai.gameObject.AddComponent<AIController>().Init(ai,Track,GameData.Difficulty,i);}
            Camera=Art.Camera("Chase camera").gameObject.AddComponent<CameraController>();Camera.Target=Player;hud=new RaceHud(this);}
        VehicleController Spawn(int car,int skin,int slot){int index=Track.Count-4-(slot/2)*2;float lane=slot%2==0?-2.6f:2.6f;var o=new GameObject(slot==0?"Player":"Rival "+slot);o.transform.SetPositionAndRotation(Track.At(index)+Track.Right(index)*lane+Vector3.up*.77f,Quaternion.LookRotation(Track.Forward(index)));var v=o.AddComponent<VehicleController>();v.Initialize(car,skin);entries.Add(new Entry{car=v});return v;}
        void Update(){if(hud==null)return;var input=hud.Input();if(paused||finished)return;if(countdown>0){countdown-=Time.deltaTime;if(countdown<=0){countdown=0;foreach(var e in entries)e.car.EnabledToDrive=true;Beep("checkpoint");}}else{elapsed+=Time.deltaTime;Player.Input=input;if(Player.transform.position.y<-5)Recover(Player);if(Player.Speed<2&&input.throttle>.5f)playerStuck+=Time.deltaTime;else playerStuck=0;if(playerStuck>5){Recover(Player);playerStuck=0;}}
            var p=entries[0].progress;hud.Draw(elapsed,p.Laps,laps,Rank(),entries.Count,p.Next,countdown);}
        int Rank(){var p=entries[0];if(p.finish>0)return p.finish;int rank=1;float dist=Distance(p);foreach(var e in entries){if(e==p)continue;if(e.finish>0||e.progress.Passed>p.progress.Passed||(e.progress.Passed==p.progress.Passed&&Distance(e)<dist))rank++;}return rank;}
        float Distance(Entry e)=>(e.car.transform.position-Track.GatePosition(e.progress.Next)).sqrMagnitude;
        public void Pass(VehicleController car,int gate){if(countdown>0||finished||paused)return;var e=entries.Find(x=>x.car==car);if(e==null||e.finish>0||!e.progress.Accept(gate,TrackManager.GateCount))return;if(car==Player)Beep("checkpoint");if(e.progress.Laps>=laps){e.finish=++finishers;car.EnabledToDrive=false;if(car==Player){finished=true;Player.BankCombo();foreach(var other in entries)other.car.EnabledToDrive=false;int reward=SaveManager.Record(GameData.Mode,elapsed,Player.DriftScore,e.finish);Beep("finish");hud.Results(elapsed,Player.DriftScore,e.finish,entries.Count,reward);}}}
        public void Recover(VehicleController car){if(car==null||finished||paused||countdown>0)return;var e=entries.Find(x=>x.car==car);if(e==null||e.finish>0)return;int i=e.progress.Started?Track.GateIndex((e.progress.Next+TrackManager.GateCount-1)%TrackManager.GateCount)+2:Track.Count-4;car.ResetTo(Track.At(i)+Vector3.up*.77f,Quaternion.LookRotation(Track.Forward(i)));if(car==Player)elapsed+=3;}
        public void TogglePause(){if(finished)return;paused=!paused;Player.Input=default;Time.timeScale=paused?0:1;AudioListener.pause=paused;hud.Pause(paused);}
        void Beep(string name){var clip=Resources.Load<AudioClip>("Audio/"+name);if(clip!=null&&Camera!=null)AudioSource.PlayClipAtPoint(clip,Camera.transform.position,.6f);}
        void SuspendInputs(){if(hud==null||Player==null)return;hud.ReleaseControls();Player.Input=default;if(!paused&&!finished)TogglePause();}
        void OnApplicationPause(bool value){if(value)SuspendInputs();}
        void OnApplicationFocus(bool focused){if(!focused&&Application.isMobilePlatform)SuspendInputs();}
        void OnDestroy(){if(Active==this)Active=null;Time.timeScale=1;AudioListener.pause=false;}
    }
}
