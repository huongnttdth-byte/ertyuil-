using UnityEngine;
using System.Collections.Generic;
namespace VelocityRush {
    public class VehicleVisual : MonoBehaviour {
        public Transform shell;public Transform[] steer=new Transform[4],spin=new Transform[4];public Vector3[] wheelBase=new Vector3[4];public Renderer[] paint; public Transform[] energy; public TrailRenderer[] trails; public ParticleSystem boost;
        MaterialPropertyBlock block; int skin;Color baseColor;float rotation;
        public void Configure(int s,Color c){skin=s;baseColor=c;block=new MaterialPropertyBlock();}
        public void Animate(float speed,float steering,float lateral,float accel,bool drift,bool nitro,float[] suspension){
            rotation=Mathf.Repeat(rotation+speed/.34f*Mathf.Rad2Deg*Time.deltaTime,360);for(int i=0;i<4;i++){if(suspension!=null)steer[i].localPosition=new Vector3(wheelBase[i].x,suspension[i],wheelBase[i].z);steer[i].localRotation=Quaternion.Euler(0,i<2?steering*28:0,0);spin[i].localRotation=Quaternion.Euler(rotation,0,0);}
            shell.localRotation=Quaternion.Slerp(shell.localRotation,Quaternion.Euler(-accel*.1f,0,-Mathf.Clamp(lateral*1.5f,-7,7)),Time.deltaTime*7);
            foreach(var t in trails)t.emitting=drift;var e=boost.emission;e.enabled=nitro;if(nitro&&!boost.isPlaying)boost.Play();
            Skin(drift,nitro);
        }
        public void Showcase(){Skin(false,false);}
        void Skin(bool drift,bool nitro){if(block==null)return;float t=Time.time;Color c=baseColor;
            if(skin==1)c=Color.Lerp(new Color(.18f,.04f,.68f),new Color(.12f,.75f,1),.5f+.5f*Mathf.Sin(t*1.2f));else if(skin==2)c=Color.Lerp(new Color(.025f,.12f,.20f),new Color(.04f,.68f,.46f),.5f+.5f*Mathf.Sin(t*2));
            block.Clear();block.SetColor("_BaseColor",c);block.SetColor("_Color",c);block.SetColor("_EmissionColor",skin==0?Color.black:c*(nitro?1.8f:drift?.65f:.22f));foreach(var r in paint)r.SetPropertyBlock(block);
            for(int i=0;i<energy.Length;i++){var p=energy[i];p.gameObject.SetActive(skin!=0);if(skin!=0){var r=p.GetComponent<Renderer>();block.Clear();var glow=skin==1?Color.Lerp(Color.magenta,Color.cyan,.5f+.5f*Mathf.Sin(t*3+i*.8f)):Color.green;block.SetColor("_BaseColor",glow);block.SetColor("_Color",glow);block.SetColor("_EmissionColor",glow*(.8f+.7f*Mathf.Sin(t*4-i)));r.SetPropertyBlock(block);}}
        }
    }
    public static class VehicleFactory {
        public static VehicleVisual Create(int car,int skin,Transform parent=null){var s=GameData.Cars[car];var root=Art.Empty(parent,s.name,Vector3.zero);var v=root.AddComponent<VehicleVisual>();var shell=Art.Empty(root.transform,"Body pivot",Vector3.zero).transform;v.shell=shell;
            var paint=Art.Mat("Paint "+car,s.color,.65f,.8f,.1f);var trim=Art.Mat("Carbon",new Color(.04f,.045f,.065f),.2f,.4f);var glass=Art.Mat("Glass",new Color(.025f,.08f,.14f),.7f,.94f);var rubber=Art.Mat("Rubber",new Color(.025f,.028f,.032f),0,.2f);var rim=Art.Mat("Alloy",new Color(.54f,.62f,.75f),.8f,.6f);var lamp=Art.Mat("Headlamp",new Color(.75f,.93f,1),.2f,.5f,2.5f);var red=Art.Mat("Tail lamp",new Color(1,.035f,.14f),.1f,.4f,2.5f);var neon=Art.Mat("Energy",Color.cyan,.2f,.6f,2);
            float w=s.width,l=s.length,h=s.height;var panels=new List<Renderer>();
            void Box(string n,Vector3 p,Vector3 size,Material m,float tilt=0){var o=Art.Part(shell,n,PrimitiveType.Cube,p,size,m);o.transform.localRotation=Quaternion.Euler(tilt,0,0);if(m==paint)panels.Add(o.GetComponent<Renderer>());}
            Box("Main body",new Vector3(0,.01f,0),new Vector3(w,.47f,l*.88f),paint);Box("Hood",new Vector3(0,.23f,l*.30f),new Vector3(w*.94f,.22f,l*.30f),paint,car==1?-9:-3);
            Box("Rear deck",new Vector3(0,.21f,-l*.34f),new Vector3(w*.94f,.22f,l*.23f),paint,6);
            Box("Cabin",new Vector3(0,h*.43f,-l*.055f),new Vector3(w*.77f,h*.49f,l*(car==0?.42f:.34f)),glass);
            Box("Roof",new Vector3(0,h*.70f,-l*.055f),new Vector3(w*.73f,.10f,l*.26f),paint);
            Box("Front windshield",new Vector3(0,h*.37f,l*.115f),new Vector3(w*.72f,.08f,l*.20f),glass,car==0?-32:-24);
            Box("Rear window",new Vector3(0,h*.37f,-l*.24f),new Vector3(w*.7f,.08f,l*.16f),glass,30);
            Box("Splitter",new Vector3(0,-.17f,l*.46f),new Vector3(w*1.04f,.10f,.32f),trim);Box("Rear diffuser",new Vector3(0,-.13f,-l*.46f),new Vector3(w*.97f,.15f,.30f),trim);
            for(int side=-1;side<=1;side+=2){Box("Door",new Vector3(side*w*.48f,.12f,-l*.05f),new Vector3(.11f,.33f,l*.42f),paint);Box("Mirror",new Vector3(side*w*.53f,.42f,l*.12f),new Vector3(.23f,.13f,.25f),trim);Box("Head light",new Vector3(side*w*.31f,.17f,l*.445f),new Vector3(w*.31f,.12f,.11f),lamp);Box("Tail light",new Vector3(side*w*.31f,.18f,-l*.45f),new Vector3(w*.30f,.13f,.10f),red);Box("Side skirt",new Vector3(side*w*.47f,-.20f,0),new Vector3(.15f,.11f,l*.61f),trim);if(car>0)Box("Wing stand",new Vector3(side*w*.29f,.47f,-l*.40f),new Vector3(.12f,.43f,.13f),trim);}
            if(car>0)Box("Rear wing",new Vector3(0,.70f,-l*.41f),new Vector3(w*(car==2?1.09f:.89f),.11f,.36f),paint,car==2?10:0);
            v.paint=panels.ToArray();v.energy=new Transform[8];for(int i=0;i<8;i++){int side=i<4?-1:1;v.energy[i]=Art.Part(shell,"Animated energy strip "+i,PrimitiveType.Cube,new Vector3(side*w*.505f,.13f,-l*.28f+(i%4)*l*.18f),new Vector3(.045f,.047f,l*.13f),neon).transform;}
            v.trails=new TrailRenderer[2];for(int i=0;i<4;i++){var p=new Vector3((i%2==0?-1:1)*w*.48f,-.38f,(i<2?1:-1)*l*.32f);v.wheelBase[i]=p;v.steer[i]=Art.Empty(root.transform,"Wheel steering "+i,p).transform;v.spin[i]=Art.Empty(v.steer[i],"Wheel rotation",Vector3.zero).transform;
                var tire=Art.Part(v.spin[i],"Tire",PrimitiveType.Cylinder,Vector3.zero,new Vector3(.70f,.14f,.70f),rubber);tire.transform.localRotation=Quaternion.Euler(0,0,90);var hub=Art.Part(v.spin[i],"Rim",PrimitiveType.Cylinder,new Vector3(i%2==0?-.13f:.13f,0,0),new Vector3(.44f,.035f,.44f),rim);hub.transform.localRotation=tire.transform.localRotation;
                for(int k=0;k<5;k++){var spoke=Art.Part(v.spin[i],"Rim spoke",PrimitiveType.Cube,new Vector3(i%2==0?-.17f:.17f,0,0),new Vector3(.035f,.39f,.04f),trim);spoke.transform.localRotation=Quaternion.Euler(k*36,0,0);}
                if(i>=2){var tr=Art.Empty(root.transform,"Tire trail",new Vector3(p.x,-.71f,p.z)).AddComponent<TrailRenderer>();tr.time=1.7f;tr.startWidth=.23f;tr.endWidth=.12f;tr.material=Art.Mat("Skid trail",new Color(.045f,.055f,.07f));tr.emitting=false;v.trails[i-2]=tr;}}
            var jet=Art.Empty(root.transform,"Nitro emitter",new Vector3(0,-.05f,-l*.49f));jet.transform.localRotation=Quaternion.Euler(0,180,0);var ps=jet.AddComponent<ParticleSystem>();var main=ps.main;main.loop=true;main.playOnAwake=false;main.startLifetime=.32f;main.startSpeed=8;main.startSize=.21f;main.startColor=skin==1?new Color(.8f,.2f,1):Color.cyan;main.maxParticles=65;main.simulationSpace=ParticleSystemSimulationSpace.World;var em=ps.emission;em.rateOverTime=60;em.enabled=false;var shape=ps.shape;shape.shapeType=ParticleSystemShapeType.Cone;shape.angle=12;shape.radius=.23f;ps.GetComponent<ParticleSystemRenderer>().material=Art.Mat("Nitro particle",Color.cyan,0,.2f,2);ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);v.boost=ps;v.Configure(skin,s.color);v.Showcase();return v;
        }
    }
}
