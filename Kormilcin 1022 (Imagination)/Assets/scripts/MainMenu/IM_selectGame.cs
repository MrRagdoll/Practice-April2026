using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class IM_selectGame : MonoBehaviour {
	public GameObject IM_Splash;
	public GameObject ButtonLoad;
	public Button[] myButton = new Button[2];
    bool GameStart;
    void Start()
    {
        foreach(Button IM_button in myButton)
        {
            IM_button.onClick.AddListener(OnButtonClicked);
        }
    }
    void OnEnable()
    {
        if (PlayerPrefs.HasKey("GameStarted"))
            GameStart =
            System.Convert.ToBoolean(PlayerPrefs.GetInt("GameStarted"));
        else
            GameStart = false;
        if (!GameStart)
        {
            ButtonLoad.SetActive(false);
        }
    }
	void Update()
	{
		if(Input.GetKeyDown(KeyCode.L)&Input.GetKeyDown(KeyCode.O)&Input.GetKeyDown(KeyCode.K))
		{
			PlayerPrefs.SetInt("GameStarted", System.Convert.ToInt32(false));
		}
	}
	public static void IM_NewGame()
    {	
        PlayerPrefs.SetInt("NewGameSelected", System.Convert.ToInt32(true));
    }
	public void IM_LoadGame()
    {	
        PlayerPrefs.SetInt("NewGameSelected", System.Convert.ToInt32(false));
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
        SceneManager.LoadScene("lab");
    }
    void OnButtonClicked()
    {
        Debug.Log("Кнопка нажата! Ждем 1 секунду...");
        Invoke("IM_SceneLoad", 0.97f); 
    }
}
