using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class rot : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, Time.deltaTime*30f, 0);
        //transform.eulerAngles = new Vector3(transform.eulerAngles.x+1f, transform.eulerAngles.y, transform.eulerAngles.z);
    }
}
