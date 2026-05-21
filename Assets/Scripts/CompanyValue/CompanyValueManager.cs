using System;
using TMPro;
using UnityEngine;

public class CompanyValueManager : MonoBehaviour
{
    public static event Action<float> OnCompanyDamaged;

    public float startVal;
    public TextMeshProUGUI valueText;
    private float currentValue;

    private void Awake()
    {
        currentValue = startVal;
        UpdateText(currentValue);

        OnCompanyDamaged += LowerValue;
    }

    private void OnDestroy()
    {
        OnCompanyDamaged -= LowerValue;
    }

    public static void DamageCompany(float amount)
    {
        OnCompanyDamaged?.Invoke(amount);
    }

    public void UpdateText(float num)
    {
        string formatted = $"£{num:###,###}";
        valueText.text = formatted;
        if (num <= 0f)
        {
            valueText.color = Color.red;
            TriggerGameOver();
        }
    }

    void TriggerGameOver()
    {
        Debug.Log("Game Over! Company value depleted.");
        CompanyEvents.OnBankrupt?.Invoke();
    }

    public void LowerValue(float val)
    {
        currentValue -= val;
        UpdateText(currentValue);
    }
}
