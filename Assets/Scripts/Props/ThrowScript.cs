using UnityEngine;

public class ThrowScript : MonoBehaviour
{
    private float force;
    private Rigidbody rb;
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    public void SetForce(float a)
    {
        force = a;
    }
    public void Throw(Transform player)
    {
        Vector3 direction = (player.forward + Vector3.up * 1f).normalized;
        Vector3 throwForce = direction * force;

        rb.AddForce(throwForce, ForceMode.Impulse);
    }
}
