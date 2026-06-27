using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class EditorPlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float gravity = -9.81f;

    private CharacterController _controller;
    private float _verticalVelocity;

    private void Start()
    {
        _controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        // Horizontal movement
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 move = transform.right * h + transform.forward * v;

        // Gravity
        if (_controller.isGrounded)
            _verticalVelocity = -1f; // small downward force to keep grounded
        else
            _verticalVelocity += gravity * Time.deltaTime;

        move.y = _verticalVelocity;

        _controller.Move(move * moveSpeed * Time.deltaTime);
    }
}