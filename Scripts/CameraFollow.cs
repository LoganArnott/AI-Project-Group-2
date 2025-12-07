using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public Vector3 offset;
    public Transform rotateto;
    public float timer;
    public Transform targetPosition;
    public float lerpSpeed = 2.5f;

    // Start is called before the first frame update
    void Start()
    {

    }
    private void Update()
    {
        //translate camera to StoragePos's Location and rotate it towards the direction the car is moving
        transform.position = Vector3.Lerp(transform.position, targetPosition.position, lerpSpeed * 2 * Time.deltaTime);

        transform.LookAt(rotateto);
    }

    
}
