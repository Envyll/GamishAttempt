using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartDealogue : MonoBehaviour
{
    public DialogueControl control;

    void Start()
    {
        if (SaveSystem.SaveData is null)
        {
            control.RunEnable();
            control.Activate(Replicas());
        }
    }

	private IEnumerator<(string, string)> Replicas()
	{
        yield return ("Я", "И где я?");
	}
}
