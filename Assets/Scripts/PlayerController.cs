using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public bool canMove = true;

    [SerializeField]
    float MoveRange;

    [SerializeField]
    float MoveSpeed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (canMove) // Removed the semicolon here
        {
           Move();
        }
    }

    private void Move()
    {
        float InputX = Input.GetAxis("Horizontal");

        transform.position += Vector3.right * InputX * MoveSpeed * Time.deltaTime;
        float PosX = Mathf.Clamp(transform.position.x, -MoveRange, MoveRange);
        transform.position = new Vector3(PosX, transform.position.y, transform.position.z);
    }
}
