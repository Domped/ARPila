using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwipeRot : MonoBehaviour
{


    public GameObject pila;
    public GameObject bbx;
    public bool clickIsBlocked = false;
    // Update is called once per frame

    public Animator an;
    public bool isOpen = false;

    void Update()
    {
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Moved)
        {
            Vector2 touchDeltaPosition = Input.GetTouch(0).deltaPosition;
            //transform.Translate(-touchDeltaPosition.x * speed, -touchDeltaPosition.y * speed, 0);
            //tx.text = touchDeltaPosition.ToString();
          //  float a = 10f;
           // pila.transform.Rotate( 0,a * 0.25f, 0, Space.Self);
            if (Reference.In.status == 1) pila.transform.Rotate(0, -touchDeltaPosition.x* 0.20f,  0, Space.Self);
            if (Reference.In.status == 2) pila.transform.Rotate(0, +touchDeltaPosition.y* 0.20f, 0, Space.Self);
            if (Reference.In.status == 3) pila.transform.Rotate(0, -touchDeltaPosition.y* 0.20f, 0, Space.Self);



            //pila.transform.Rotate(-touchDeltaPosition.y * 0.20f, 0,  0,  Space.Self);
            /*
            pila.transform.localEulerAngles = new Vector3(
                pila.transform.localEulerAngles.x + touchDeltaPosition.x * 0.25f,
                pila.transform.localEulerAngles.y,
                pila.transform.localEulerAngles.z
                ); */
            return;
        }


        if (clickIsBlocked) return;



        for (int i = 0; i < Input.touchCount; i++)
        {



        // The pos of the touch on the screen
        Vector2 vTouchPos = Input.GetTouch(0).position;

        // The ray to the touched object in the world
        Ray ray = Camera.main.ScreenPointToRay(vTouchPos);

        // Your raycast handling
        RaycastHit hit;





            // The pos of the touch on the screen
            vTouchPos = Input.GetTouch(i).position;

            // The ray to the touched object in the world
            ray = Camera.main.ScreenPointToRay(vTouchPos);

            // Your raycast handling
            if (Physics.Raycast(ray.origin, ray.direction, out hit))
            {

                //bbx.SetActive(!bbx.activeSelf);
                clickIsBlocked = true;
                Invoke("unblockClick", 1f);



                if (isOpen == false)
                {
                    isOpen = true;
                    an.SetTrigger("_otevreni");
                }
                else
                {
                    isOpen = false;
                    an.SetTrigger("_zavreni");
                }




            }
        }





    }


    void unblockClick()
    {
        clickIsBlocked = false;
    }

}
