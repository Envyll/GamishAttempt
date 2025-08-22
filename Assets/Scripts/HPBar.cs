using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RawImage))]
public class HPBar : MonoBehaviour
{
	public Color fullColor = Color.green;
	public Color lowColor = Color.red;
	public float smoothTime = 0.15f;

	private RectTransform _bar_rect;
	private RectTransform _parent_rect;

	private float _target_fill = 1f;
	private float _current_width;
	private float _velocity = 0f;
	private RawImage _image;

	void Awake()
	{
		_bar_rect = GetComponent<RectTransform>();
		_parent_rect = transform.parent.GetComponent<RectTransform>();
		_image = GetComponent<RawImage>();
		_current_width = _parent_rect.rect.width;
	}

	void Update()
	{
		float target_width = _parent_rect.rect.width * _target_fill;

		_current_width = Mathf.SmoothDamp(
			_current_width, target_width,
			ref _velocity, smoothTime
		);

		Vector2 size = _bar_rect.sizeDelta;
		size.x = _current_width;
		_bar_rect.sizeDelta = size;

		_image.color = Color.Lerp(lowColor, fullColor, _target_fill);
	}

	public void SetValue(float value, float max)
	{
		_target_fill = value / max;
	}
}
