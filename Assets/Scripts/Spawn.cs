using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawn : MonoBehaviour
{
    public GameObject Hoop;
    public GameObject GoldHoop;
    GameObject ball;
    // Start is called before the first frame update
    [SerializeField]    //to control variable
    float speed = 8;   //help test seamlessly; can also use decimals
    [SerializeField]
    int minHeight = 3;
    [SerializeField]
    int maxHeight = 5;
    [SerializeField]
    int chances = 12;
    void Start()
    {
        ball = GameObject.Find("Sphere");
        int x = 0, y = 0, rand = 1;
        for (int i=10; i<=1000; i+=10)
        {
            if(rand%chances==0)
                    Instantiate(GoldHoop, new Vector3(x, y, i), new Quaternion()); //special gold hoop - ideally earn more points
            else Instantiate(Hoop, new Vector3(x, y, i), new Quaternion());
            x = Random.Range(-5, 5);
            y = Random.Range(minHeight, maxHeight);
            rand++;
        }
    }

    // Update is called once per frame
    void Update()
    {
        //transform.position = new Vector3(0, 5, ball.transform.position.z);
    }
}
