using NUnit.Framework;
using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerMovement : MonoBehaviour
{
 
    [SerializeField] float runSpeed=10f;
    [SerializeField] float jumpSpeed=10f;

    [SerializeField] float climbSpeed=10f;

    [SerializeField] Vector2 kick=new Vector2(10f,20);


    [SerializeField] GameObject bullet;

    [SerializeField] Transform gun;

    bool isAlive=true;

    CapsuleCollider2D myBodyCollider;
    Vector2 moveInput;

    //we are moving the rigid body around 
    Rigidbody2D rb;

    //creating an instance for the animator
    Animator myAnimator;

    float gravityAtStart;

    BoxCollider2D myFeetCollider;

    void Start()
    {
        rb=GetComponent<Rigidbody2D>();
        myAnimator=GetComponent<Animator>();
        myBodyCollider=GetComponent<CapsuleCollider2D>();
        gravityAtStart=rb.gravityScale;
        //using two different collider types to prevent double jump at the wall
        myFeetCollider=GetComponent<BoxCollider2D>();

    }

    void Update()
    {
        //when player is not alive , player can't move or do anything
        if (!isAlive)
        {

            return;
        }
        Run();
        Flip();
        ClimbLadder();
        Die();
    }
    void OnMove(InputValue value)
    {
        if (!isAlive)
        {
            return;
        }

        moveInput=value.Get<Vector2>();
    }

    void Run()
    {
        //using only right and left by making moveInput.y 0f

        //rb.linearVelocity.y : behave accroding to gravity , do not behave according to the input
        Vector2 playerVelocity=new Vector2(moveInput.x* runSpeed, rb.linearVelocity.y);

        rb.linearVelocity=playerVelocity;

        bool hasVelocity=Mathf.Abs(rb.linearVelocity.x)>Mathf.Epsilon;
        // to set a transition bool we use SetBool then the name of bool , true false
        // running animation if player is running 
        myAnimator.SetBool("isRunning",hasVelocity);

    }

    // we will use transform local scale
    // Mathf.Abs = returns the positive value
    // Mathf.Sign=returns the sign of a number , 0 returns +1 as well.
    // Mathf.Epsilon=smallest known value for comparison
    void Flip()
    {
        bool hasVelocity=Mathf.Abs(rb.linearVelocity.x)>Mathf.Epsilon;

        if (hasVelocity)
        {
            // +1 or -1 based on the velocity value being positive or negative
            transform.localScale=new Vector2 (Mathf.Sign(rb.linearVelocity.x), 1f);

        }
    }

    void OnJump(InputValue value)
    {
        // LayerMask.GetMask to get the layer
        //IsTouchingLayers()
        //am ı touching the ground
        if (!myFeetCollider.IsTouchingLayers(LayerMask.GetMask("Ground")))
        {
            return;
        }

        // if tab is pressed 
        //not necessary to put inside update method, it is not being updated each frame
        if (value.isPressed)
        {
            //at jump not adding anything to x component
            rb.linearVelocity+=new Vector2(0f,jumpSpeed);
        }
    }

    void ClimbLadder()
    {
        //if player is not touching the ladder layer then return
        if (!myFeetCollider.IsTouchingLayers(LayerMask.GetMask("Climbing")))
        {
            // when not touching it becomes the real gravity scale
            rb.gravityScale=gravityAtStart;
            myAnimator.SetBool("isClimbing",false);
            return;
        }
        //to stop sliding from the ladder while climbing we set gravity force to 0.
        rb.gravityScale=0f;

        Vector2 climbVelocity=new Vector2(rb.linearVelocity.x,moveInput.y*climbSpeed);

        rb.linearVelocity=climbVelocity;
        // when climbing stops at the ladder it becomes the idle animation again
        bool hasVerticalSpeed=Mathf.Abs(rb.linearVelocity.y)>Mathf.Epsilon;
        // goes to climbing animation
        myAnimator.SetBool("isClimbing",hasVerticalSpeed);

        
    }
    //when player pushes the button do to OnAttack()
    void OnAttack(InputValue value)
    {
        if (!isAlive)
        {
            //can't shoot when player is dead
            return;
        }
        //what,from where, rotation
        Instantiate(bullet,gun.position,transform.rotation);
    }

    void Die()
    {
        //player dies when player touches the enemy
        if (myBodyCollider.IsTouchingLayers(LayerMask.GetMask("Enemy","Hazard")))
        {
            isAlive=false;
            //SetTrigger for the trigger parameter
            myAnimator.SetTrigger("Dying");
            rb.linearVelocity=kick;
            FindAnyObjectByType<GameSession>().ProcessPlayerDeath();
        }
    }


}
