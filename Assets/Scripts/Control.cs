using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Control : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //move the ball
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) //up
        {
            transform.Translate(new Vector3(0, 1, 0)*Time.deltaTime*4);
        }
        if(Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) //left
        {
            transform.Translate(new Vector3(-1, 0, 0) * Time.deltaTime * 4);
        }
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) //right
        {
            transform.Translate(new Vector3(1, 0, 0) * Time.deltaTime *4);
        }
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) //down
        {
            transform.Translate(new Vector3(0, -1, 0) * Time.deltaTime * 4);
        }
    }
}
