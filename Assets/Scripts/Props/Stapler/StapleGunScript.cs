using UnityEngine;

public class StapleGunScript : MonoBehaviour, IGrabbable
{
    [SerializeField] GameObject stapleBullet;
    [SerializeField] float stapleForce;
    [SerializeField] Transform firePoint;
    [SerializeField] Canvas stapleAmmoUI;
    public int maxAmmo = 30;
    public int currentAmmo;

    public Vector3 holdOffset;
    public Quaternion holdRotationOffset;

    private static readonly int HighlightVisibleID = Shader.PropertyToID("_HighlightVisible");

    private MaterialPropertyBlock mpb;

    private Renderer rd;

    private Transform playerHolding;

    private void Awake()
    {
        stapleAmmoUI.enabled = false;
        rd = GetComponent<Renderer>();
        mpb = new MaterialPropertyBlock();
        gameObject.layer = Layers.Props;
        CompanyEvents.UpdatedStapleCount?.Invoke(currentAmmo, maxAmmo);
    }

    private void OnEnable()
    {
        CompanyEvents.StaplesCollected += AddStaples;
    }

    private void OnDisable()
    {
        CompanyEvents.StaplesCollected -= AddStaples;
    }

    public void OnGrab(Transform player)
    {
        stapleAmmoUI.enabled = true;
        CompanyEvents.UpdatedStapleCount?.Invoke(currentAmmo, maxAmmo);
        //Debug.Log("Grabbed " + gameObject.name);
        playerHolding = player;
        gameObject.layer = Layers.HeldProps;
    }

    public void OnDrop()
    {
        // Debug.Log("Dropped " + gameObject.name);
        stapleAmmoUI.enabled = false;
        gameObject.layer = Layers.Props;
    }

    public void AddStaples(int num)
    {
        currentAmmo += num;
        if (currentAmmo > maxAmmo)
        {
            currentAmmo = maxAmmo;
        }
        CompanyEvents.UpdatedStapleCount?.Invoke(currentAmmo, maxAmmo);
    }

    public void OnPrimary()
    {
        if (currentAmmo <= 0) return;
        GameObject bullet = Instantiate(stapleBullet, firePoint.position, firePoint.rotation);

        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddForce(firePoint.forward * stapleForce, ForceMode.Impulse);
        }
        currentAmmo--;
        CompanyEvents.UpdatedStapleCount?.Invoke(currentAmmo, maxAmmo);
    }

    public void OnSecondary() { }

    public void OnHighlight()
    {
        if (rd == null) return;
        rd.GetPropertyBlock(mpb);
        mpb.SetFloat(HighlightVisibleID, 3f);
        rd.SetPropertyBlock(mpb);
    }
    public void OnUnHighlight()
    {
        if (rd == null) return;
        rd.GetPropertyBlock(mpb);
        mpb.SetFloat(HighlightVisibleID, 0f);
        rd.SetPropertyBlock(mpb);
    }

    public Quaternion GetOffsetRotation()
    {
        return holdRotationOffset;
    }

    public Vector3 GetOffsetPosition()
    {
        return holdOffset;
    }
}

