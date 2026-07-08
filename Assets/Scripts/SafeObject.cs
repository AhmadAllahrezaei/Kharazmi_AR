using UnityEngine;

public class SafeObject : MonoBehaviour
{
[SerializeField]
    private ParticleSystem successParticle;



    private void OnEnable()
    {
        if(SafePuzzleController.Instance != null)
        {
            SafePuzzleController.Instance.RegisterParticle(successParticle);
        }
    }
}
