using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BookDialogue : RunOnPress
{

	public DialogueControl control;
	public Player player;
	private uint num;

	void Start()
	{
		num = SaveData.Value?.book_dialogue_progress ?? 0;
		if (num > 2 && (SaveData.Value?.stage ?? 0) == 0) { player.jumpHeight = 5; player.speed = 7; }
	}

	public override void Run()
	{
		control.RunEnable();
		control.Activate(Dialogue());
		
	}

	private IEnumerator<(string, string)> Dialogue()
	{
		switch (num)
		{
			case 0:
			{
				yield return ("Я", "Книга…");
				yield return ("Я", "Книга это книга.");
				yield return ("Я", "Знакомая книга.");
				yield return ("Я", "Мне нравилось читать книги.");
				yield return ("Книга", "Тогда давай я тебя прочитаю!");
				yield return ("Я", "Читай меня полностью.");
				break;
			}
			case 1:
			{
				yield return ("Книга", "Вырос в благополучной-неблагополучной семье.");

				yield return ("Я", "Так!..");

				yield return ("Книга", "Нифига по жизни не смог и пошёл устроился библиотекарем");
				yield return ("Книга", "Полная бездарность!");

				yield return ("Я", "Прекрасный анализ!");

				break;
			}
			case 2:
			{
				yield return ("Книга", "Думаю, то как ты любишь спать на работе скоро заставит ---- тебя выгнать.");

				yield return ("Я", "Не сомневаюсь.");

				yield return ("Книга", "Тебе бы токарем устроится… Или дворником. Вот где не уснёшь!");

				yield return ("Я", "Здесь я тоже не думал, что смогу уснуть… Но с таким количеством посетителей… Надеюсь нас скоро не закроют.");

				yield return ("Книга", "Ну раз не можешь спать, то прыгай!");

				player.jumpHeight = 5; player.speed = 7;
				SaveData.Value.player_position = transform.position + new Vector3 (2, 0);

				break;
			}
			default:
			{
				yield return ("Книга", "………………………");
				yield return ("Я", "…………………………………………");

				break;
			}
		}
		++num;
		SaveSystem.SaveData.book_dialogue_progress = num;
		SaveSystem.Save();
	}
}
