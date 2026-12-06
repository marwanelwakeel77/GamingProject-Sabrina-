using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GhostHealthBar : MonoBehaviour
{
    public GameObject bar; 
    public Image redBar; 
    public Image lightBar; 

    private float health = 1f;

    // Start is called before the first frame update
    void Start()
    {
        bar.SetActive(false);
        redBar.fillAmount = 1;
        lightBar.fillAmount = 1;
    }

    // Update is called once per frame
    void Update()
    {
        
        redBar.fillAmount = Mathf.Lerp(redBar.fillAmount, health, 10f * Time.deltaTime);
        lightBar.fillAmount = Mathf.Lerp(lightBar.fillAmount, health, 2f * Time.deltaTime);
    }

    public void SetHealth(float amount)
    {
        health = amount;
    }

    public void ShowBar()
    {
        bar.SetActive(true);
    }

    public void HideBar()
    {
        bar.SetActive(false);
    }
}
