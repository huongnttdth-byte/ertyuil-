using System;
using System.IO;
using UnityEngine;
namespace VelocityRush {
    [Serializable] public class Profile {
        public int credits=500, selectedCar=0, selectedSkin=0, cars=1, skins=1, races=0, wins=0, quality=1;
        public bool mirrorControls=false, autoThrottle=false;
        public float bestTime=0, bestDrift=0, volume=.7f, controlScale=1, controlOpacity=.85f;
    }
    public static class SaveManager {
        static Profile profile;
        static string PathName=>Path.Combine(Application.persistentDataPath,"velocity-profile-v1.json");
        public static Profile Data {get {if(profile==null) Load();return profile;}}
        static void Load() {
            profile=new Profile();
            try { if(File.Exists(PathName)) profile=JsonUtility.FromJson<Profile>(File.ReadAllText(PathName))??new Profile(); }
            catch(Exception e){Debug.LogWarning("Profile read: "+e.Message);}
            profile.credits=Mathf.Max(0,profile.credits); profile.cars|=1;profile.skins|=1;
            profile.selectedCar=Mathf.Clamp(profile.selectedCar,0,GameData.Cars.Length-1);profile.selectedSkin=Mathf.Clamp(profile.selectedSkin,0,GameData.Skins.Length-1);
            if(!OwnCar(profile.selectedCar))profile.selectedCar=0;if(!OwnSkin(profile.selectedSkin))profile.selectedSkin=0;
            profile.volume=Mathf.Clamp01(profile.volume);profile.controlScale=Mathf.Clamp(profile.controlScale,.8f,1.2f);profile.controlOpacity=Mathf.Clamp(profile.controlOpacity,.35f,1);profile.quality=Mathf.Clamp(profile.quality,0,3);
        }
        public static bool OwnCar(int i)=>(profile.cars&(1<<i))!=0;
        public static bool OwnSkin(int i)=>(profile.skins&(1<<i))!=0;
        public static bool EquipCar(int i){var p=Data;if(!OwnCar(i)){if(p.credits<GameData.Cars[i].cost)return false;p.credits-=GameData.Cars[i].cost;p.cars|=1<<i;}p.selectedCar=i;Save();return true;}
        public static bool EquipSkin(int i){var p=Data;if(!OwnSkin(i)){if(p.credits<GameData.SkinCosts[i])return false;p.credits-=GameData.SkinCosts[i];p.skins|=1<<i;}p.selectedSkin=i;Save();return true;}
        public static int Record(RaceMode mode,float time,float drift,int rank){var p=Data;int reward=mode==RaceMode.Practice?0:150+Mathf.Clamp(Mathf.FloorToInt(drift/80),0,250)+(mode==RaceMode.QuickRace&&rank==1?200:0);if(mode!=RaceMode.Practice){p.races++;if(mode==RaceMode.QuickRace&&rank==1)p.wins++;p.credits+=reward;if(mode==RaceMode.TimeTrial&&(p.bestTime<=0||time<p.bestTime))p.bestTime=time;p.bestDrift=Mathf.Max(p.bestDrift,drift);Save();}return reward;}
        public static void Save(){try{var tmp=PathName+".tmp";File.WriteAllText(tmp,JsonUtility.ToJson(Data,true));File.Copy(tmp,PathName,true);File.Delete(tmp);}catch(Exception e){Debug.LogWarning("Profile write: "+e.Message);}}
    }
}
