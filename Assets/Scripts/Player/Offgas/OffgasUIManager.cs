using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OffgasUIManager : MonoBehaviour, IPlayerUI
{
    [SerializeField] private OffgasScript offgasScript;
    [SerializeField] private Slider progressSlider;
    [SerializeField] private TextMeshProUGUI offgasText;

    [SerializeField] private Color low, mid, high;

    public void SetTarget(GameObject target)
    {
        offgasScript = target.GetComponent<OffgasScript>();
        if (offgasScript == null) return;

        offgasScript.OnBuildupProgress += UpdateProgressBar;
        offgasScript.OnOffgasTextUpdate += UpdateOffgasText;
    }

    private void Awake()
    {
        if (progressSlider == null)
            progressSlider = GetComponentInChildren<Slider>();
        if (offgasText == null)
            offgasText = GetComponentInChildren<TextMeshProUGUI>();

        if (progressSlider != null)
        {
            progressSlider.minValue = 0f;
            progressSlider.maxValue = 1f;
            progressSlider.value = 1f;
        }
    }
    private void OnDisable()
    {
        if (offgasScript == null) return;

        offgasScript.OnBuildupProgress -= UpdateProgressBar;
        offgasScript.OnOffgasTextUpdate -= UpdateOffgasText;
    }
    private void UpdateProgressBar(float progress)
    {
        if (progressSlider != null)
            progressSlider.value = progress;
    }
    private void UpdateOffgasText(string text, int severity)
    {
        offgasText.gameObject.SetActive(true);
        if (offgasText == null) return;

        offgasText.text = text;
        switch (severity)
        {
            case 1: offgasText.color = low; break;
            case 2: offgasText.color = mid; break;
            case 3: offgasText.color = high; break;
            default: offgasText.color = Color.white; break;
        }
    }
}