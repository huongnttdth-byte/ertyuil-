using NUnit.Framework;
namespace VelocityRush.Tests {
    public class LapTests {
        [Test] public void InitialGateDoesNotCompleteLap(){var p=new LapProgress();Assert.IsTrue(p.Accept(0,12));Assert.AreEqual(0,p.Laps);Assert.AreEqual(1,p.Next);}
        [Test] public void ShortcutCannotFinish(){var p=new LapProgress();p.Accept(0,12);Assert.IsFalse(p.Accept(0,12));Assert.IsFalse(p.Accept(8,12));Assert.AreEqual(0,p.Laps);Assert.AreEqual(1,p.Next);}
        [Test] public void CompleteTwoLapsInSequence(){var p=new LapProgress();p.Accept(0,12);for(int lap=1;lap<=2;lap++){for(int i=1;i<12;i++)Assert.IsTrue(p.Accept(i,12));Assert.IsTrue(p.Accept(0,12));Assert.AreEqual(lap,p.Laps);}}
        [Test] public void InvalidGateCountRejected(){var p=new LapProgress();Assert.IsFalse(p.Accept(0,0));Assert.IsFalse(p.Accept(-1,12));}
        [Test] public void VehicleDataHasDistinctTuning(){Assert.AreEqual(3,GameData.Cars.Length);Assert.AreNotEqual(GameData.Cars[0].topSpeed,GameData.Cars[1].topSpeed);Assert.AreNotEqual(GameData.Cars[1].length,GameData.Cars[2].length);}
    }
}
