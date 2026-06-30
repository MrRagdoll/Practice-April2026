using UnityEngine;
using UnityEngine.InputSystem;

public class IM_cameraFPS : MonoBehaviour
{
	public float sensitivity = 350f; // Чувствительность мыши
	public Transform playerBody; // Родительский объект игрока
	private float xRotation = 0f;
	private float yRotation = 0f;

	void Start()
	{
		if (PlayerPrefs.HasKey("MouseSensitivityPreference"))
            sensitivity = PlayerPrefs.GetInt("MouseSensitivityPreference");
		Cursor.lockState = CursorLockMode.Locked;
	}

	void Update()
	{
		// Получаем значения осей мыши и умножаем на чувствительность
		float mouseX = Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime;
		float mouseY = Input.GetAxis("Mouse Y") * sensitivity * Time.deltaTime;

		// Вращаем камеру вверх/вниз
		xRotation -= mouseY;
		xRotation = Mathf.Clamp(xRotation, -90f, 90f);
		yRotation += mouseX;

		transform.localRotation = Quaternion.Euler(xRotation, yRotation, 0f);

		// Вращаем тело персонажа влево/вправо
		playerBody.Rotate(Vector3.forward * mouseX);
	}
}
