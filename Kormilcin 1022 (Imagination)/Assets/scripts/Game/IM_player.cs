using UnityEngine;

public class IM_player : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 5f;
    public float sprintSpeed = 10f;
    public float gravity = 9.81f;

    public float jumpForce = 5f;//
    public Transform groundCheck; // Точка проверки земли
    public LayerMask groundLayer;//

    private Rigidbody rb;
    private Vector3 moveInput;
    private bool isSprinting;
    private bool isGrounded;//

    void Start()
    {
        // Получаем доступ к компоненту Rigidbody
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

    void Update()
    {
        // Считываем нажатия клавиш (WASD или стрелки)
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        // Удерживание Shift для бега
        isSprinting = Input.GetKey(KeyCode.LeftShift);
        float currentSpeed = isSprinting ? sprintSpeed : walkSpeed;

        // Вычисляем вектор движения относительно направления камеры
        Transform camTransform = Camera.main.transform;
        Vector3 forward = camTransform.forward;
        Vector3 right = camTransform.right;

        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        moveInput = (forward * moveZ + right * moveX).normalized * currentSpeed;
    }

    void FixedUpdate()
    {
        // Перемещаем персонажа с помощью физики
        Vector3 targetVelocity = new Vector3(moveInput.x, rb.linearVelocity.y, moveInput.z);
        rb.linearVelocity = targetVelocity;


    }

    // Базовая проверка касания земли
    private bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, 0.1f);
    }
}