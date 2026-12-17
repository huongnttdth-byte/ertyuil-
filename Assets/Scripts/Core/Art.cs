using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
namespace VelocityRush {
    public static class Art {
        static readonly Dictionary<string,Material> cache=new Dictionary<string,Material>();
        public static Material Mat(string name,Color c,float metallic=0,float smooth=.3f,float glow=0){
            if(cache.TryGetValue(name,out var existing)&&existing!=null)return existing;
            bool urp=GraphicsSettings.currentRenderPipeline!=null;
            var template=Resources.Load<Material>(urp?"Data/URP_Lit":"Data/Builtin_Lit");
            var m=template!=null?new Material(template):new Material(Shader.Find(urp?"Universal Render Pipeline/Lit":"Standard"));m.name=name;m.color=c;
            if(m.HasProperty("_Metallic"))m.SetFloat("_Metallic",metallic);if(m.HasProperty("_Smoothness"))m.SetFloat("_Smoothness",smooth);if(m.HasProperty("_Glossiness"))m.SetFloat("_Glossiness",smooth);
            if(glow>0){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",c*glow);}cache[name]=m;return m;
        }
        public static GameObject Part(Transform parent,string name,PrimitiveType type,Vector3 pos,Vector3 scale,Material mat,bool collider=false){
            var o=GameObject.CreatePrimitive(type);o.name=name;o.transform.SetParent(parent,false);o.transform.localPosition=pos;o.transform.localScale=scale;o.GetComponent<Renderer>().sharedMaterial=mat;
            if(!collider){var co=o.GetComponent<Collider>();co.enabled=false;if(Application.isPlaying)Object.Destroy(co);else Object.DestroyImmediate(co);}return o;
        }
        public static GameObject Empty(Transform p,string n,Vector3 pos){var o=new GameObject(n);o.transform.SetParent(p,false);o.transform.localPosition=pos;return o;}
        public static void Lights(bool garage){RenderSettings.ambientLight=new Color(.42f,.47f,.62f);RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.fog=!garage;RenderSettings.fogColor=new Color(.055f,.075f,.14f);RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogDensity=.0034f;
            var sun=new GameObject("Moon key light").AddComponent<Light>();sun.type=LightType.Directional;sun.color=new Color(.72f,.82f,1);sun.intensity=1.45f;sun.transform.rotation=Quaternion.Euler(48,-35,0);sun.shadows=LightShadows.Soft;
            if(garage){var fill=new GameObject("Studio fill").AddComponent<Light>();fill.type=LightType.Directional;fill.color=new Color(1,.45f,.66f);fill.intensity=1.2f;fill.transform.rotation=Quaternion.Euler(20,150,0);}}
        public static Camera Camera(string name){var o=new GameObject(name);o.tag="MainCamera";var c=o.AddComponent<Camera>();c.clearFlags=CameraClearFlags.SolidColor;c.backgroundColor=new Color(.025f,.035f,.085f);c.farClipPlane=700;c.nearClipPlane=.15f;o.AddComponent<AudioListener>();return c;}
    }
}
