using System.Collections;
using UnityEngine;
using TMPro;

public class PlayerHeadbandScript : MonoBehaviour
{
    public Sprite headbandSprite;
    public GameObject textbox;

    private bool hasHeadband = false;

    void Start()
    {
        if (textbox != null)
        {
            textbox.SetActive(false);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !hasHeadband)
        {
            hasHeadband = true;

            PlayerController pc = other.GetComponent<PlayerController>();
            if (pc != null)
            {
                pc.EquipHeadband();
                if (textbox != null)
                {
                    textbox.SetActive(true);
                    pc.StartCoroutine(pc.HideTextboxAfterDelay(textbox, 2.0f)); // Send job to player
                }
            }

            gameObject.SetActive(false); // Immediately disable headband
            Debug.Log("Player picked up the headband!");
        }
    }


    IEnumerator HideTextboxAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (textbox != null)
        {
            textbox.SetActive(false);
        }
    }
}
