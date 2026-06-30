using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class IM_startGame : MonoBehaviour
{
	public GameObject IM_Splash;
	//public GameObject IM_selected;
    public bool NewGame;
    public int IM_charSelect = 0;
    public int IM_isleSelect = 0;
    void Start()
    {
        NewGame =
		    System.Convert.ToBoolean(PlayerPrefs.GetInt("NewGameSelected"));
        //IM_charSelect = IM_selected.GetComponent<IM_selected>().IM_char;
        //IM_isleSelect = IM_selected.GetComponent<IM_selected>().IM_isle;
        IM_charSelect = 1;
        IM_isleSelect = 1;
    }
    void OnMouseDown()
    {
        Debug.Log("Кнопка нажата! Ждем 1 проверку...");
        IM_SpawnPrefabLoad();
        Invoke("IM_SceneLoad", 0.9f); 
        IM_Splash.GetComponent<IM_animSplash>().param0=1;
        IM_Splash.GetComponent<IM_animSplash>().param1=1.1f;
        IM_Splash.GetComponent<IM_animSplash>().param2=120;
        IM_Splash.GetComponent<IM_animSplash>().param3=1;
        if(IM_charSelect!=0 && IM_isleSelect!=0 && NewGame!=true)
        {
        PlayerPrefs.SetInt("CharSelected", System.Convert.ToInt32(IM_charSelect));
        PlayerPrefs.SetInt("IsleSelected", System.Convert.ToInt32(IM_isleSelect));
        PlayerPrefs.SetInt("NewGameSelected", System.Convert.ToInt32(false));
        Debug.Log("Кнопка нажата! Ждем 1 секунду...");
        IM_SpawnPrefabLoad();
        Invoke("IM_SceneLoad", 0.9f); 
        }
        else
        {
        Debug.Log("Персонаж и остров не выбраны");
        }
    }

    public void IM_SpawnPrefabLoad()
    {
        if (IM_Splash != null)
        {
            GameObject IM_splashNew = Instantiate(IM_Splash,new Vector3(0,0,0), Quaternion.Euler(0,0,0));
			IM_splashNew.name = "IM_Splash";
        }
    }
    public void IM_SceneLoad()
    {
        SceneManager.LoadScene("game");
    }
}
