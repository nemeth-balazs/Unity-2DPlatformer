using UnityEngine;

public class FullHealPickup : MonoBehaviour
{
    public GameObject pickupEffect;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision != null) {

            if (collision.tag == "Player")
            {
                Health playerHealth = collision.gameObject.GetComponent<Health>();
                if (playerHealth)
                {
                    playerHealth.ReceiveHealing(playerHealth.maximumHealth);

                    if (pickupEffect != null)
                    {
                        Instantiate(pickupEffect, transform.position, Quaternion.identity);
                    }

                    Destroy(this.gameObject);
                }
            }
        }
    }

}
