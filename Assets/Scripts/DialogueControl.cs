using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;

using Replicas = System.Collections.Generic.IEnumerator<(string, string)>; 

public class DialogueControl : EnableChildOnEvent
{
	public float charDelay = 0.03f;
	public Player player;

	private Replicas _actions;
	private bool _enabled;

	private TextMeshProUGUI _title_text;
	private TextMeshProUGUI _dialogue_text;
	private Coroutine _typing_coroutine;
	private bool _is_typing;
	private bool _skip;

	private void Start()
	{
		_title_text = transform.GetChild(0).Find("Title").GetComponent<TextMeshProUGUI>();
		_dialogue_text = transform.GetChild(0).Find("Text").GetComponent<TextMeshProUGUI>();
	}

	public void ShowLine(string speaker, string line)
	{
		if (_typing_coroutine != null)
			StopCoroutine(_typing_coroutine);

		_title_text.text = speaker;
		_typing_coroutine = StartCoroutine(TypeLine(line));
	}

	private IEnumerator TypeLine(string line)
	{
		_is_typing = true;
		_skip = false;
		_dialogue_text.text = "";

		foreach (char c in line)
		{
			if (_skip)
			{
				_dialogue_text.text = line;
				break;
			}

			_dialogue_text.text += c;
			yield return new WaitForSeconds(charDelay);
		}

		_is_typing = false;
	}

	void Update()
	{
		if (_enabled && (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Mouse0)))
		{
			if (_is_typing)
				_skip = true;
			else
				ContinueDialogue();
		}
	}

	private void ContinueDialogue()
	{
		Debug.Log("Продолжить диалог");
		bool has = _actions.MoveNext();
		if (!has) { RunDisable(); return; }

		var (title, text) = _actions.Current;
		if (title != null) 
			ShowLine(title, text);
	}

	public override void RunDisable()
	{
		_enabled = false;
		Cursor.lockState = CursorLockMode.Locked;
		player.enabled = true;
		base.RunDisable();
	}

	public override void RunEnable()
	{
		_enabled = true;
		Cursor.lockState = CursorLockMode.Confined;
		player.enabled = false;
		base.RunEnable();
	}

	public void Activate(Replicas replicas)
	{
		_actions = replicas;
		ContinueDialogue();
	}

	public void EnableAndActivate(Replicas replicas)
	{
		RunEnable();
		Activate(replicas);
	}
}