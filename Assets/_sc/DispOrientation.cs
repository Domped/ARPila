using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//using UnityEngine.UI;


public class DispOrientation : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    public int status = 1;
    public GameObject LL;//2
    public GameObject LR;//3
    public GameObject P;//1
    public GameObject PUD;//1

    public GameObject HP;
    public GameObject HLL;
    public GameObject HLP;

    private Vector3 touchPosition;

    //public Text tx;
    public GameObject pila;
    // Update is called once per frame

    int citac = 0;

    void Update()
    {

        citac++;

        if (citac < 20) return;

        citac = 0;

       // return;

        if (Input.deviceOrientation == DeviceOrientation.LandscapeLeft)
        {
            UseLandscapeLeftLayout();
        }
        if (Input.deviceOrientation == DeviceOrientation.LandscapeRight)
        {
            UseLandscapeRightLayout();
        }
        else if (Input.deviceOrientation == DeviceOrientation.Portrait)
        {
            UsePortraitLayout();
        }
        else if (Input.deviceOrientation == DeviceOrientation.PortraitUpsideDown)
        {
            UsePortraitUpsideDownLayout();
        }

        //Debug.Log(Input.touchCount);
        /*
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            tx.text = "sssss";
        }
        */

        //tx.text = "";

        /*
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            touchPosition = Camera.main.ScreenToWorldPoint(touch.position);
            touchPosition.z = 0;

            tx.text = touchPosition.ToString();

            //Vector2 v = new Vector2()



        }
        */
        //float a = 10f;
        // pila.transform.Rotate( 0,a * 0.25f, 0, Space.Self);

        return;


        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Moved)
        {
            Vector2 touchDeltaPosition = Input.GetTouch(0).deltaPosition;
            //transform.Translate(-touchDeltaPosition.x * speed, -touchDeltaPosition.y * speed, 0);
            //tx.text = touchDeltaPosition.ToString();
          //  float a = 10f;
           // pila.transform.Rotate( 0,a * 0.25f, 0, Space.Self);
            if (status == 1) pila.transform.Rotate(0, -touchDeltaPosition.x * 0.20f,  0, Space.Self);
            if (status == 2) pila.transform.Rotate(0, +touchDeltaPosition.y * 0.20f, 0, Space.Self);
            if (status == 3) pila.transform.Rotate(0, -touchDeltaPosition.y * 0.20f, 0, Space.Self);



            //pila.transform.Rotate(-touchDeltaPosition.y * 0.20f, 0,  0,  Space.Self);
            /*
            pila.transform.localEulerAngles = new Vector3(
                pila.transform.localEulerAngles.x + touchDeltaPosition.x * 0.25f,
                pila.transform.localEulerAngles.y,
                pila.transform.localEulerAngles.z
                ); */

        }





    }



    void UseLandscapeLeftLayout()
    {
        allOff();
        LL.SetActive(true);
        HLL.SetActive(true);
        Reference.In.status = 2;
    }

    void UseLandscapeRightLayout()
    {
        allOff();
        LR.SetActive(true);
        HLP.SetActive(true);
        Reference.In.status = 3;
    }

    void UsePortraitLayout()
    {

        allOff();
        P.SetActive(true);
        HP.SetActive(true);
        Reference.In.status = 1;
    }

    void UsePortraitUpsideDownLayout()
    {
        allOff();
        PUD.SetActive(true);
        HP.SetActive(true);
        Reference.In.status = 1;
    }

    void allOff()
    {
        LL.SetActive(false);
        LR.SetActive(false);
        P.SetActive(false);
        PUD.SetActive(false);

        HP.SetActive(false);
        HLL.SetActive(false);
        HLP.SetActive(false);

    }

}
