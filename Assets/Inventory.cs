using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{
    [SerializeField] private Image[] icons;      // Element 0 = Slot1's Icon
    [SerializeField] private float showTime = 2f;
    public bool HasKey { get; private set; }

    private void Awake()
    {
        foreach (Image icon in icons)
        {
            icon.sprite = null;
            icon.enabled = false;
        }
    }

    public bool AddItem(Sprite sprite)
{
    gameObject.SetActive(true);              // show first, so Awake runs

    if (icons[0].enabled) return false;      // Slot1 already taken

    icons[0].sprite = sprite;
    icons[0].enabled = true;

    StartCoroutine(HideAfterDelay());
    return true;
}
    private IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(showTime);
        gameObject.SetActive(false);             // hide inventory
    }
}