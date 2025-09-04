using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Warning : MonoBehaviour
{

    int citac = 0;
    public GameObject btn;
    public GameObject txt;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        citac++;
        if (citac == 40)
        {
            txt.SetActive(false);
            btn.SetActive(true);
        }
    }
}
