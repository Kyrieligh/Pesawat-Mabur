using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Planescript : MonoBehaviour
{

    public Rigidbody2D myRigidbody;
    public float flapStrength;
    public Logicscript logic;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<Logicscript>(); 
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) == true)
        {
            
            myRigidbody.linearVelocity = Vector2.up * flapStrength;
        }

        
    }
        private void OnCollisionEnter2D(Collision2D collision)
        {
            
            logic.gameOver();
        }
}
