using UnityEngine;

public class StaplePickUpBox : MonoBehaviour
{
    public int stapleAmount = 10;
    [SerializeField] float rotationSpeed = 50f;
    [SerializeField] Vector3 rotationAxis = new Vector3(0.1f, 0, 1);
    [SerializeField] float upDownSpeed = 2f;
    [SerializeField] GameObject sparkle;
    private bool canPickup = true;

    private void OnEnable()
    {
        CompanyEvents.UpdatedStapleCount += DecidePickupable;
    }

    private void OnDisable()
    {
        CompanyEvents.UpdatedStapleCount -= DecidePickupable;
    }

    private void DecidePickupable(int currentStaples, int maxStaples)
    {
        if (currentStaples >= maxStaples)
        {
            canPickup = false;
            sparkle.SetActive(false);
        }
        else
        {
            canPickup = true;
            sparkle.SetActive(true);
        }
    }

    private void Awake()
    {
        transform.position = transform.position + new Vector3(0,1.3f,0);
    }
    private void Update()
    {
        transform.Rotate(rotationAxis, rotationSpeed * Time.deltaTime);

        Vector3 position = transform.position;
        position.y += Mathf.Sin(Time.time * upDownSpeed) * 0.5f * Time.deltaTime;
        transform.position = position;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!canPickup) return;

        CompanyEvents.StaplesCollected?.Invoke(stapleAmount);
        Destroy(gameObject);
    }
}
