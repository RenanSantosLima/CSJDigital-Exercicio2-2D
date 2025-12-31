using Unity.VisualScripting;
using UnityEngine;

public class PlayerMovements : MonoBehaviour
{
    private Rigidbody2D rb;

    [Header("Move Sttings:")]
    [SerializeField] private float moveSpeed;

    [Header("Jump Settings:")]
    [SerializeField] private float jumpForce;


    [SerializeField] private int health;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        rb.linearVelocity = new Vector2(moveSpeed * Time.deltaTime, rb.linearVelocity.y);

        if(Input.GetKeyDown(KeyCode.Space))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }


    private void OnTriggerEnter2D(Collider2D col)
    {
        if(col.CompareTag("Vida"))
        {
            health++;
            Destroy(col.gameObject);
        }
    }


    private void OnCollisionEnter2D(Collision2D other)
    {
        if(other.gameObject.tag == "Espinho")
        {
            health--;
        }
    }





}
