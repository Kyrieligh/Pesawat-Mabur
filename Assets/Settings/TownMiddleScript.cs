using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class TownMiddleScript : MonoBehaviour
{
public Logicscript logic;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
         logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<Logicscript>();
    }

    // Update is called once per frame
    void Update()
    {
       
    }

    private void onTriggerEnter2D(Collider2D collison)
    {
        if (collison.gameObject.layer == 3)
        {
            logic.addScore(1);    
        }
    }
}
