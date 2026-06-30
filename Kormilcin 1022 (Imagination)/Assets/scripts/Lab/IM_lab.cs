using UnityEngine;
using System;
using System.Collections.Generic;
using System.IO;
using static System.IO.Directory;
using System.Xml.Serialization;
using System.Xml;

public class IM_lab : MonoBehaviour
{
	public GameObject IM_Splash;
	public GameObject IM_Genome;
	public GameObject IM_State;
	public List <GameObject> myGenomes = new List <GameObject>();
	public List <GameObject> myStates = new List <GameObject>();
	int ID;
	
	private bool NewGame;
	    void Start()
	    {
		//анимация перехода между сценами
		IM_Splash.GetComponent<IM_animSplash>().param0=500;
		IM_Splash.GetComponent<IM_animSplash>().param1=0.9f;
		IM_Splash.GetComponent<IM_animSplash>().param2=-120;
		IM_Splash.GetComponent<IM_animSplash>().param3=1;
		if (IM_Splash != null)
		{
		    GameObject IM_splashNew = Instantiate(IM_Splash,new Vector3(0,0,0), Quaternion.Euler(0,0,0));
			IM_splashNew.name = "IM_Splash";
		}

		if (PlayerPrefs.HasKey("NewGameSelected"))
		    NewGame =
		    System.Convert.ToBoolean(PlayerPrefs.GetInt("NewGameSelected"));
		else
		    NewGame = true;
		if (NewGame)
		{
			Debug.Log("NewGame started");
			for (int i=1;i<=6;i++)
			{
				NewGameDNA(0,3, 1.1f,1.4f, 100,150, 100,150, 100,150, 0.4f,0.7f, 1,5);
			}
			
			for (int i=1;i<=4;i++)
			{
				NewStates("noname","nocolor");
			}
			//myGenomes = GameObject.FindGameObjectsWithTag("Genome_prefab");
			//myStates = GameObject.FindGameObjectsWithTag("State_prefab");
		}
		else
		{
			Debug.Log("Game Loaded");
		}
	    }
	void NewGameDNA(
    int gen1lim0,int gen1lim1,//class
    float gen2lim0,float gen2lim1,//speed
    int gen3lim0,int gen3lim1,//health
    int gen4lim0,int gen4lim1,//volition
    int gen5lim0,int gen5lim1,//energy
    float genXlim0, float genXlim1,//jump
    int dominance0, int dominance1)
    {
		IM_Genome.GetComponent<IM_createPrefab_Genome>().id=1;
		foreach(GameObject IM_Genome_count in myGenomes)
        {   
            while(IM_Genome_count.GetComponent<IM_createPrefab_Genome>().id==IM_Genome.GetComponent<IM_createPrefab_Genome>().id)
            {
                IM_Genome.GetComponent<IM_createPrefab_Genome>().id=IM_Genome.GetComponent<IM_createPrefab_Genome>().id+1;
            }
        }
		IM_Genome.GetComponent<IM_createPrefab_Genome>().gen1=(UnityEngine.Random.Range(gen1lim0, gen1lim1));
		IM_Genome.GetComponent<IM_createPrefab_Genome>().gen2=(UnityEngine.Random.Range(gen2lim0, gen2lim1));
		IM_Genome.GetComponent<IM_createPrefab_Genome>().gen3=(UnityEngine.Random.Range(gen3lim0, gen3lim1));
		IM_Genome.GetComponent<IM_createPrefab_Genome>().gen4=(UnityEngine.Random.Range(gen4lim0, gen4lim1));
		IM_Genome.GetComponent<IM_createPrefab_Genome>().gen5=(UnityEngine.Random.Range(gen5lim0, gen5lim1));
		IM_Genome.GetComponent<IM_createPrefab_Genome>().gensex=false;
		if(IM_Genome.GetComponent<IM_createPrefab_Genome>().id>3)
		{
			IM_Genome.GetComponent<IM_createPrefab_Genome>().gensex=true;
			IM_Genome.GetComponent<IM_createPrefab_Genome>().genX=(UnityEngine.Random.Range(genXlim0, genXlim1));

		}
		IM_Genome.GetComponent<IM_createPrefab_Genome>().dominance=(UnityEngine.Random.Range(dominance0, dominance1));
		
					if (IM_Genome != null)
					{
						GameObject newObject = Instantiate(IM_Genome,new Vector3(0,0,0), Quaternion.Euler(0,0,0));
						newObject.name = "genome_"+IM_Genome.GetComponent<IM_createPrefab_Genome>().id;
						myGenomes.Add(newObject);
						IM_Genome.GetComponent<IM_createPrefab_Genome>().id=0;
					}
    }
	
	void NewStates(
	string state_name,
	string state_color)
    {
		IM_State.GetComponent<IM_createPrefab_State>().id=1;
		foreach(GameObject IM_State_count in myStates)
        {   
            while(IM_State_count.GetComponent<IM_createPrefab_State>().id==IM_State.GetComponent<IM_createPrefab_State>().id)
            {
                IM_State.GetComponent<IM_createPrefab_State>().id=IM_State.GetComponent<IM_createPrefab_State>().id+1;
            }
        }
		    switch (IM_State.GetComponent<IM_createPrefab_State>().id)
	{
	    case 1:
		state_name = "South";
		state_color = "blue";
		break;
	    case 2:
		state_name = "North";
		state_color = "red";
		break;
	    case 3:
		state_name = "Central";
		state_color = "green";
		break;
	    case 4:
		state_name = "Consortium";
		state_color = "yellow";
		break;
	}
		IM_State.GetComponent<IM_createPrefab_State>().name=state_name;
		IM_State.GetComponent<IM_createPrefab_State>().color=state_color;
		if (IM_State != null)
			{
				GameObject newObject = Instantiate(IM_State,new Vector3(0,0,0), Quaternion.Euler(0,0,0));
				newObject.name = "state_"+state_name;
				myStates.Add(newObject);
				IM_State.GetComponent<IM_createPrefab_State>().id=0;
				IM_State.GetComponent<IM_createPrefab_State>().name="noname";
				IM_State.GetComponent<IM_createPrefab_State>().color="nocolor";
			}
    }
}
