using UnityEngine;
using UnityEngine.InputSystem;


public class playerController : MonoBehaviour
{
    [SerializeField]
    float walkSpeed = 10;

    float movementX = 0;

    [SerializeField]
    float jumpForce = 500;
    Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocityX = movementX * walkSpeed;

    }

    void OnJump(InputValue value)
    {
        rb.AddForce(Vector2.up * jumpForce);
    }
    void OnMove(InputValue value)
    {
     SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();

    

      movementX = value.Get<Vector2>().x;

    sr.flipX = movementX < 0;

    if(movementX < 0)
        {
                sr.flipX = true;
            
        }
        else
        {
            sr.flipX = false;
        }
    }
}
