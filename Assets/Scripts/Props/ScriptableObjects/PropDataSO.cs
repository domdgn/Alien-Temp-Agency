using UnityEngine;

[CreateAssetMenu(fileName = "NewPropData", menuName = "AlienGame/Prop Data")]
public class PropDataSO : ScriptableObject
{
    public string propName;
    public float baseHealth;
    public float minDmgVelocity;
    public float throwForce = 4f;
    public float value;
    public AudioClip hitSound;
    public AudioClip breakSound;

    public ParticleSystem destroyedParticleSystem;
}
