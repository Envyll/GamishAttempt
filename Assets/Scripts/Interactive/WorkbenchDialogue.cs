using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorkbenchDialogue : RunOnPress
{
	public DialogueControl control;


	private uint num;

	private void Start()
	{
		if (SaveData.Value != null)
			num = SaveData.Value.workbench_dialogue_progress;
	}

	public override void Run()
	{
		control.EnableAndActivate(Replicas());
	}

	private IEnumerator<(string, string)> Replicas()
	{
		switch(num)
		{
			case 0:
				yield return ("Я", "Красивый сосуд для сладких воспоминаний");

				break;
			case 1:
				yield return ("Сосуд", "Доброе утро");
				yield return ("Я", "Ох, такой очаровательный! <3          \nИ тебе доброе! Как спалось?");
				yield return ("Сосуд", "Живёшенек-поживёшенек");
				yield return ("Я", "До чего же замечательно и очаровательно!");
				yield return ("Я", "Сам я тоже вот тут хочу-брожу да в лес не попаду и гору не увижу…");
				yield return ("Я", "Представляешь?");
				yield return ("Сосуд", "Ага. Поброди туда-сюда и увидишь лестницу. Вдоль неё иди — и открытие найди.");
				break;
			case 2:
				yield return ("Сосуд", "Желаю тебе счастливого пути");
				yield return ("Я", "Что же, пока, сладенькая булочка!");
				yield return ("Сосуд", "До вчера, добренький спасатель");
				break ;
			default:
				if (num % 2 == 0)
				{
					yield return ("", "Взгляд на эту вещь вызывает у вас воодушевление.");
				}
				else
				{
					yield return ("", "Не хочется ли вам это затискать?");
				}
				break;
		}
		++num;
		SaveData.Value.workbench_dialogue_progress = num;
		SaveSystem.Save();
	}
}
