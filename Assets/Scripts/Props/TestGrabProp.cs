using System.Collections;
using UnityEngine;
[RequireComponent(typeof(ThrowScript))]
public class GrabbableProp : MonoBehaviour, IGrabbable
{
    public Vector3 holdOffset;
    public Quaternion holdRotationOffset;

    private static readonly int HighlightVisibleID = Shader.PropertyToID("_HighlightVisible");

    private MaterialPropertyBlock mpb;

    private Renderer rd;
    private ThrowScript throwScript;

    private Transform playerHolding;

    private void Awake()
    {
        rd = GetComponent<Renderer>();
        throwScript = GetComponent<ThrowScript>();
        mpb = new MaterialPropertyBlock();
        gameObject.layer = Layers.Props;
    }

    public void OnGrab(Transform player)
    {
        //Debug.Log("Grabbed " + gameObject.name);
        playerHolding = player;
        gameObject.layer = Layers.HeldProps;
    }

    public void OnDrop()
    {
        // Debug.Log("Dropped " + gameObject.name);
        gameObject.layer = Layers.Props;
    }

    public void OnPrimary()
    {
        StartCoroutine(DelayedThrow());
    }

    private IEnumerator DelayedThrow()
    {
        PlayerGrab grab = playerHolding.transform.parent.GetComponent<PlayerGrab>();
        if (grab != null)
            grab.DropHeldObj();

        yield return null;

        if (throwScript == null)
            yield break;

        throwScript.Throw(playerHolding);
    }

    public void OnSecondary() { }

    public void OnHighlight()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>();

        if (renderers == null) return;

        foreach (var r in renderers)
        {
            if (r == null) continue;
            MaterialPropertyBlock mpb = new MaterialPropertyBlock();
            r.GetPropertyBlock(mpb);
            mpb.SetFloat(HighlightVisibleID, 3f);
            r.SetPropertyBlock(mpb);
        }
    }

    public void OnUnHighlight()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        if (renderers == null || renderers.Length == 0) return;

        foreach (var r in renderers)
        {
            if (r == null) continue;
            MaterialPropertyBlock mpb = new MaterialPropertyBlock();
            r.GetPropertyBlock(mpb);
            mpb.SetFloat(HighlightVisibleID, 0f);
            r.SetPropertyBlock(mpb);
        }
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

