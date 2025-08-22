using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FoxDialogue : RunOnPress
{
	public DialogueControl control;


	private uint num;

	private void Start()
	{
		if (SaveData.Value != null)
			num = SaveData.Value.fox_dialogue_progress;
	}

	public override void Run()
	{
		control.EnableAndActivate(Replicas());
	}

	private IEnumerator<(string, string)> Replicas()
	{
		switch (num)
		{
			case 0:
				yield return ("Мудрец", "Называй меня мудрец в лесу.");
				yield return ("Я", "Я ищу мудреца на горе, ты мне не нужен.");

				break;
			case 1:
				yield return ("Мудрец", "Весь мир…           \nэто протухшая сметана.");
				yield return ("Мудрец", "А ты в нём пакет от неё.");
				yield return ("Я", "Мне без разницы.");

				break;
			case 2:
				yield return ("Мудрец", "Чтобы найти мудреца на горе, тебе нужно найти гору.");
				var default_delay = control.charDelay;
				control.charDelay = 0.2f;
				yield return ("Мудрец", "………………………Или не нужно.");
				control.charDelay = default_delay;
				yield return ("Я", "Да-да, спасибо, ага!");

				break;
			default:
				yield return ("", "Вы не хотите с этим разговаривать.");
				break ;
		}
		++num;
		SaveData.Value.fox_dialogue_progress = num;
		SaveSystem.Save();
	}
}
