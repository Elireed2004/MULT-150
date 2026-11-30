using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewcontrolsLamp: MonoBehaviour
{
    private Animator animator;

    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (animator == null)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.A))
        {
            animator.SetTrigger("Scale");
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            animator.SetTrigger("Rotation");
        }

        if (Input.GetKeyDown(KeyCode.D))
        {
            animator.SetTrigger("Hover");
        }
    }
}

