using UnityEngine;
using UnityEngine.InputSystem;

public class ButtonInteract : MonoBehaviour
{
    private IInteractable currentObj;
    private IInteractable lastObj;

    [SerializeField] LayerMask interactablesLayer;
    [SerializeField] Transform originTransformPoint;
    [SerializeField] float radius;

    private void FixedUpdate()
    {
        FindFirstInteractable();
    }

    public void OnInteractBtn(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed || currentObj == null) return;
        currentObj.OnInteract();
    }

    private void FindFirstInteractable()
    {
        Collider[] hits = Physics.OverlapSphere(originTransformPoint.position, radius, interactablesLayer);
        currentObj = null;

        foreach (Collider hit in hits)
        {
            if (hit.TryGetComponent(out IInteractable interactable))
            {
                currentObj = interactable;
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
}
