using System.Collections;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class StapleHitScript : MonoBehaviour
{
    [SerializeField] private float hitForce = 50f;
    [SerializeField] private float hitDmg = 10f;
    [SerializeField] private float stunTime = 1f;
    [SerializeField] private float playerHitMultiplier = 10f;

    private bool hasHit = false;
    private void OnCollisionEnter(Collision collision)
    {
        if (hasHit == true) return;

        if (collision.gameObject.layer == Layers.Players) StartCoroutine(disableInputTemporarily(collision));

        else
        {
            Rigidbody rb = collision.gameObject.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddForce(collision.GetContact(0).normal * -hitForce);
            }

            DynamicPropScript dynamicProp = collision.gameObject.GetComponent<DynamicPropScript>();
            if (dynamicProp != null)
            {
                dynamicProp.TakeDamage(hitDmg);
            }
        }

        hasHit = true;
    }

    IEnumerator disableInputTemporarily(Collision col)
    {
        SimpleMove simpleMove = col.gameObject.GetComponent<SimpleMove>();
        if (simpleMove != null)
        {
            simpleMove.enabled = false;
        }

        Rigidbody rb = col.gameObject.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddForce(col.GetContact(0).normal * (-hitForce * playerHitMultiplier));
        }

        yield return new WaitForSeconds(stunTime);
        if (simpleMove != null)
        {
            simpleMove.enabled = true;
        }
    }
}
