using UnityEngine;

public class Juice : MonoBehaviour
{
    [SerializeField] private ParticleSystem grindSparks;
    public void ActivateGrindSpark()
    {
        if (grindSparks != null && !grindSparks.isPlaying)
        {
            grindSparks.Play();
        }
    }

    public void StopGrindSpark()
    {
        if (grindSparks != null && grindSparks.isPlaying)
        {
            grindSparks.Stop();
        }
    }
}
