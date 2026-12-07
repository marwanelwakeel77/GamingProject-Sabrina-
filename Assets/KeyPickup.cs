using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class KeyPickup : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    private bool playerInRange;

    private void Update()
    {
        if (playerInRange && EPressed())
        {
            Sprite sprite = GetComponent<SpriteRenderer>().sprite;
            if (inventory.AddItem(sprite))
                Destroy(gameObject);
        }
        if (EPressed()) Debug.Log("E pressed, in range: " + playerInRange);
    }

    private bool EPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.E);
#endif
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerInRange = true;
        Debug.Log("Touched by: " + other.name + ", tag: " + other.tag);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerInRange = false;
    }
}