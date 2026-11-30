using UnityEngine;

public class AnimationControl : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    private Animator anim;

    private void Start()
    {
        anim = GetComponent<Animator>();
    }

    private void Update()
    {
        float verticalInput = Input.GetAxis("Vertical");
        float horizontalInput = Input.GetAxis("Horizontal");

        Vector3 movement = new Vector3(horizontalInput, 0f, verticalInput);

        if (movement.magnitude > 1f)
        {
            movement.Normalize();
        }

        transform.Translate(moveSpeed * Time.deltaTime * movement, Space.World);

        if (anim != null)
        {
            anim.SetFloat("Speed", verticalInput);
            anim.SetFloat("Direction", horizontalInput);
        }
    }
}
            