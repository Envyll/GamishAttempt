using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gate : RunOnPress
{
	public Player player;
	public Transform destination;
	public GameObject[] objectsToVanish;

	private void Start()
	{

		if (SaveSystem.SaveData is not null && SaveSystem.SaveData.stage == 1)
		{
			player.jumpHeight = 1;
			player.speed = 4;
			player.speedup = 1.5f;
			destination.parent = player.transform;
		}
		if (SaveSystem.SaveData is not null && SaveSystem.SaveData.stage != 0)
			foreach (var obj in objectsToVanish)
				obj.SetActive(false);
		

	}

	public override void Run()
	{
		player.Controller.enabled = false;
		player.transform.position = destination.position;
		player.Controller.enabled = true;
		SaveSystem.SaveData.player_position = player.transform.position;
		SaveSystem.SaveData.stage = 1;
		player.transform.rotation = Quaternion.identity;
		player.jumpHeight = 1;
		player.speed = 4;
		player.speedup = 1.5f;
		destination.parent = player.transform;
		foreach (var obj in objectsToVanish)
			obj.SetActive(false);
		SaveSystem.Save();
	}
}
