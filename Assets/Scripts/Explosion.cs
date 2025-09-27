using UnityEngine;

public class Explosion : MonoBehaviour
{
    private ParticleSystem _explosionParticles;

    private void Awake() => _explosionParticles = GetComponent<ParticleSystem>();
    public void ExplosionPlay() => _explosionParticles.Play();
}
