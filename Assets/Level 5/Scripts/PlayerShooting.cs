using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class PlayerShooting : MonoBehaviour
{
    public KeyCode Shoot = KeyCode.F;
    public Transform shootingPoint; 
    public GameObject bullet; 
    public SpriteRenderer sr;

    public int maxAmmo = 10;
    public float reloadTime = 4f;
    public AudioClip shootSound;
    public AudioClip reloadSound;

    public TextMeshProUGUI ammoText; 
    public Image[] bulletIcons; 
    public GameObject reloadBox;
    public Image reloadBar;
    public TextMeshProUGUI reloadText;

    private int ammo;
    private bool reloading = false; 
    private float pointX;

    
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        pointX = shootingPoint.localPosition.x;
        ammo = maxAmmo;
        reloadBox.SetActive(false);
        ShowAmmo();
    }

    
    void Update()
    {
        
        if (sr.flipX == true)
        {
            shootingPoint.localPosition = new Vector3(-pointX, shootingPoint.localPosition.y, 0);
        }
        else
        {
            shootingPoint.localPosition = new Vector3(pointX, shootingPoint.localPosition.y, 0);
        }

        if (Input.GetKeyDown(Shoot) && ammo > 0 && reloading == false)
        {
            Shooting();
        }
    }

    public void Shooting()
    {
        Instantiate(bullet, shootingPoint.position, shootingPoint.rotation); //like lab 9
        Level5Manager.Instance.PlaySound(shootSound);
        ammo--;
        ShowAmmo();

        if (ammo == 0)
        {
            StartCoroutine(Reload());
        }
    }

    IEnumerator Reload()
    {
        reloading = true;
        reloadBox.SetActive(true);
        Level5Manager.Instance.PlaySound(reloadSound);

        float t = 0f;
        while (t < reloadTime)
        {
            t = t + 0.02f;
            reloadBar.fillAmount = t / reloadTime;
            reloadText.text = "RELOADING " + (int)(reloadTime - t + 1) + "s";
            yield return new WaitForSeconds(0.02f);
        }

        ammo = maxAmmo;
        reloading = false;
        reloadBox.SetActive(false);
        ShowAmmo();
    }

    void ShowAmmo()
    {
        ammoText.text = "AMMO  " + ammo + " / " + maxAmmo;
        for (int i = 0; i < bulletIcons.Length; i++)
        {
            bulletIcons[i].enabled = i < ammo; 
        }
    }
}
