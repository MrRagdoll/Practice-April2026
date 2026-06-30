using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class IM_showRadarMenu : MonoBehaviour
{
    public string isleName;

	public bool MenuOpened;
	public GameObject IM_radarMenu; //открываемое меню поиска островов
	public GameObject IM_isle;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
	    IM_radarMenu.SetActive(false);
        
    }

    void OnMouseDown()
    {
			if(MenuOpened)
			{
				IM_Resume();
			}
			else
			{
				IM_Pause();
			}
    }
    public void IM_Resume()
    {
	Cursor.lockState = CursorLockMode.Locked;
	IM_radarMenu.SetActive(false);
        Time.timeScale = 1f;
        MenuOpened = false;
    }
    public void IM_Pause()
    {
	Cursor.lockState = CursorLockMode.None;
	IM_radarMenu.SetActive(true);
        Time.timeScale = 0f;
        MenuOpened = true;
   
    }
    void NewIsle()
    {
		IM_isle.GetComponent<IM_createPrefab_Isle>().id=Convert.ToInt32(UnityEngine.Random.Range(1,1000));
		IM_isle.GetComponent<IM_createPrefab_Isle>().name =Convert.ToString(UnityEngine.Random.Range(0, 1000));
		IM_isle.GetComponent<IM_createPrefab_Isle>().seed =Convert.ToString(UnityEngine.Random.Range(0, 1000));
		IM_isle.GetComponent<IM_createPrefab_Isle>().coordinates[0]=Convert.ToInt32(UnityEngine.Random.Range(0, 1000));
		IM_isle.GetComponent<IM_createPrefab_Isle>().coordinates[1]=Convert.ToInt32(UnityEngine.Random.Range(0, 1000));
            if (IM_isle != null)
            {
                GameObject newObject = Instantiate(IM_isle,new Vector3(0,0,0), Quaternion.Euler(0,0,0));
                newObject.name = "isle_"+name;
            }
    }
}
