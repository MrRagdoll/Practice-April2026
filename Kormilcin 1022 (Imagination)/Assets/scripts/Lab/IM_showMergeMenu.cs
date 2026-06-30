using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class IM_showMergeMenu : MonoBehaviour
{
    public Dropdown charFather;
    public Dropdown charMother;
    public string charName;

    public GameObject[] myGenomes; //список всех фрагментов ДНК
    public GameObject[] myChars; //список всех фрагментов ДНК
	public bool MenuOpened;
	public GameObject IM_mergeMenu; //открываемое меню создания персонажа
	public GameObject IM_char;
    
    void Start()
    {
	    IM_mergeMenu.SetActive(false);
        
    }

    void OnMouseDown()
    {
			if(!MenuOpened)
			{
				IM_Pause();
			}
    }
    public void IM_Resume()
    {
	Cursor.lockState = CursorLockMode.Locked;
	IM_mergeMenu.SetActive(false);
        Time.timeScale = 1f;
        MenuOpened = false;
    }
    public void IM_Pause()
    {
	Cursor.lockState = CursorLockMode.None;
	IM_mergeMenu.SetActive(true);
        Time.timeScale = 0f;
        MenuOpened = true;
    List<string> optionsF = new List<string>();
	    List<string> optionsM = new List<string>();
    	charFather.ClearOptions();
    	charMother.ClearOptions();
        myGenomes = GameObject.FindGameObjectsWithTag("Genome_prefab");
        myChars = GameObject.FindGameObjectsWithTag("Char_prefab");
        foreach(GameObject IM_Genome in myGenomes)
        {   
            if(IM_Genome.GetComponent<IM_createPrefab_Genome>().id!=0&&
            IM_Genome.GetComponent<IM_createPrefab_Genome>().name!=null&&
            IM_Genome.GetComponent<IM_createPrefab_Genome>().id!=0)
            {
                Debug.Log("Genome_Found");
                string option = System.Convert.ToString(IM_Genome.GetComponent<IM_createPrefab_Genome>().id);
                if(IM_Genome.GetComponent<IM_createPrefab_Genome>().gensex!=true)
                {
                    optionsM.Add(option);
                }
                optionsF.Add(option);
            }
            
        }
        charFather.AddOptions(optionsF);
        charFather.RefreshShownValue();
        charMother.AddOptions(optionsM);
        charMother.RefreshShownValue();
    }
    void NewChar(int ID,
    int genomeM,int genomeF,
    string name)
    {
        //следует исправить
		IM_char.GetComponent<IM_createPrefab_Char>().id=1;
		IM_char.GetComponent<IM_createPrefab_Char>().genome[0]=genomeM;
		IM_char.GetComponent<IM_createPrefab_Char>().genome[1]=genomeF;
		IM_char.GetComponent<IM_createPrefab_Char>().name=name;
		IM_char.GetComponent<IM_createPrefab_Char>().health = 100;
		IM_char.GetComponent<IM_createPrefab_Char>().volition = 100;
		IM_char.GetComponent<IM_createPrefab_Char>().energy = 100;
		IM_char.GetComponent<IM_createPrefab_Char>().fraction = 0;
        
        foreach(GameObject IM_Char in myChars)
        {   
            while(IM_Char.GetComponent<IM_createPrefab_Char>().id==IM_char.GetComponent<IM_createPrefab_Char>().id)
            {
                IM_char.GetComponent<IM_createPrefab_Char>().id=IM_char.GetComponent<IM_createPrefab_Char>().id+1;
            }
        }
            if (IM_char!=null)
                {
                    GameObject newObject = Instantiate(IM_char,new Vector3(0,0,0), Quaternion.Euler(0,0,0));
                    newObject.name = "char_"+name;
		            IM_char.GetComponent<IM_createPrefab_Char>().id=0;
                }
    }
    public void IM_CreateNewChar(GameObject IM_Char)
    {
        NewChar(1, IM_Char.GetComponent<IM_createPrefab_Char>().genome[0],
        IM_Char.GetComponent<IM_createPrefab_Char>().genome[1],
        IM_Char.GetComponent<IM_createPrefab_Char>().name);
        Debug.Log(IM_Char.GetComponent<IM_createPrefab_Char>().genome[0]);
        Debug.Log(IM_Char.GetComponent<IM_createPrefab_Char>().genome[1]);
        Debug.Log(IM_Char.GetComponent<IM_createPrefab_Char>().name);
    }
}
