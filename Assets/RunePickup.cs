
using UnityEngine;

public class RunePickup : MonoBehaviour
{
    public KeyCode pickupKey = KeyCode.E;
    public bool isSunSymbol = false;
    public GameObject prompt;

    private bool playerInRange;

    void Start()
    {
        if (prompt != null)
            prompt.SetActive(false);
    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(pickupKey))
        {
            if (isSunSymbol)
            {
                if (PlayerStats.hasSun == false)
                {
                    PlayerStats.hasSun = true;

                    InventoryManager inventory =
                        FindObjectOfType<InventoryManager>();

                    if (inventory != null)
                        inventory.AddSunSymbol();
                }
            }
            else
            {
                Level4Exit.runes =
                    Mathf.Min(Level4Exit.runes + 1, 3);
            }

            Debug.Log("Runes: " + Level4Exit.runes +
                      " | Sun: " + PlayerStats.hasSun);

            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;

            if (prompt != null)
                prompt.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;

            if (prompt != null)
                prompt.SetActive(false);
        }
    }
}
