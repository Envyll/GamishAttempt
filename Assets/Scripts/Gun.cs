using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gun : MonoBehaviour
{
    Animator animator;

	private void Start()
	{
		animator = GetComponent<Animator>();
	}

	public void Run(RunOnPress obj)
    {
        if (obj is null or Wall)
        {
            animator.SetTrigger("Shoot");
        }
    }
}
