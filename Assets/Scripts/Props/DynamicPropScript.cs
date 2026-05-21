using UnityEngine;
public class DynamicPropScript : MonoBehaviour, IDamageable
{
    public bool breakable = true;

    private float hitCooldown = 0.1f;
    private float lastHitTime;

    [SerializeField] PropDataSO propData;
    private ThrowScript throwScript;
    private float health;

    private void Awake()
    {
        throwScript = GetComponent<ThrowScript>();
        SetupProp();
    }

    void SetupProp()
    {
        health = propData.baseHealth;
        if (throwScript != null) throwScript.SetForce(propData.throwForce);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.rigidbody != null) { return; }

        if (Time.time - lastHitTime < hitCooldown) return;

        lastHitTime = Time.time;

        float vel = collision.relativeVelocity.magnitude;
        if (vel > propData.minDmgVelocity)
        {
            TakeDamage(vel);
        }
    }

    public void TakeDamage(float amt)
    {
        if (!breakable) return;

        health -= amt;
        
        if (health <= 0f )
        {
            OnDeath();
        }
        else
        {
            if (PropPolishMgr.Instance.damagePopupPrefab != null)
            {
                Vector3 pos = transform.position + Vector3.up * 0.5f;
                DamagePopUp popup = Instantiate(PropPolishMgr.Instance.damagePopupPrefab, pos, Quaternion.identity);
                popup.Setup(Mathf.RoundToInt(amt));
            }
        }
    }

    public void OnDeath()
    {
        if (!breakable) return;

        if (propData.destroyedParticleSystem != null)
        {
            ParticleSystem instantiated = Instantiate(propData.destroyedParticleSystem, transform.position, transform.rotation);
            Destroy(instantiated.gameObject, instantiated.main.duration + instantiated.main.startLifetime.constantMax);
        }

        if (PropPolishMgr.Instance.killPopUpPrefab != null)
        {
            Vector3 pos = transform.position + Vector3.up * 0.5f;
            DamagePopUp popup = Instantiate(PropPolishMgr.Instance.killPopUpPrefab, pos, Quaternion.identity);
            popup.Setup(Mathf.RoundToInt(propData.value));
        }

        CompanyEvents.OnPropBroken?.Invoke(this.transform);
        CompanyValueManager.DamageCompany(propData.value);
        Destroy(gameObject);
    }
}
