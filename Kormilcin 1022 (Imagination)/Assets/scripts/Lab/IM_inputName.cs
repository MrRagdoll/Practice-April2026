using UnityEngine;
using TMPro;

public class IM_inputName : MonoBehaviour
{
    public TMP_InputField inputField; 
    
    public GameObject playerName;

    private void Start()
    {
        // Автоматически находим компонент, если он на том же объекте
        if (inputField == null) inputField = GetComponent<TMP_InputField>();

        // Подписываемся на событие завершения ввода (нажатие Enter)
        inputField.onEndEdit.AddListener(delegate { ReadNameInput(); });
    }

    public void ReadNameInput()
    {
        // Проверяем, не ввел ли игрок пустую строку
        if (string.IsNullOrWhiteSpace(inputField.text))
        {
            Debug.LogWarning("Имя не может быть пустым!");
            return;
        }
        playerName.GetComponent<IM_createPrefab_Char>().name = inputField.text;
        Debug.Log("Привет, " + playerName);
    }
}
