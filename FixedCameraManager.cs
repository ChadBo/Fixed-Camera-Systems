using Unity.Cinemachine;
using UnityEngine;

public class FixedCameraManager : MonoBehaviour
{
    public static FixedCameraManager instance;

    public CinemachineCamera currentCamera;

    public void SwitchCamera(Collider trigger)
    {
        //Enable the current camera's triggers, and lower its priority
        UpdateCamera(currentCamera, 10, true);

        //Disable the new camera's triggers, and increase its priority
        CinemachineCamera newCam = trigger.transform.parent.GetComponent<CinemachineCamera>();
        UpdateCamera(newCam, 20, false);

        currentCamera = newCam;
    }

    private void UpdateCamera(CinemachineCamera cam, int priority, bool triggerState)
    {
        cam.Priority = priority;
        CamSwitch cSwitch = cam.GetComponent<CamSwitch>();
        cSwitch.SetAllTriggers(triggerState);
    }
    private void Awake()
    {
        instance = this;
    }
}
