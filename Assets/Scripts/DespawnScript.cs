using System.Collections;
using UnityEngine;

public class DespawnScript : MonoBehaviour
{
    public float timeToDespawn = 15f;

    private void Awake()
    {
        StartCoroutine(WaitAndDestroy());
    }

    private IEnumerator WaitAndDestroy()
    {
        yield return new WaitForSeconds(timeToDespawn);
        Destroy(gameObject);
    }
}