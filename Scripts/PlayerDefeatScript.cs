using UnityEngine;
using System.Collections;

public class PlayerDefeatScript : MonoBehaviour
{
    public Sprite defeatedSprite;
    private SpriteRenderer playerRenderer;

    void Start()
    {
        playerRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            StartCoroutine(DefeatPlayer());
        }
    }

    IEnumerator DefeatPlayer()
    {
        playerRenderer.sprite = defeatedSprite;
        yield return new WaitForSeconds(1.0f); // Delay before scene change
        UnityEngine.SceneManagement.SceneManager.LoadScene("GameOver");
    }

}