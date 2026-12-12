using System.Collections;
using TMPro.Examples;
using UnityEngine;

public class CandySpwan : MonoBehaviour
{
    [SerializeField]
    float MaxX;

    [SerializeField]
    float Spwaninterval;

    public GameObject[] candies;

    public static CandySpwan instance;

    private Coroutine spawnRoutine;// To hold the reference to the coroutine

    private bool isSpawning = false;



    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
        else if(instance != this)
        {
            Destroy(gameObject);
        }

    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartSpawning();    
    }

    // Update is called once per frame
    void Update()
    {
        //SpwanCandy();
    }
    void SpwanCandy()
    {
        int randomIndex = Random.Range(0, candies.Length);

        float randomX = Random.Range(-MaxX, MaxX);
        Vector3 randomPosition = new Vector3(randomX, transform.position.y, transform.position.z);



        Instantiate(candies[randomIndex], randomPosition, transform.rotation);


    }

    IEnumerator Spawancandy()
    {
        yield return new WaitForSeconds(2f);

        while (isSpawning)
        {
            SpwanCandy();
            yield return new WaitForSeconds(Spwaninterval);
        }
    }

    public void StartSpawning()
    {
        if (!isSpawning)
        {
            spawnRoutine = StartCoroutine(Spawancandy());
            isSpawning = true;
            Debug.Log(" Candy spawning started");
        }
    }

    public void StopSpawning()
    {
        if (isSpawning)
        {
            isSpawning = false;
            if (spawnRoutine != null)
            {
                StopCoroutine(spawnRoutine);
                spawnRoutine = null;
            }
            Debug.Log(" Candy spawning stopped");
        }
        }
}
