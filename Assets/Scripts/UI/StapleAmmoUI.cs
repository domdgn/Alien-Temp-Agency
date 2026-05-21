using TMPro;
using UnityEngine;

public class StapleAmmoUI : MonoBehaviour
{
    [SerializeField] GameObject ammoText;
    private TextMeshProUGUI ammoTMP;
    private void Awake()
    {
        ammoTMP = ammoText.GetComponent<TextMeshProUGUI>();

    }
    private void OnEnable()
    {
        CompanyEvents.UpdatedStapleCount += UpdateAmmoUI;
    }
    private void OnDisable()
    {
        CompanyEvents.UpdatedStapleCount -= UpdateAmmoUI;
    }

    private void UpdateAmmoUI(int current, int max)
    {
        ammoTMP.text = "Staples:\n" + current.ToString() + " / " + max.ToString();
    }
}
