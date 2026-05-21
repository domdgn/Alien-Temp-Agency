using TMPro;
using UnityEngine;

public class DamagePopUp : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI damageText;
    [SerializeField] private float riseSpeed = 1f;
    [SerializeField] private float fadeTime = 1f;

    public Color startColor;
    private float timer;

    public void Setup(int amount)
    {
        damageText.text = amount.ToString();
        damageText.color = startColor;
    }

    private void Awake()
    {
        timer = 0f;
    }

    void Update()
    {
        transform.position += Vector3.up * riseSpeed * Time.deltaTime;
        timer += Time.deltaTime;

        float t = timer / fadeTime;
        damageText.color = Color.Lerp(startColor, Color.clear, t);

        if (t >= 1f)
        {
            Destroy(gameObject);
        }
    }
}
