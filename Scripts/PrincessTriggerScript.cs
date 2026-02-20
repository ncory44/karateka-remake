using UnityEngine;

public class PrincessTriggerScript : MonoBehaviour
{
    public AudioClip clangSound;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            audioSource.PlayOneShot(clangSound);
            Debug.Log("Game won! Play clang.");
            UnityEngine.SceneManagement.SceneManager.LoadScene("WinScreen");
        }
    }
}