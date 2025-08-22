using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnableChildOnEvent : MonoBehaviour
{
    public virtual void RunEnable()
    {
        transform.GetChild(0).gameObject.SetActive(true);
    }

	public virtual void RunDisable()
    {
        transform.GetChild(0).gameObject.SetActive(false);
    }
}
