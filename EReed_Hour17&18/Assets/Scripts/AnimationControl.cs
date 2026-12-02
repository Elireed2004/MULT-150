using UnityEngine;

public class AnimationControl : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    private Animator anim;

    void Start()
    {
        // Get a reference to the animator
        anim = GetComponent<Animator>();
    }
    void Update()
    {
        anim.SetFloat("Speed", Input.GetAxis("Vertical"));
        anim.SetFloat("Direction", Input.GetAxis("Horizontal"));
    }
}