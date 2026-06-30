using UnityEngine;

public class IM_playerMove : MonoBehaviour
{
    [Header("Параметры движения")]
    public float speed = 5f;
    public float jumpForce = 7f;

    [Header("Взаимодействие со сценой")]
    public LayerMask groundLayer;
    public Transform groundCheck;

    private Rigidbody rb;
    private Transform mainCameraTransform;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
        // Поиск камеры для привязки направления движения
        if (Camera.main != null)
        {
            mainCameraTransform = Camera.main.transform;
        }
        else
        {
            Debug.LogError("Не найдена камера с тегом MainCamera!");
        }
    }

    void Update()
    {
        // Проверка, находится ли персонаж на земле (радиус проверки 0.2f)
        if (groundCheck != null)
        {
            isGrounded = Physics.CheckSphere(groundCheck.position, 0.2f, groundLayer);
        }

        // Прыжок при нажатии Пробела
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
        }
    }

    void FixedUpdate()
    {
        // Получение ввода от клавиатуры
        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");

        // Вычисление направления движения относительно направления камеры
        Vector3 camForward = mainCameraTransform.forward;
        Vector3 camRight = mainCameraTransform.right;

        camForward.y = 0f;
        camRight.y = 0f;

        camForward.Normalize();
        camRight.Normalize();

        Vector3 moveDirection = (camForward * moveVertical + camRight * moveHorizontal).normalized;

        // Перемещение персонажа
        if (moveDirection.magnitude > 0.1f)
        {
            Vector3 targetVelocity = moveDirection * speed;
            Vector3 velocityChange = targetVelocity - new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
            rb.AddForce(velocityChange, ForceMode.VelocityChange);

            // Плавный поворот персонажа по направлению движения
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            rb.rotation = Quaternion.Slerp(rb.rotation, targetRotation, Time.fixedDeltaTime * 10f);
        }
    }
}