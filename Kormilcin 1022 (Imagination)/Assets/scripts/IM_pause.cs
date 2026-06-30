using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class IM_pause : MonoBehaviour {
	public bool PauseGame;
	public GameObject IM_pauseMenu;

	void Start () {
	    IM_pauseMenu.SetActive(false);
	    Debug.Log("Pause!");
	}
	
	void Update () {
		if(Input.GetKeyDown(KeyCode.Escape)) 
		{
			if(PauseGame)
			{
				IM_Resume();
			}
			else
			{
				IM_Pause();
			}
		}
	}
	public void IM_Resume()
    {
	Cursor.lockState = CursorLockMode.Locked;
	IM_pauseMenu.SetActive(false);
        Time.timeScale = 1f;
        PauseGame = false;
    }

    public void IM_Pause()
    {
	Cursor.lockState = CursorLockMode.None;
	IM_pauseMenu.SetActive(true);
        Time.timeScale = 0f;
        PauseGame = true;

    }

    public void IM_Suspend()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("main_menu");
    }
    public void IM_BackToLab()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("lab");
    }
    public void ShowHideMenu()
    {
        //isOpened = !isOpened;
        //GetComponent<Pause_menu>().enabled = isOpened; 
    }
}
