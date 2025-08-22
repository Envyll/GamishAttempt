using System.Collections;
using UnityEngine;


public class FinalWall: Wall
{
	public override void Run()
	{
		base.Run();
		SaveData.Value.player_position = this.transform.position + 2 * Vector3.back;
	}

}