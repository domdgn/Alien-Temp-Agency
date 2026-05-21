using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerGrab : MonoBehaviour
{
    [SerializeField] private Transform grabTransformPoint;

    private Vector3 holdPointCollided;

    [SerializeField] private Transform holdPoint;
    [SerializeField] private LayerMask propLayer;
    [SerializeField] private float grabRadius = 1f;

    private IGrabbable currentObj;
    private IGrabbable lastObj;

    private bool isHoldingObj = false;

    private void FixedUpdate()
    {
        if (!isHoldingObj)
        {
            FindFirstGrabbable();
        }
    }

    private void FindFirstGrabbable()
    {
        Collider[] hits = Physics.OverlapSphere(grabTransformPoint.position, grabRadius, propLayer);
        currentObj = null;

        foreach (Collider hit in hits)
        {
            if (hit.TryGetComponent(out IGrabbable grabbable) && (hit.gameObject.layer == Layers.Props))
            {
                currentObj = grabbable;
                break;
            }
        }

        if (currentObj != lastObj)
        {
            lastObj?.OnUnHighlight();
            currentObj?.OnHighlight();
            lastObj = currentObj;
        }
    }
    public void OnGrabButton(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;
        if (!isHoldingObj)
        {
            currentObj?.OnGrab(grabTransformPoint);
            if (currentObj != null)
            {
                MoveToHoldPoint(currentObj);
                isHoldingObj = true;
            }
        }
        else
        {
            if (currentObj != null)
                DropHeldObj();
        }
    }

    public void OnPrimaryButton(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;
        if (!isHoldingObj) return;
        currentObj?.OnPrimary();
    }

    public void OnSecondaryButton(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;
        if (!isHoldingObj) return;
        currentObj?.OnSecondary();
    }

    private void MoveToHoldPoint(IGrabbable grabObj)
    {
        Vector3 holdOffset = grabObj.GetOffsetPosition();
        Quaternion holdRotOffset = grabObj.GetOffsetRotation();
        GameObject obj = ((MonoBehaviour)grabObj).gameObject;

        grabObj.OnUnHighlight();
        obj.transform.SetParent(holdPoint);
        obj.transform.localPosition = holdOffset;
        obj.transform.localRotation = Quaternion.identity * holdRotOffset;

        if (obj.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }
    }

    public void DropHeldObj()
    {
        if (!isHoldingObj) return;
        isHoldingObj = false;

        currentObj.OnDrop();

        GameObject obj = ((MonoBehaviour)currentObj).gameObject;
        obj.transform.SetParent(null);
        if (obj.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb.isKinematic = false;
            rb.useGravity = true;
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (grabTransformPoint == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(grabTransformPoint.position, grabRadius);
    }
#endif
}