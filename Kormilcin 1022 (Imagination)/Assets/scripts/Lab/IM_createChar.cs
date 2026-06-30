using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class IM_createChar : MonoBehaviour
{    
    public Dropdown charFather;
    public Dropdown charMother;
    public string charName;
    public GameObject[] myGenomes;
	public GameObject IM_charData;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
	    List<string> optionsF = new List<string>();
	    List<string> optionsM = new List<string>();
    	charFather.ClearOptions();
    	charMother.ClearOptions();
        Find_genome(myGenomes);
        foreach(GameObject IM_Genome in myGenomes)
        {   
            Debug.Log("Genome_Found");
            string option = System.Convert.ToString(IM_Genome.GetComponent<IM_createPrefab_Genome>().id);
            if(IM_Genome.GetComponent<IM_createPrefab_Genome>().gensex!=true)
            {
                optionsM.Add(option);
            }
	    	optionsF.Add(option);
        }
        charFather.AddOptions(optionsF);
        charFather.RefreshShownValue();
        charMother.AddOptions(optionsM);
        charMother.RefreshShownValue();
    }
    void Find_genome(GameObject[] myGenomes)
    {
        myGenomes = GameObject.FindGameObjectsWithTag("Genome_prefab");
    }
}