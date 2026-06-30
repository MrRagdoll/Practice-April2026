using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class IM_settings : MonoBehaviour 
{
    public Dropdown resolutionDropdown;
    public Dropdown qualityDropdown;
    public Slider mouseSlider;
    public Slider musicSlider;
    public Slider soundSlider;
    Resolution[] resolutions;
	private GameObject IM_settings_menu;
	private GameObject IM_controls_menu;
    public Text applyText;
    void Start(){
		IM_settings_menu = GameObject.Find("Settings");
		IM_controls_menu = GameObject.Find("Controls");
        if (IM_controls_menu !=null)
        {
            IM_controls_menu.SetActive(false);
        }
    	resolutionDropdown.ClearOptions();
	    List<string> options = new List<string>();
	    resolutions = Screen.resolutions;
	    int currentResolutionIndex = 0;
	    
	    for (int i = 0; i < resolutions.Length; i++)
	    {
	    	string option = resolutions[i].width +"x"+resolutions[i].height+" "+ resolutions[i].refreshRate+"Hz";
	    	options.Add(option);
	    	if (resolutions[i].width == Screen.currentResolution.width && resolutions[i].height == Screen.currentResolution.height)
	    		currentResolutionIndex = i;
	    }
    	resolutionDropdown.AddOptions(options);
        resolutionDropdown.RefreshShownValue();
        LoadSettings(currentResolutionIndex);
    }
	public void IM_Fullscreen(bool isFullscreen)
	{
        	Screen.fullScreen = isFullscreen;
	}
    
    public void IM_SetResolution(int resolutionIndex)
    {
        Resolution resolution = resolutions[resolutionIndex];
        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
    }
    public void IM_SetQuality(int qualityIndex)
    {
        
        QualitySettings.SetQualityLevel(qualityIndex);
    }
    public void SaveSettings()
    {
        PlayerPrefs.SetInt("QualitySettingPreference", qualityDropdown.value);
        PlayerPrefs.SetInt("ResolutionPreference", resolutionDropdown.value);
        PlayerPrefs.SetInt("FullscreenPreference", System.Convert.ToInt32(Screen.fullScreen));
        PlayerPrefs.SetInt("MouseSensitivityPreference", System.Convert.ToInt32(mouseSlider.value));
        PlayerPrefs.SetInt("MusicVolumePreference", System.Convert.ToInt32(musicSlider.value));
        PlayerPrefs.SetInt("SoundVolumePreference", System.Convert.ToInt32(soundSlider.value));
    }
    public void LoadSettings(int currentResolutionIndex)
    {
        if (PlayerPrefs.HasKey("QualitySettingPreference"))
            qualityDropdown.value = PlayerPrefs.GetInt("QualitySettingPreference");
        else
            qualityDropdown.value = 3;
        if (PlayerPrefs.HasKey("ResolutionPreference"))
            resolutionDropdown.value = PlayerPrefs.GetInt("ResolutionPreference");
        else
            resolutionDropdown.value = currentResolutionIndex;
        if (PlayerPrefs.HasKey("FullscreenPreference"))
            Screen.fullScreen = System.Convert.ToBoolean(PlayerPrefs.GetInt("FullscreenPreference"));
        else
            Screen.fullScreen = true;
        if (PlayerPrefs.HasKey("MouseSensitivityPreference"))
            mouseSlider.value = PlayerPrefs.GetInt("MouseSensitivityPreference");
        else
            mouseSlider.value = 350;
        if (PlayerPrefs.HasKey("MusicVolumePreference"))
            musicSlider.value = PlayerPrefs.GetInt("MusicVolumePreference");
        else
            musicSlider.value = 50;
        if (PlayerPrefs.HasKey("SoundVolumePreference"))
            soundSlider.value = PlayerPrefs.GetInt("SoundVolumePreference");
        else
            soundSlider.value = 50;
    }
    public void IM_ApplySettings()
    {
        applyText.text = "Saved";
        StartCoroutine("TextReturn");
    }
    IEnumerator TextReturn()
    {
            yield return new WaitForSeconds(1f);
            applyText.text = "Apply";
            yield return null;
    }
    public void IM_Controls()
    {
        IM_controls_menu.SetActive(true);
        IM_settings_menu.SetActive(false);
    }
    public void IM_BackToOptins()
    {
        IM_controls_menu.SetActive(false);
        IM_settings_menu.SetActive(true);
    }
}
