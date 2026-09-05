using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    //to move the enemy
    Rigidbody2D rb;
    [SerializeField] float moveSpeed=1f;

    void Start()
    {
        rb=GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        //creating the speed of the enemy with new Vector2
        rb.linearVelocity=new Vector2(moveSpeed,0f);
    }

    void OnTriggerExit2D(Collider2D collider)
    {
        //flipping the move speed to make enemy go to the opposite direction.
        moveSpeed=-moveSpeed;
        FlipEnemyFacing();
    }

    void FlipEnemyFacing()
    {
        //to make enemy look to the other way we use opposite local scale.
        transform.localScale=new Vector2(-(Mathf.Sign(rb.linearVelocity.x)),1f);
    }
}
