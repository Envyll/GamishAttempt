using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class HPControl : MonoBehaviour
{
	[Header("Настройки здоровья")]
	public float maxHp = 100f;
	public float damageCooldown = 0.5f;

	[Header("События")]
	public UnityEvent onDeath;
	public UnityEvent<float> onTakeDamage;
	public UnityEvent<float> onHeal;
	public UnityEvent<float, float> onHPChange;

	private float _current_hp;
	private bool _is_dead = false;
	private float _last_damage_time = -Mathf.Infinity;

	public bool IsDead => _is_dead;
	public float CurrentHp => _current_hp;

	void Start()
	{
		_current_hp = maxHp;
	}

	public void TakeDamage(float amount)
	{
		if (_is_dead) return;

		if (Time.time < _last_damage_time + damageCooldown)
			return;

		_last_damage_time = Time.time;

		_current_hp -= amount;
		_current_hp = Mathf.Clamp(_current_hp, 0f, maxHp);

		onTakeDamage?.Invoke(amount);
		onHPChange?.Invoke(_current_hp, maxHp);

		if (_current_hp <= 0f)
		{
			Die();
		}
	}

	public void Heal(float amount)
	{
		if (_is_dead) return;

		_current_hp += amount;
		_current_hp = Mathf.Clamp(_current_hp, 0f, maxHp);

		onHeal?.Invoke(amount);
		onHPChange?.Invoke(_current_hp, maxHp);
	}

	public void Kill()
	{
		if (_is_dead) return;

		_current_hp = 0f;
		onHPChange?.Invoke(0f, maxHp);
		Die();
	}

	private void Die()
	{
		if (_is_dead) return;

		_is_dead = true;
		Debug.Log($"{gameObject.name} погиб");
		onDeath?.Invoke();
	}

}