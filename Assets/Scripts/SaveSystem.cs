using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System;


public static class SaveSystem
{
	private static readonly string savePath = Application.persistentDataPath + "/save.json";

	public static SaveData SaveData { get; private set; }

	public static void Save(SaveData data)
	{
		SaveData = data;
		string json = JsonUtility.ToJson(data, prettyPrint: true);
		File.WriteAllText(savePath, json);
	}

	public static void Save()
	{
		string json = JsonUtility.ToJson(SaveData, prettyPrint: true);
		File.WriteAllText(savePath, json);
	}

	public static SaveData Load()
	{
		if (SaveData is not null) return SaveData;
		if (!File.Exists(savePath)) return null;

		string json = File.ReadAllText(savePath);
		SaveData = JsonUtility.FromJson<SaveData>(json);
		return SaveData;
	}

	public static void Delete()
	{
		if (File.Exists(savePath))
			File.Delete(savePath);
		SaveData = null;
	}
}
