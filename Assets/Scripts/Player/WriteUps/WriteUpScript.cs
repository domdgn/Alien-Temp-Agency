using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class WriteUpScript : MonoBehaviour
{
    public int numWriteUps = 0;
    public int maxWriteUps = 3;
    public event Action<int> OnWrittenUp;
    public event Action OnResetWriteUps;
    private void Awake()
    {
        ResetWriteUps();
    }
    public void ResetWriteUps()
    {
        numWriteUps = 0;
        OnResetWriteUps?.Invoke();
    }
    public void TriggerWriteUp()
    {
        if (numWriteUps >= maxWriteUps)
        {
            return;
        }

        OnWrittenUp?.Invoke(numWriteUps);
        numWriteUps++;

        Debug.Log($"[WriteUpScript] Player '{gameObject.name}' now has {numWriteUps}/{maxWriteUps} write-ups.");

        if (numWriteUps >= maxWriteUps)
        {
            Debug.Log($"[WriteUpScript] Player '{gameObject.name}' reached max write-ups! Triggering fire event...");
            WriteUpFireTrigger();
        }
    }


    private void WriteUpFireTrigger()
    {
        CompanyEvents.OnFireEmployee?.Invoke(GetComponent<PlayerInput>());
    }
}
