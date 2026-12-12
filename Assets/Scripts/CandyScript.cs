using UnityEngine;

public class CandyScript : MonoBehaviour
{

    [Header("Sound Effects")]
    public AudioClip candyCollectSound;
    public AudioClip candyMissSound;

    private AudioSource audioSource;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Try to get an AudioSource from this object
        audioSource = GetComponent<AudioSource>();
        // If not found, use GameManagerÅfs AudioSource (optional)
        if (audioSource == null && GameManager.instance != null)
        {
            audioSource = GameManager.instance.GetComponent<AudioSource>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter2D(Collider2D collider )
    {
        if (collider.CompareTag("Player"))
        {
            
            //Increase Score
            GameManager.instance.IncreaseScore();
            Debug.Log("Candy Collected!");

            // Play sound instantly (even if candy is destroyed)
            if (candyCollectSound != null)
            {
                AudioSource.PlayClipAtPoint(candyCollectSound, Camera.main.transform.position);
            }
            Destroy(gameObject);

           
        }

        else if (collider.CompareTag("Boundary"))
        {
            if (candyMissSound != null)
                AudioSource.PlayClipAtPoint(candyMissSound, Camera.main.transform.position);

            //Destroy Candy
            GameManager.instance.DecreaseLife();
            Debug.Log("Candy Hit the Boundary!");
            Destroy(gameObject);
        }
    }

}
