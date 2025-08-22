using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(CharacterController), typeof(HPControl))]
public class Player : MonoBehaviour
{
	[Header("Настройки передвижения")]
	public float jumpHeight = 2;
	public float speed = 5, speedup = 2, sensitivity = 2;

	[Header("События")]
	public UnityEvent<RunOnPress> OnInteraction;

	Transform _camera_transform;
	Vector3 _velocity;
	float _gravity;
	float _vertical_rotation;

	public HPControl HPControl { get; private set; }
	public CharacterController Controller { get; private set; }

	private void Awake()
	{
		SaveSystem.Load();
		Controller = GetComponent<CharacterController>();

		Controller.enabled = false;
		_camera_transform = Controller.transform.Find("Main Camera");
		_gravity = Physics.gravity.y;
		Cursor.lockState = CursorLockMode.Locked;
		HPControl = GetComponent<HPControl>();

		HPControl.onDeath.AddListener(Death);

		if (SaveSystem.SaveData is not null)
			transform.position = SaveSystem.SaveData.player_position;

		Controller.enabled = true;
	}

	private void Update()
	{
		//предвижение
		{
			var move = speed * (
				transform.forward * (1 + Input.GetAxis("Run") * (speedup - 1)) * Input.GetAxis("Vertical") + transform.right * Input.GetAxis("Horizontal"));

			

			var grounded = Controller.isGrounded;

			if (grounded && _velocity.y < 0)
				_velocity.y = -.5f;

			if (grounded && Input.GetButtonDown("Jump"))
				_velocity.y = Mathf.Sqrt(jumpHeight * -2f * _gravity);

			_velocity.y += _gravity * Time.deltaTime;
			Controller.Move((move + _velocity) * Time.deltaTime);
		}

		//вращение
		{
			float
				mouse_x = Input.GetAxis("Mouse X") * sensitivity,
				mouse_y = Input.GetAxis("Mouse Y") * sensitivity;

			_vertical_rotation -= mouse_y;
			_vertical_rotation = Mathf.Clamp(_vertical_rotation, -90, 90);

			_camera_transform.localEulerAngles = _vertical_rotation * Vector3.right;
			transform.Rotate(Vector3.up, mouse_x);
		}

		//Взаимодействие
		{
			if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Mouse0))
				if(Physics.Raycast(_camera_transform.position, _camera_transform.forward, out var obj, 5) 
				&& obj.transform.TryGetComponent<RunOnPress>(out var obj1))
				{
					obj1.Run();
					OnInteraction?.Invoke(obj1);
				}
				else
				{
					OnInteraction?.Invoke(null);
				}
		}
	}

	private void OnControllerColliderHit(ControllerColliderHit hit)
	{
		if (hit.transform.TryGetComponent<RunOnTouch>(out var c))
			c.Run(this);
		
	}

	private void Death()
	{
		enabled = false;
		Cursor.lockState = CursorLockMode.Confined;
	}


}
