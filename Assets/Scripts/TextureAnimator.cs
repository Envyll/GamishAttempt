using UnityEngine;

public class TextureAnimator : MonoBehaviour
{
	public int frameCount = 4;
	public float frameRate = 10f;

	private float _current_offset;
	private float _timer;
	private float _frame_width;
	private Renderer _renderer;

	void Start()
	{
		_frame_width = 1f / frameCount;
		_renderer = GetComponent<Renderer>();
	}

	void Update()
	{
		_timer += Time.deltaTime;
		if (_timer >= 1f / frameRate)
		{
			_timer -= 1f / frameRate;
			_current_offset = (_current_offset + _frame_width) % 1;

			

			_renderer.material.mainTextureOffset = _current_offset * Vector2.right;
		}
	}
}