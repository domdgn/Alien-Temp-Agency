using Unity.VisualScripting;
using UnityEngine;

public class PlayerAnimPlayer : MonoBehaviour
{
    private Animator animator;
    private PlayerCharModelScript playerCharModelScript;
    private void Awake()
    {
        playerCharModelScript = GetComponent<PlayerCharModelScript>();
        animator = playerCharModelScript.GetAnimator();
    }
    public void SetWalkAnimSpeed(float speed)
    {
        if (animator == null)
        {
            Debug.Log("No Animator");
            return;
        }
        animator.SetFloat("Speed", speed);
    }

    public void SetIsSitting(bool isSitting)
    {
        //Debug.Log($"Is sitting set to {isSitting}");
        if (animator == null)
        {
            return;
        }
        animator.SetBool("isSitting", isSitting);
    }

    public void TriggerJump()
    {
        if (animator == null) return;
        animator.SetTrigger("Jump");
    }
}
