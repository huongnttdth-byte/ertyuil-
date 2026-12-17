using UnityEngine;
namespace VelocityRush {
    public class Checkpoint:MonoBehaviour {public int Index;void OnTriggerEnter(Collider other){var car=other.attachedRigidbody?other.attachedRigidbody.GetComponent<VehicleController>():null;if(car!=null&&Vector3.Dot(car.Body.linearVelocity,transform.forward)>1)RaceManager.Active?.Pass(car,Index);}}
    public sealed class LapProgress {public int Next{get;private set;}public int Laps{get;private set;}public int Passed{get;private set;}public bool Started{get;private set;} public bool Accept(int gate,int count){if(count<2||gate!=Next)return false;if(gate==0){if(Started)Laps++;else Started=true;}Passed++;Next=(Next+1)%count;return true;}}
}
