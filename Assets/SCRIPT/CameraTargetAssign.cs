using UnityEngine;
using Unity.Cinemachine;

public class AutoAssignCinemachineTarget : MonoBehaviour
{
    void Start()
    {
        CinemachineCamera cam = GetComponent<CinemachineCamera>();

        GameObject[] allObjects = GameObject.FindObjectsOfType<GameObject>();
        foreach (GameObject obj in allObjects)
        {
            if (obj.activeInHierarchy && obj.name.StartsWith("Car"))
            {
                cam.Target.TrackingTarget = obj.transform;
                return;
            }
        }
    }
}
