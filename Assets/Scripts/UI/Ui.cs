using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif
namespace VelocityRush {
    public static class Ui {
        public static readonly Color Panel=new Color(.035f,.055f,.105f,.94f),Accent=new Color(.10f,.82f,.98f),TextColor=new Color(.92f,.96f,1),Muted=new Color(.55f,.67f,.80f);
        static Font font;public static Canvas Canvas(){var go=new GameObject("Velocity UI",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));var c=go.GetComponent<Canvas>();c.renderMode=RenderMode.ScreenSpaceOverlay;var s=go.GetComponent<CanvasScaler>();s.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;s.referenceResolution=new Vector2(1600,900);s.screenMatchMode=CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;s.matchWidthOrHeight=.5f;var safe=Rect(go.transform,"Safe area",Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);safe.gameObject.AddComponent<SafeArea>();if(EventSystem.current==null){var es=new GameObject("Event System",typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
            var module=es.AddComponent<InputSystemUIInputModule>();
            if(module.actionsAsset==null)module.AssignDefaultActions();
            module.pointerBehavior=UIPointerBehavior.SingleMouseOrPenButMultiTouchAndTrack;
#else
            es.AddComponent<StandaloneInputModule>();
#endif
            }return c;}
        public static Transform Safe(Canvas c)=>c.transform.GetChild(0);
        public static RectTransform Rect(Transform parent,string name,Vector2 min,Vector2 max,Vector2 pos,Vector2 size){var o=new GameObject(name,typeof(RectTransform));var r=o.GetComponent<RectTransform>();r.SetParent(parent,false);r.anchorMin=min;r.anchorMax=max;r.pivot=new Vector2(.5f,.5f);r.anchoredPosition=pos;r.sizeDelta=size;return r;}
        public static RectTransform At(Transform parent,string name,float x,float y,float w,float h)=>Rect(parent,name,new Vector2(x,y),new Vector2(x,y),Vector2.zero,new Vector2(w,h));
        public static Image Image(Transform parent,string name,float x,float y,float w,float h,Color color){var r=At(parent,name,x,y,w,h);var img=r.gameObject.AddComponent<Image>();img.color=color;img.raycastTarget=false;return img;}
        public static Text Text(Transform parent,string value,float x,float y,float w,float h,int size,Color color,TextAnchor align=TextAnchor.MiddleCenter){var r=At(parent,"Label",x,y,w,h);var t=r.gameObject.AddComponent<Text>();if(font==null)font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");t.font=font;t.text=value;t.fontSize=size;t.color=color;t.alignment=align;t.raycastTarget=false;t.horizontalOverflow=HorizontalWrapMode.Wrap;t.verticalOverflow=VerticalWrapMode.Truncate;return t;}
        public static Button Button(Transform parent,string label,float x,float y,float w,float h,Action action,bool primary=false){var r=At(parent,label,x,y,w,h);var img=r.gameObject.AddComponent<Image>();img.color=primary?new Color(.05f,.48f,.65f):new Color(.10f,.15f,.24f,.97f);var b=r.gameObject.AddComponent<Button>();b.targetGraphic=img;var cb=b.colors;cb.highlightedColor=new Color(.75f,.95f,1);cb.pressedColor=new Color(.45f,.68f,.78f);b.colors=cb;b.onClick.AddListener(()=>action());Text(r,label,.5f,.5f,w-12,h-4,Mathf.RoundToInt(Mathf.Min(25,h*.36f)),TextColor);return b;}
        public static HoldButton Hold(Transform parent,string label,float x,float y,float w,float h,Color tint){
            var p=SaveManager.Data; tint.a=p.controlOpacity;
            var img=Image(parent,label,x,y,w,h,tint);img.raycastTarget=true;
            var hold=img.gameObject.AddComponent<HoldButton>();hold.Configure(img,tint);
            Text(img.transform,label,.5f,.5f,w-8,h-4,27,TextColor);return hold;
        }
        public static void Settings(Transform parent,Action close){
            var p=SaveManager.Data;var box=Image(parent,"Settings",.5f,.5f,740,710,Panel);var t=box.transform;box.raycastTarget=true;
            Text(t,"SETTINGS / CONTROLS",.5f,.92f,700,62,38,Accent);
            var labels=new[]{"LOW","MEDIUM","HIGH","ULTRA"};
            void Option(float y,string name,Func<string> value,Action less,Action more){
                var label=Text(t,name+": "+value(),.5f,y,530,48,25,TextColor);
                Button(t,"-",.09f,y,72,54,()=>{less();label.text=name+": "+value();});
                Button(t,"+",.91f,y,72,54,()=>{more();label.text=name+": "+value();});
            }
            Option(.79f,"Graphics",()=>labels[p.quality],()=>{p.quality=(p.quality+3)%4;ApplyQuality();},()=>{p.quality=(p.quality+1)%4;ApplyQuality();});
            Option(.68f,"Volume",()=>Mathf.RoundToInt(p.volume*100)+"%",()=>{p.volume=Mathf.Clamp01(p.volume-.1f);AudioListener.volume=p.volume;},()=>{p.volume=Mathf.Clamp01(p.volume+.1f);AudioListener.volume=p.volume;});
            Option(.57f,"Touch size",()=>Mathf.RoundToInt(p.controlScale*100)+"%",()=>p.controlScale=Mathf.Max(.8f,p.controlScale-.1f),()=>p.controlScale=Mathf.Min(1.2f,p.controlScale+.1f));
            Option(.46f,"Touch opacity",()=>Mathf.RoundToInt(p.controlOpacity*100)+"%",()=>p.controlOpacity=Mathf.Max(.35f,p.controlOpacity-.1f),()=>p.controlOpacity=Mathf.Min(1,p.controlOpacity+.1f));
            Button layout=null;layout=Button(t,"",.5f,.34f,570,58,()=>{p.mirrorControls=!p.mirrorControls;layout.GetComponentInChildren<Text>().text=p.mirrorControls?"STEERING: RIGHT":"STEERING: LEFT";});layout.GetComponentInChildren<Text>().text=p.mirrorControls?"STEERING: RIGHT":"STEERING: LEFT";
            Button auto=null;auto=Button(t,"",.5f,.23f,570,58,()=>{p.autoThrottle=!p.autoThrottle;auto.GetComponentInChildren<Text>().text=p.autoThrottle?"AUTO GAS: ON":"AUTO GAS: OFF";});auto.GetComponentInChildren<Text>().text=p.autoThrottle?"AUTO GAS: ON":"AUTO GAS: OFF";
            Text(t,"Auto gas releases while braking. Touch settings apply next race.",.5f,.15f,680,44,19,Muted);
            Button(t,"SAVE & CLOSE",.5f,.065f,360,58,()=>{SaveManager.Save();UnityEngine.Object.Destroy(box.gameObject);close();},true);
        }
        public static void ApplyQuality(){var p=SaveManager.Data;Application.targetFrameRate=p.quality==0?30:60;QualitySettings.vSyncCount=0;QualitySettings.shadowDistance=new[]{25f,55f,85f,120f}[p.quality];if(UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline is UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset urp){urp.shadowDistance=QualitySettings.shadowDistance;urp.renderScale=new[]{.72f,.85f,1f,1f}[p.quality];urp.msaaSampleCount=p.quality<2?1:2;}AudioListener.volume=p.volume;}
    }
    public class SafeArea:MonoBehaviour{Rect old;void Update(){var s=Screen.safeArea;if(s==old)return;old=s;var r=(RectTransform)transform;r.anchorMin=new Vector2(s.xMin/Screen.width,s.yMin/Screen.height);r.anchorMax=new Vector2(s.xMax/Screen.width,s.yMax/Screen.height);r.offsetMin=r.offsetMax=Vector2.zero;}}
    // Each control owns a distinct pointer. Other fingers cannot release it.
    public class HoldButton:MonoBehaviour,IPointerDownHandler,IPointerUpHandler,IPointerExitHandler,ICancelHandler {
        int? pointer;Image image;Color normal;
        public bool Held=>pointer.HasValue;
        public void Configure(Image target,Color tint){image=target;normal=tint;Refresh();}
        void Refresh(){if(image!=null)image.color=Held?new Color(Mathf.Min(1,normal.r+.22f),Mathf.Min(1,normal.g+.25f),Mathf.Min(1,normal.b+.25f),Mathf.Max(.85f,normal.a)):normal;}
        public void OnPointerDown(PointerEventData e){if(e.button!=PointerEventData.InputButton.Left||pointer.HasValue||!isActiveAndEnabled)return;pointer=e.pointerId;Refresh();}
        public void OnPointerUp(PointerEventData e){if(pointer==e.pointerId)Release();}
        public void OnPointerExit(PointerEventData e){if(pointer==e.pointerId)Release();}
        public void OnCancel(BaseEventData e)=>Release();
        public void Release(){pointer=null;Refresh();}
        void OnDisable()=>Release();
        void OnApplicationFocus(bool focused){if(!focused)Release();}
        void OnApplicationPause(bool paused){if(paused)Release();}
    }
}
