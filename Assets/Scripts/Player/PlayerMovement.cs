using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
	private int walkFrame;
    private Vector2 moveInput;

	[SerializeField] private GameObject cameraf;
    [SerializeField] private float speed = 5f;
    private Rigidbody2D rb;
	private SpriteRenderer spr;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
		spr = GetComponent<SpriteRenderer>();
    }


    private void FixedUpdate()
    {
        rb.linearVelocity = moveInput * speed;

		if (rb.linearVelocity.sqrMagnitude > 0.01f) 
			spr.flipX = 14 > (walkFrame++ % 30);
    }

    public void Move(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }
}
