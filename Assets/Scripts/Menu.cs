using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Menu : MonoBehaviour
{
    public GameObject menu;
    bool isPlaying;

    public bool IsPlaying //property
    {
        get { return isPlaying; }
        set { isPlaying = value; }
    }
    // Start is called before the first frame update
    void Start()
    {
        IsPlaying = true;
        menu.SetActive(!IsPlaying);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) //get key can be held, get key down needs release
        {
            IsPlaying = !IsPlaying;
            menu.SetActive(!IsPlaying);
            
        }
    }

    public void Quit()
    {
        //UnityEditor.EditorApplication.isPlaying = false;
        Application.Quit();

    }
}
