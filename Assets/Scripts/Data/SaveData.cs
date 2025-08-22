using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public class SaveData{
	public Vector3 player_position;

	public uint book_dialogue_progress;
	public uint workbench_dialogue_progress;
	public uint fox_dialogue_progress;

	public uint stage;



	public static SaveData Value => SaveSystem.SaveData;
}

