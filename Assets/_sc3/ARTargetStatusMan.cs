using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ARTargetStatusMan : MonoBehaviour
{

    public bool firstRunE = true;
    public bool firstRunD = true;

    public GameObject greenGo;
    public GameObject greenGo2;
    public GameObject greenGo3;

    public string typZnacky;

    public jd.ImageTargetController itc;

    private void OnEnable()
    {
        if (firstRunE) 
        {
            firstRunE = false;
            return;
        }
        Debug.Log("ON---------------------");
        itc._OnFound();
        //Invoke("onFound2", 0.1f);
    }

    private void OnDisable()
    {
        if (firstRunD)
        {
            firstRunD = false;
            return;
        }
        Debug.Log("OFF---------------------");
        itc._OnLost();
    }

    void onFound2() 
    {
        itc._OnFound();


    }

    private void Awake()
    {
        itc = GetComponent<jd.ImageTargetController>();
    }

    // Start is called before the first frame update
    void Start()
    {
         //itc = GetComponent<jd.ImageTargetController>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
