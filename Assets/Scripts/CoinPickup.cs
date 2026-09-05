using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    [SerializeField] int pointForCoinPickup=100;
    //SFX= sound effect
    [SerializeField] AudioClip coinPickupSFX;

    //to prevent the double audio play
    bool wasCollected=false;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !wasCollected)
        {
            wasCollected=true;
            FindFirstObjectByType<GameSession>().AddToScore(pointForCoinPickup);
            //what are we playing, where are we playing
            AudioSource.PlayClipAtPoint(coinPickupSFX,transform.position);
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
    }
}
