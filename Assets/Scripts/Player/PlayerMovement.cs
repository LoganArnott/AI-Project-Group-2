using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    
    public Rigidbody rb;

    public float forwardAccel = 8f, reverseAccel = 4f, maxSpeed = 50f, turnStrength = 20, gravityForce = 10f, itemSpeed = 1f;
    public GameObject movecamerato;
    public float speedInput, turnInput;
    public float timer;
    private bool grounded;
    public float speedmods;

    public bool Checkpoint1;
    public bool Checkpoint2;

    public LayerMask whatIsGround;
    public float groundRayLength = 0.5f;
    public Transform groundRayPoint;

    public float spinOutTimer;


    // Start is called before the first frame update
    void Start()
    {
        rb.transform.parent = null;
        speedInput = 0f;
        speedmods = 1f;
        itemSpeed = 1f;
    }

    // Update is called once per frame
    void Update()
    {
        if(spinOutTimer > 0)
        {
            spinOutTimer -= Time.deltaTime;
            rb.velocity = Vector3.zero;
        }
        else
        {
            if (Input.GetAxis("Vertical") > 0 )
            {
                speedInput = Input.GetAxis("Vertical") * forwardAccel * 500 * speedmods * itemSpeed;
            }

            else if (Input.GetAxis("Vertical") < 0)
            {
                speedInput = Input.GetAxis("Vertical") * reverseAccel * 500 * speedmods * itemSpeed;
            }

            turnInput = Input.GetAxis("Horizontal");
            if(grounded)
            {
                gameObject.transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles + new Vector3(0f, turnInput * turnStrength * Time.deltaTime * Input.GetAxis("Vertical"), 0f));
            }

            gameObject.transform.position = rb.transform.position;
            if (speedmods != 1.0f)
            {
                timer += Time.deltaTime;
                
                if(speedmods  > 1.0f && timer >= 1.25f)
                {
                    speedmods = 1.0f;
                    timer = 0.0f;
                }    

                if(speedmods < 1.0f && timer >= 0.5f)
                {
                    speedmods = 1.0f;
                    timer = 0.0f;
                }
            }
        }
    }

    private void FixedUpdate()
    {
        grounded = true;

        if(grounded)
        {
            if (Mathf.Abs(speedInput) > 0)
            {
                rb.AddForce(transform.forward * speedInput * speedmods);
            }
        }
        else
        {
            rb.AddForce(Vector3.up * -gravityForce * 100);
        }
    }
}
