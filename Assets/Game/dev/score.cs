using UnityEngine;

public class score : MonoBehaviour
{
    public int value = 1;
    public AudioClip coinSound;

    private AudioSource audioSource;

    private void Start()
    {
        audioSource = FindFirstObjectByType<AudioSource>();
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Me"))
        {
            scoremanger.instance.Addscore(value);

            if (audioSource != null && coinSound != null)
            {
                audioSource.PlayOneShot(coinSound);
            }
        }
    }
}