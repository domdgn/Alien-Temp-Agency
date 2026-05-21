using UnityEngine;
using UnityEngine.Events;

public class GenericButtonInteractable : MonoBehaviour, IInteractable
{
    private static readonly int HighlightVisibleID = Shader.PropertyToID("_HighlightVisible");
    private MaterialPropertyBlock mpb;
    private Renderer rd;

    public UnityEvent onInteractEvent;

    private void Awake()
    {
        rd = GetComponent<Renderer>();
        mpb = new MaterialPropertyBlock();
    }

    public void OnInteract()
    {
        onInteractEvent?.Invoke();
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
