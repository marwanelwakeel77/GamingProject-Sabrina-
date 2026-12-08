using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckPoint : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag=="Player")
        {
            LevelManager levelManager = FindObjectOfType<LevelManager>();
            if (levelManager != null)
                levelManager.CurrentCheckpoint = this.gameObject;
            else
            {
                //level 4 has its own manager
                Level4Manager level4Manager = FindObjectOfType<Level4Manager>();
                if (level4Manager != null)
                    level4Manager.CurrentCheckpoint = this.gameObject;
            }
        }
    }
}