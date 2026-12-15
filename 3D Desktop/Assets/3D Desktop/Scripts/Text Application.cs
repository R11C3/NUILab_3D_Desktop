using System;
using UnityEngine;

public class TextApplication : T_Application
{
    public override void Activate()
    {
        Debug.Log("Activated");
        buttonHolder.SetActive(true);
        GetComponentInChildren<AIHighlight>().SetGlow(false);
    }

    public override void Deactivate()
    {
        Debug.Log("DeActivated");
        buttonHolder.SetActive(false);
        GetComponentInChildren<AIHighlight>().SetGlow(false);
    }
}
