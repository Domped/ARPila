using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackBtn : MonoBehaviour
{

    public GameObject dialog;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) { showExitDialog(); }
    }


    public void showExitDialog()
    {
        dialog.SetActive(true);
    }

    public void exitApp()
    {
        Application.Quit();
        //System.Diagnostics.Process.GetCurrentProcess().Kill();
    }


    void Awake()
    {
        //Input.backButtonLeavesApp = true;
    }
}
