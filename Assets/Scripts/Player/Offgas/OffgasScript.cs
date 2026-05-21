using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class OffgasScript : MonoBehaviour
{
    // this is a mess, sorry

    public bool showCircles = true;
    public bool useParticles = true;

    public GameObject offgasCircle;

    [Header("Buildup & Timing")]
    [Tooltip("Time it takes for buildup to reach 100%.")]
    public float buildupTime = 25f;
    public float variation = 4f;
    [Tooltip("Time window after buildup is full to safely offgas.")]
    public float offgasWindow = 5f;

    [Tooltip("Damage dealt if offgas is missed or too late.")]
    public float damageValue;

    private float timer = 0f;
    private bool barFull = false;
    private bool canOffgas = false;
    private bool passedOffgasWindow = false;

    [Tooltip("Invoked with buildup progress (0–1).")]
    public event Action<float> OnBuildupProgress;

    [Tooltip("Invoked to update offgas text color and state. (1=Green, 2=Yellow, 3=Red)")]
    public event Action<string, int> OnOffgasTextUpdate;

    [Header("Offgas Force Settings")]
    public float smallRadius = 3f;
    public float bigRadius = 6f;
    public float smallForce = 200f;
    public float bigForce = 500f;
    public float smallUpMod = 0.2f;
    public float bigUpMod = 0.5f;
    public LayerMask affectedLayers = ~0;

    private List<WriteUpIfIAmHit> NPCsHit = new List<WriteUpIfIAmHit>();
    private WriteUpScript wuSc;

    public ParticleSystem bigparticle;
    public ParticleSystem smallparticle;

    private void Awake()
    {
        wuSc=GetComponent<WriteUpScript>();
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (!barFull)
        {
            float progress = Mathf.Clamp01(timer / buildupTime);
            OnBuildupProgress?.Invoke(progress);

            if (timer >= buildupTime)
            {
                barFull = true;
                canOffgas = true;
                timer = 0f;
                passedOffgasWindow = false;
                OnOffgasTextUpdate?.Invoke("Offgas within 5 seconds!", 2);

                if (showCircles) { offgasCircle.SetActive(true); }
            }
        }
        else
        {
            if (timer >= offgasWindow)
            {
                if (canOffgas)
                    OffgasFail();
            }
        }
    }

    public void TriggerOffgas(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            if (canOffgas)
            {
                canOffgas = false;

                StopAllCoroutines();
                OnOffgasTextUpdate?.Invoke("Offgas successful", 1);
                passedOffgasWindow = true;
                OffgasForceAdd(1); // 1 is small, 2 is big (sorry)

                StartCoroutine(ResetCycleAfterDelay(3f));

                offgasCircle.SetActive(false);
            }
            else
            {
                Debug.Log("fart noise");
            }
        }
    }
    void OffgasFail()
    {
        if (passedOffgasWindow) return;
        StopAllCoroutines();
        OnOffgasTextUpdate?.Invoke("You didn't offgas in time!", 3);

        OffgasForceAdd(2);

        canOffgas = false;
        passedOffgasWindow = false;
        StartCoroutine(ResetCycleAfterDelay(3f));

        offgasCircle.SetActive(false);
    }
    void ResetCycle()
    {
        StopAllCoroutines();
        OnOffgasTextUpdate?.Invoke("", 2);
        timer = 0f;
        barFull = false;
        canOffgas = false;
        buildupTime = buildupTime + UnityEngine.Random.Range(-variation, variation);

        offgasCircle.SetActive(false);
    }

    IEnumerator ResetCycleAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        ResetCycle();
    }

    public void OffgasForceAdd(int size)
    {
        ParticleSystem particle;
        float radius, force, upwardsModifier;

        switch (size)
        {
            case 1: radius = smallRadius; force = smallForce; upwardsModifier = smallUpMod; particle = smallparticle; break;
            case 2: radius = bigRadius; force = bigForce; upwardsModifier = bigUpMod; particle = bigparticle; break;
            default: radius = smallRadius; force = smallForce; upwardsModifier = smallUpMod; particle = smallparticle; break;
        }

        StartCoroutine(InstantiateParticleAndPlay(particle));

        Collider[] hits = Physics.OverlapSphere(transform.position, radius, affectedLayers);
        NPCsHit.Clear();

        foreach (var col in hits)
        {
            AttemptDamage(col, damageValue);

            FindHitNPCs(col);

            Rigidbody rb = col.attachedRigidbody;
            if (rb == null) continue;

            rb.AddExplosionForce(force, transform.position, radius, upwardsModifier, ForceMode.Impulse);
        }
    }
    private void FindHitNPCs(Collider col)
    {
        if (col.TryGetComponent<WriteUpIfIAmHit>(out var npc))
        {

            if (!NPCsHit.Contains(npc))
            {
                NPCsHit.Add(npc);

                wuSc.TriggerWriteUp();
            }
        }
    }

    void AttemptDamage(Collider col, float dmg)
    {
        if (col.TryGetComponent<IDamageable>(out var dmgScript))
        {
            dmgScript.TakeDamage(dmg);
            //Debug.Log($"dealt {dmg} damage to {col.name}");
        }
    }

    IEnumerator InstantiateParticleAndPlay(ParticleSystem particle)
    {
        ParticleSystem ps = Instantiate(particle, transform.position, Quaternion.identity);
        ps.Play();

        yield return new WaitWhile(() => ps.IsAlive(true));

        Destroy(ps.gameObject);
    }

}