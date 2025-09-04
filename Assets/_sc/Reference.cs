using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Reference : Singleton<Reference>
{
    //------------------------------------------------------------------
    public static Reference Instance
    {
        get { return ((Reference)instance); }
        set { instance = value; }
    }
    public static Reference In
    {
        get { return ((Reference)instance); }
        set { instance = value; }
    }
    //------------------------------------------------------------------


    public GameObject r1;
    public GameObject r2;
    public GameObject r3;
    public GameObject r4;

    public GameObject red;
    public GameObject green;

    public GameObject red2;
    public GameObject green2;

    public GameObject red3;
    public GameObject green3;

    public GameObject red4;
    public GameObject green4;

    public GameObject gray;
    public GameObject gray2;
    public GameObject gray3;

    public GameObject hand;
    public GameObject hand2;
    public GameObject hand3;

    public int status;

    public bool isPauseActive = false;


    public bool showHand = true;

    public void onFound()
    {
        r1.SetActive(false);
        r2.SetActive(false);
        r3.SetActive(false);
        r4.SetActive(false);

        allButtonsGreenON();
        /*
        red.SetActive(false);
        green.SetActive(true);

        red2.SetActive(false);
        green2.SetActive(true);

        red3.SetActive(false);
        green3.SetActive(true);

        red4.SetActive(false);
        green4.SetActive(true);
        */
    }
    public void onLost()
    {
        r1.SetActive(true);
        r2.SetActive(true);
        r3.SetActive(true);
        r4.SetActive(true);

        allButtonsGrayON();

        /*
        red.SetActive(true);
        green.SetActive(false);

        red2.SetActive(true);
        green2.SetActive(false);

        red3.SetActive(true);
        green3.SetActive(false);

        red4.SetActive(true);
        green4.SetActive(false);
        */

    }

    public void onPause()
    {
        allButtonsRedON();
    }




    // Start is called before the first frame update
    void Start()
    {
        handOff();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void allButtonsOff()
    {
        red.SetActive(false);
        green.SetActive(false);

        red2.SetActive(false);
        green2.SetActive(false);

        red3.SetActive(false);
        green3.SetActive(false);

        red4.SetActive(false);
        green4.SetActive(false);

        gray.SetActive(false);
        gray2.SetActive(false);
        gray3.SetActive(false);
    }

    public void allButtonsGrayON()
    {
        allButtonsOff(); 
        gray.SetActive(true);
        gray2.SetActive(true);
        gray3.SetActive(true);

    }
    public void allButtonsGreenON()
    {
        allButtonsOff();
        green.SetActive(true);
        green2.SetActive(true);
        green3.SetActive(true);
        green4.SetActive(true);

        isPauseActive = false;

    }
    public void allButtonsRedON()
    {
        allButtonsOff();
        red.SetActive(true);
        red2.SetActive(true);
        red3.SetActive(true);
        red4.SetActive(true);

        isPauseActive = true;

    }


    public void handOff()
    {
        hand.SetActive(false);
        hand2.SetActive(false);
        hand3.SetActive(false);
    }

    public void handOn()
    {
        hand.SetActive(true);
        hand2.SetActive(true);
        hand3.SetActive(true);
    }



}
