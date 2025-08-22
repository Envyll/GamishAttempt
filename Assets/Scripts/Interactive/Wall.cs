using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wall : RunOnPress
{
	public override void Run()
	{
		gameObject.SetActive(false);
	}
}
