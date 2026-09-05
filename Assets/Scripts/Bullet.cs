using Unity.VisualScripting;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    Rigidbody2D rb;

    PlayerMovement player;

    float xSpeed;

    [SerializeField] float bulletSpeed=20f;

    void Start()
    {
        rb=GetComponent<Rigidbody2D>();
        player=FindFirstObjectByType<PlayerMovement>();
        // to use the local scale means we learn which way player is facing
        xSpeed=player.transform.localScale.x*bulletSpeed;
    }

    void Update()
    {
        rb.linearVelocity=new Vector2(xSpeed,0f);
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            //destroying the enemy
            Destroy(other.gameObject);
        }
        //destroying the bullet
        Destroy(gameObject);
    }
    void OnCollisionEnter2D(Collision2D other)
    {
        //destroying the bullet even bullet is not hitting the enemy
        //destroying with a float delay
       Destroy(gameObject,1f);
       
    }
    
}
