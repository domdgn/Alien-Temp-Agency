using Unity.VisualScripting;
using UnityEngine;

public class HireMenuButton : MonoBehaviour, IInteractable
{
    public GameObject hireMenu;
    private static readonly int HighlightVisibleID = Shader.PropertyToID("_HighlightVisible");

    private MaterialPropertyBlock mpb;

    private Renderer rd;

    private void Awake()
    {
        rd = GetComponent<Renderer>();
        mpb = new MaterialPropertyBlock();
    }
    public void OnInteract()
    {
        hireMenu.SetActive(true);
    }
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
}
