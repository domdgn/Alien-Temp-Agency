using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSit : MonoBehaviour
{
    private SitSlot sitSlot;
    private SimpleMove movementScript;

    [SerializeField] LayerMask interactablesLayer;
    [SerializeField] Transform originTransformPoint;
    [SerializeField] float radius;

    private ChairSit currentObj;
    private ChairSit lastObj;

    private bool isSitting = false;
    private PlayerAnimPlayer playerAnimPlayer;
    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerAnimPlayer = GetComponent<PlayerAnimPlayer>();
        movementScript = GetComponent<SimpleMove>();
    }

    public void AttemptSit()
    {
        //Debug.Log($"{isSitting}");

        if (!isSitting)
        {
            sitSlot = null;
            FindSeat(currentObj);

            if (sitSlot != null)
            {
                lastObj = currentObj;

                isSitting = true;

                rb.isKinematic = true;

                Collider collider = GetComponent<Collider>();
                collider.enabled = false;

                movementScript.movementEnabled = false;
                transform.SetParent(sitSlot.sitPos);

                DynamicPropScript prop = lastObj.gameObject.GetComponent<DynamicPropScript>();
                if (prop != null)
                {
                    prop.breakable = false;
                }

                sitSlot.taken = true;

                playerAnimPlayer.SetIsSitting(isSitting);
            }
        }
        else
        {
            isSitting = false;
            rb.isKinematic = false;

            sitSlot.taken = false;

            Collider collider = GetComponent<Collider>();
            collider.enabled = true;

            movementScript.movementEnabled = true;
            transform.SetParent(null);

            DynamicPropScript prop = lastObj.gameObject.GetComponent<DynamicPropScript>();
            if (prop != null)
            {
                prop.breakable = true;
            }

            playerAnimPlayer.SetIsSitting(isSitting);

            sitSlot = null;

            currentObj = null;
        }
    }

    private void LateUpdate()
    {
        if (!isSitting) { return; }

        transform.position = sitSlot.sitPos.position;
        transform.rotation = sitSlot.sitPos.rotation;
    }

    void FindSeat(ChairSit target)
    {
        if (target == null) return;

        List<SitSlot> notTakenSlots = new List<SitSlot>();

        foreach (var slot in target.sitSlots)
        {
            if (slot != null && !slot.taken)
            {
                notTakenSlots.Add(slot);
            }
        }

        if (notTakenSlots.Count > 0)
        {
            int randIndex = Random.Range(0, notTakenSlots.Count);
            sitSlot = notTakenSlots[randIndex];
        }
        else
        {
            sitSlot = null;
        }
    }

    private void FixedUpdate()
    {
        FindFirstInteractable();
    }

    public void OnSitBtn(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;
        AttemptSit();
    }

    private void FindFirstInteractable()
    {
        Collider[] hits = Physics.OverlapSphere(originTransformPoint.position, radius, interactablesLayer);
        currentObj = null;

        foreach (Collider hit in hits)
        {
            if (hit.TryGetComponent(out ChairSit interactable))
            {
                currentObj = interactable;
                break;
            }
        }
    }

    public void ForceUnsit()
    {
        if(isSitting)
        {
            AttemptSit();
        }
    }
}
