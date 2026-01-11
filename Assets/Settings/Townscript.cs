using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Townscript : MonoBehaviour
{

    public float moveSpeed = 5;
    public float deadzone = -64;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = transform.position + (Vector3.left * moveSpeed )* Time.deltaTime;

        if (transform.position.x < deadzone)
        {
            Destroy(gameObject);
        }
    }
}
