using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door : RunOnTouch
{
	public DialogueControl control;
	public override void Run(Player p)
	{
		control.EnableAndActivate(Replicas());
	}

	private IEnumerator<(string, string)> Replicas()
	{
		yield return ("лш","ъ дюкэье сфе ме опхдслюк");
	}
}
