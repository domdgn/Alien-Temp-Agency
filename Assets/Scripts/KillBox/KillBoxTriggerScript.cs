using UnityEngine;
using UnityEngine.InputSystem;

public class KillBoxTriggerScript : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        PlayerInput pi = other.GetComponent<PlayerInput>();
        if (pi != null)
        {
            CompanyEvents.OnFireEmployee(pi);
        }

        else
        {
            DynamicPropScript dynamicPropScript = other.GetComponent<DynamicPropScript>();
            {
                if (dynamicPropScript != null && dynamicPropScript.breakable)
                {
                    dynamicPropScript.OnDeath();
                }
                else
                {
                    Destroy(other.gameObject);
                }
            }
        }
    }
}
