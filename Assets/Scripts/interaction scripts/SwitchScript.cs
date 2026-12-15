using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwitchScript : MonoBehaviour, IInteractable
{

    public Light Light;

    public bool isOn = true;

    public string GetDescription()
    {
        if (isOn)
        {
            return "Turn On";
        } else
        {
            return "Turn Off";
        }
    }

    public void Interact()
    {
        if (isOn)
        {
            Light.enabled = true;

            isOn = false;

        }
        else
        {
            Light.enabled = false;

            isOn = true;
        }
    }
}
