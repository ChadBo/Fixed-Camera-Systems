using Unity.Cinemachine;
using UnityEngine;

public class CamSwitch : MonoBehaviour
{
    private Collider[] triggers;

    private CinemachineCamera _cam;

    private void Awake()
    {
        _cam = GetComponent<CinemachineCamera>();
        triggers = GetComponentsInChildren<Collider>();
    }

    public void SetAllTriggers(bool enabled)
    {
        foreach(Collider _trigger in triggers)
        {
            _trigger.enabled = enabled;
        }
    }
}
