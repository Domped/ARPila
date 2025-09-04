using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using easyar;


public class ARSwitcher : MonoBehaviour
{

    public ARSession arc;



    public void ArOn()
    {
        arc.unPause();
        //arc.enabled = true;
    }

    public void ArOff()
    {
        arc.pause();
        //arc.enabled = false;
    }





    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
