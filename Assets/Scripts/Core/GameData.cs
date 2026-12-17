using System;
using UnityEngine;
namespace VelocityRush {
    public enum RaceMode { Practice, QuickRace, TimeTrial, DriftChallenge }
    [Serializable] public class VehicleSpec {
        public string name; public float topSpeed, acceleration, grip, steering, width, length, height; public int cost; public Color color;
        public VehicleSpec(string n,float speed,float acc,float g,float steer,float w,float l,float h,int price,Color c) {name=n;topSpeed=speed;acceleration=acc;grip=g;steering=steer;width=w;length=l;height=h;cost=price;color=c;}
    }
    public static class GameData {
        static VehicleSpec[] cached;
        public static VehicleSpec[] Cars {get {if(cached==null){var catalog=Resources.Load<VehicleCatalog>("Data/VehicleCatalog");cached=catalog!=null&&catalog.vehicles!=null&&catalog.vehicles.Length==3?catalog.vehicles:Defaults;}return cached;}}
        static readonly VehicleSpec[] Defaults = {
            new VehicleSpec("Street Starter",49,10.5f,5.2f,105,1.85f,4.05f,1.10f,0,new Color(.07f,.78f,.95f)),
            new VehicleSpec("Neon Runner",54,11.7f,4.7f,112,1.95f,4.45f,.88f,600,new Color(.89f,.12f,.48f)),
            new VehicleSpec("Apex GT",57,10.9f,6.1f,94,2.04f,4.72f,.95f,1000,new Color(1f,.66f,.12f))};
        public static readonly string[] Skins={"Factory paint","Galaxy Overdrive","Cyber Phantom"};
        public static readonly int[] SkinCosts={0,350,500};
        public static RaceMode Mode=RaceMode.Practice;
        public static int Difficulty=1;
        public static string ModeLabel(RaceMode m)=>m==RaceMode.QuickRace?"QUICK RACE":m==RaceMode.TimeTrial?"TIME TRIAL":m==RaceMode.DriftChallenge?"DRIFT CHALLENGE":"PRACTICE";
    }
}
