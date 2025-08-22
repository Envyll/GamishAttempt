using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;
using Replicas = System.Collections.Generic.IEnumerator<(string, string)>;

public class PersicsDialogue : RunOnPress
{
	
	public DialogueControl control;
	public Transform[] platforms;

	Animator animator;
	bool already;
	Vector3 _position_of_mine;

	public void Start()
	{

		animator = GetComponent<Animator>();
		if (SaveSystem.SaveData is null)
		{
			foreach (var platform in platforms)
			{
				platform.Translate(0, -5, 0);
			}
		}
		else transform.Translate(0, -10, 0);
		_position_of_mine = transform.position;
	}

	public override void Run()
	{
		control.RunEnable();
		control.Activate(Replicas());

	}

	private Replicas Replicas()
	{
		if (!already)
		{
			animator.SetBool("Speaking", true);
			yield return ("Кто-то", "Привет!");
			animator.SetBool("Speaking", false);
			yield return ("Я", "…Ты кто?!");
			animator.SetBool("Speaking", true);
			yield return ("Кто-то", "Я это я!");
			animator.SetBool("Speaking", false);
			yield return ("Я", "Ладно… Не важно…       \nЧто ты тут делаешь и где мы вообще?");
			animator.SetBool("Speaking", true);
			yield return ("Кто-то", "Не знаю… Мир всегда был таким… Ну, хотя я слышала от мудреца на горе, что раньше всё было позеленее, но он тот ещё врушка.");
			yield return ("Кто-то", "Путь здесь один так что ты легко до него доберёшься.");
			StartCoroutine(DoHiding());
			animator.SetBool("Speaking", false);
			yield return ("Я", "Попытаюсь… Стоп, при чём тут мир?!");
			animator.SetBool("Speaking", true);
			yield return ("Кто-то", "Ничего не знаю, бай-бай!");
			animator.SetBool("Speaking", false);
			yield return ("Я", "…");
			yield return ("Я", "Блин, мне хотелось узнать больше!");

			StartCoroutine(ComeBackPlatforms());
			already = true;
			SaveSystem.Save(new() { player_position = _position_of_mine });
		}
		else
			yield return ("Кто-то", "...........");



	}

	private IEnumerator DoHiding()
	{
		while (transform.position.y > -10)
		{
			yield return new WaitForFixedUpdate();
			transform.Translate(Time.fixedDeltaTime * Vector3.down);
		}
	}

	private IEnumerator ComeBackPlatforms()
	{
		foreach (var platform in platforms)
		{
			StartCoroutine(ComeBackOnePlatform(platform));
			yield return new WaitForSeconds(1);
		}
	}

	private IEnumerator ComeBackOnePlatform(Transform t)
	{
		var pos = t.position.y;
		while (t.position.y < pos+ 5)
		{
			yield return new WaitForFixedUpdate();
			t.Translate(Time.fixedDeltaTime * Vector3.up);
		}

	}
}
