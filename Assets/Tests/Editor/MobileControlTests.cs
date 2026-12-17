using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
namespace VelocityRush.Tests {
    public class MobileControlTests {
        [Test] public void SimultaneousGasSteerNitro(){var cmd=MobileControls.Compose(false,true,true,false,false,true,false);Assert.AreEqual(1f,cmd.throttle);Assert.AreEqual(1f,cmd.steer);Assert.IsTrue(cmd.nitro);}
        [Test] public void BrakeOverridesAutoGas(){var cmd=MobileControls.Compose(false,false,true,true,false,true,true);Assert.AreEqual(0f,cmd.throttle);Assert.AreEqual(1f,cmd.brake);}
        [Test] public void AutoGasCanBeDisabled(){Assert.AreEqual(0f,MobileControls.Compose(false,false,false,false,false,false,false).throttle);Assert.AreEqual(1f,MobileControls.Compose(false,false,false,false,false,false,true).throttle);}
        [Test] public void OppositeSteeringCancels(){Assert.AreEqual(0f,MobileControls.Compose(true,true,true,false,true,false,false).steer);}
        [Test] public void SeparatePointersAndCancel(){
            var es=new GameObject("Test EventSystem").AddComponent<EventSystem>();var a=new GameObject("Gas").AddComponent<HoldButton>();var b=new GameObject("Steering").AddComponent<HoldButton>();
            try{var first=new PointerEventData(es){pointerId=1,button=PointerEventData.InputButton.Left};var second=new PointerEventData(es){pointerId=2,button=PointerEventData.InputButton.Left};a.OnPointerDown(first);b.OnPointerDown(second);Assert.IsTrue(a.Held&&b.Held);a.OnPointerUp(second);Assert.IsTrue(a.Held);a.OnPointerExit(first);Assert.IsFalse(a.Held);Assert.IsTrue(b.Held);b.OnCancel(new BaseEventData(es));Assert.IsFalse(b.Held);a.OnPointerDown(first);a.Release();Assert.IsFalse(a.Held);}
            finally{Object.DestroyImmediate(a.gameObject);Object.DestroyImmediate(b.gameObject);Object.DestroyImmediate(es.gameObject);}
        }
    }
}
