using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using Mono.Data.Sqlite;
#if UNITY_EDITOR
    using UnityEditor;
#endif

public class IM_menu : MonoBehaviour 
{
	private GameObject IM_camera;
	private GameObject IM_play_menu;
	private GameObject IM_main_menu;
	private GameObject IM_settings_menu;
	private GameObject IM_info_menu;
	private GameObject IM_collectibles_menu;
	private GameObject IM_langSelect;
	public GameObject IM_Splash;
	void Start () 
	{
		IM_camera = GameObject.FindWithTag("MainCamera");
		IM_play_menu = GameObject.Find("PlayMenu");
		IM_main_menu = GameObject.Find("MainMenu");
		IM_settings_menu = GameObject.Find("Settings");
		IM_info_menu = GameObject.Find("InfoMenu");
		IM_collectibles_menu = GameObject.Find("Collectibles");
		IM_langSelect = GameObject.Find("Button_language");
	    IM_play_menu.SetActive(false);
	    IM_settings_menu.SetActive(false);
	    IM_info_menu.SetActive(false);
	    IM_collectibles_menu.SetActive(false);
	    

		IM_Splash.GetComponent<IM_animSplash>().param0=500;
		IM_Splash.GetComponent<IM_animSplash>().param1=0.8f;
		IM_Splash.GetComponent<IM_animSplash>().param2=-120;
		IM_Splash.GetComponent<IM_animSplash>().param3=1;
		if (IM_Splash != null)
			{
				GameObject IM_splashNew = Instantiate(IM_Splash,new Vector3(0,0,0), Quaternion.Euler(0,0,0));
				IM_splashNew.name = "IM_Splash";
			}
			Debug.Log("Start!");
	}
	public void IM_LoadFile()
    {	
        IM_main_menu.SetActive(false);
        IM_play_menu.SetActive(true);
        IM_Splash.GetComponent<IM_animSplash>().param0=1;
		IM_Splash.GetComponent<IM_animSplash>().param1=1.2f;
		IM_Splash.GetComponent<IM_animSplash>().param2=120;
		IM_Splash.GetComponent<IM_animSplash>().param3=1;
        Debug.Log("Select file!");
    }
    
    public void IM_Settings()
    {
        IM_main_menu.SetActive(false);
        IM_settings_menu.SetActive(true);
    }
	public void IM_Info()
    {
        IM_main_menu.SetActive(false);
        IM_info_menu.SetActive(true);
    }
	public void IM_Credits()
    {
        IM_main_menu.SetActive(false);
        IM_info_menu.SetActive(true);
    }
	public void IM_HowToPlay()
    {
        IM_main_menu.SetActive(false);
        //IM_intro_menu.SetActive(true);
    }

	public void IM_Collectibles()
    {
        IM_main_menu.SetActive(false);
        IM_collectibles_menu.SetActive(true);
    }
    public void IM_Back()
    {
	    IM_play_menu.SetActive(false);
        IM_settings_menu.SetActive(false);
        IM_info_menu.SetActive(false);
        IM_collectibles_menu.SetActive(false);
        IM_main_menu.SetActive(true);
    }
    
    public void IM_BackToCollectibles()
    {
        //IM_item_menu.SetActive(false);
        IM_collectibles_menu.SetActive(true);
    }

    public void ChangeLang(string code)
{
    Locale targetLocale = LocalizationSettings.AvailableLocales.GetLocale(code);
    
    if (targetLocale != null)
    {
        LocalizationSettings.SelectedLocale = targetLocale;

    }
}
	void IM_Exit()
    {
        Debug.Log("Выход из игры через 1 секунду...");
        StartCoroutine("IM_Exit_game");
    }
	public void IM_SpawnPrefabLoad()
    {
        if (IM_Splash != null)
        {
			IM_Splash.GetComponent<IM_animSplash>().param0=1;
			IM_Splash.GetComponent<IM_animSplash>().param1=1.2f;
			IM_Splash.GetComponent<IM_animSplash>().param2=120;
			IM_Splash.GetComponent<IM_animSplash>().param3=1;
            GameObject IM_splashNew = Instantiate(IM_Splash,new Vector3(0,0,0), Quaternion.Euler(0,0,0));
			IM_splashNew.name = "IM_Splash";
        }
    }
	
	IEnumerator IM_Exit_game()
    {
		yield return new WaitForSeconds(1.0001f);
		Application.Quit();
		#if UNITY_EDITOR
		    EditorApplication.isPlaying = false;
		#endif
    }
}
