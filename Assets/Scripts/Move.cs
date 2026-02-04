using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Move : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField]
    float speed=8;
    void Start()
    {
        
    }

    // Update is called once per frame ** why its so fast!! ** also depends on how advanced monitor is
    void Update()
    {                                          //| NECESSARY  |
        transform.Translate(new Vector3(0, 0, 1)*Time.deltaTime*speed); //move forward in z direction // doesnt need if else bc cam moving on its own
                                                                        //make it depend on time rather than fps // moves every second rather than every frame

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) //up
        {
            transform.Translate(new Vector3(0, 1, 0) * Time.deltaTime * (speed/2));
        }
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) //left
        {
            transform.Translate(new Vector3(-1, 0, 0) * Time.deltaTime * (speed / 2));
        }
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) //right
        {
            transform.Translate(new Vector3(1, 0, 0) * Time.deltaTime * (speed / 2));
        }
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) //down
        {
            transform.Translate(new Vector3(0, -1, 0) * Time.deltaTime * (speed / 2));
        }


















    }
}
