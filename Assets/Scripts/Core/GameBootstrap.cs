using UnityEngine;
using UnityEngine.SceneManagement;
namespace VelocityRush {
    public class GameBootstrap:MonoBehaviour {
        public enum ScreenKind { Boot, MainMenu, Garage, Race, Practice }
        public ScreenKind screen;
        void Start(){Time.timeScale=1;AudioListener.pause=false;Screen.orientation=ScreenOrientation.LandscapeLeft;Ui.ApplyQuality();switch(screen){case ScreenKind.Boot:Go("MainMenu");break;case ScreenKind.MainMenu:gameObject.AddComponent<MainMenu>().Setup();break;case ScreenKind.Garage:gameObject.AddComponent<GarageManager>().Setup();break;case ScreenKind.Practice:GameData.Mode=RaceMode.Practice;goto case ScreenKind.Race;case ScreenKind.Race:gameObject.AddComponent<RaceManager>().Setup();break;}}
        public static void Go(string scene){Time.timeScale=1;AudioListener.pause=false;SceneManager.LoadScene(scene);}
        public static void StartRace(RaceMode mode){GameData.Mode=mode;Go("Race_NeonCity");}
        public static void Retry()=>Go(SceneManager.GetActiveScene().name);
    }
    public class MainMenu:MonoBehaviour {
        public void Setup(){Art.Lights(true);var cam=Art.Camera("Menu camera");cam.transform.SetPositionAndRotation(new Vector3(6,3,-7),Quaternion.Euler(12,-42,0));var floor=Art.Mat("Show floor",new Color(.05f,.07f,.11f),.55f,.82f);Art.Part(null,"Studio floor",PrimitiveType.Cube,new Vector3(0,-.3f,0),new Vector3(40,.5f,40),floor);var v=VehicleFactory.Create(SaveManager.Data.selectedCar,SaveManager.Data.selectedSkin);v.transform.position=new Vector3(1.6f,.70f,0);v.gameObject.AddComponent<ShowcaseSpin>().visual=v;
            var root=Ui.Safe(Ui.Canvas());var panel=Ui.Image(root,"Menu panel",.23f,.50f,650,760,Ui.Panel);var t=panel.transform;Ui.Text(t,"VELOCITY\nRUSH",.5f,.77f,610,250,83,Ui.TextColor);Ui.Text(t,"S T R E E T   L E G E N D S",.5f,.55f,600,65,29,Ui.Accent);Ui.Text(t,"NEON CITY  /  ARCADE RACING",.5f,.46f,590,42,20,Ui.Muted);Ui.Button(t,"ENTER GARAGE",.5f,.32f,500,85,()=>GameBootstrap.Go("Garage"),true);Ui.Button(t,"QUICK RACE",.5f,.19f,500,70,()=>GameBootstrap.StartRace(RaceMode.QuickRace));var settings=Ui.Button(t,"SETTINGS",.5f,.075f,500,60,()=>{});settings.onClick.RemoveAllListeners();settings.onClick.AddListener(()=>{settings.interactable=false;Ui.Settings(root,()=>settings.interactable=true);});Ui.Text(root,"ALPHA 0.2  /  OFFLINE",.82f,.055f,430,40,20,Ui.Muted);}
    }
    public class ShowcaseSpin:MonoBehaviour {public VehicleVisual visual;void Update(){transform.Rotate(Vector3.up,Time.deltaTime*11);if(visual!=null)visual.Showcase();}}
}
