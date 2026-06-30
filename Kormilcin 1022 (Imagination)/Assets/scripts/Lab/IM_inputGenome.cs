using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class IM_inputGenome : MonoBehaviour
{
    public Dropdown charFather;
    public Dropdown charMother;
    public int selectedIndex1;
    public string selectedText1;
    public int selectedIndex2;
    public string selectedText2;
    
    public GameObject charData;

    private void Start()
    {
        // Добавляем слушатель, который срабатывает при выборе нового элемента
        charFather.onValueChanged.AddListener(OnDropdownValueChanged1);
        charMother.onValueChanged.AddListener(OnDropdownValueChanged2);
        
    }

    void OnDropdownValueChanged1(int index)
    {
        // 1. Записываем индекс выбранного элемента (0, 1, 2...)
        selectedIndex1 = index;

        // 2. Записываем сам текст выбранного элемента
        selectedText1 = charFather.options[index].text;

        Debug.Log("Выбран индекс: " + selectedIndex1 + " | Текст: " + selectedText1);
        charData.GetComponent<IM_createPrefab_Char>().genome[0] = Convert.ToInt32(charFather.options[index].text);
    }
    void OnDropdownValueChanged2(int index)
    {
        // 1. Записываем индекс выбранного элемента (0, 1, 2...)
        selectedIndex2 = index;

        // 2. Записываем сам текст выбранного элемента
        selectedText2 = charMother.options[index].text;

        Debug.Log("Выбран индекс: " + selectedIndex2 + " | Текст: " + selectedText2);
        charData.GetComponent<IM_createPrefab_Char>().genome[1] = Convert.ToInt32(charMother.options[index].text);
    }
}
