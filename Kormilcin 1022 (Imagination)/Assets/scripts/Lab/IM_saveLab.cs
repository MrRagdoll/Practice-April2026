using UnityEngine;
using System;
using System.Xml;
using System.IO;
using static System.IO.Directory;
using System.Xml.Serialization;

public class IM_saveLab : MonoBehaviour
{
    public GameObject[] myGenomes;
    public GameObject[] myChars;
    public GameObject[] myStates;
    public GameObject[] myIsles;

    public void IM_SaveLab()
    {   
        PlayerPrefs.SetInt("GameStarted", System.Convert.ToInt32(true));
        myGenomes = GameObject.FindGameObjectsWithTag("Genome_prefab");
        foreach(GameObject IM_Genome in myGenomes)
        {   
            if (IM_Genome.GetComponent<IM_createPrefab_Genome>().id!=0)
            {
            SaveDNA(IM_Genome.GetComponent<IM_createPrefab_Genome>().id,
            IM_Genome.GetComponent<IM_createPrefab_Genome>().gen1,
            IM_Genome.GetComponent<IM_createPrefab_Genome>().gen2,
            IM_Genome.GetComponent<IM_createPrefab_Genome>().gen3,
            IM_Genome.GetComponent<IM_createPrefab_Genome>().gen4,
            IM_Genome.GetComponent<IM_createPrefab_Genome>().gen5,
            IM_Genome.GetComponent<IM_createPrefab_Genome>().gensex,
            IM_Genome.GetComponent<IM_createPrefab_Genome>().genX,
            IM_Genome.GetComponent<IM_createPrefab_Genome>().dominance);
            }
        }
        myStates = GameObject.FindGameObjectsWithTag("State_prefab");
        foreach(GameObject IM_State in myStates)
        {   
            if (IM_State.GetComponent<IM_createPrefab_State>().id!=0)
            {
            SaveState(IM_State.GetComponent<IM_createPrefab_State>().id,
            IM_State.GetComponent<IM_createPrefab_State>().name,
            IM_State.GetComponent<IM_createPrefab_State>().color);
            }
        }
        myChars = GameObject.FindGameObjectsWithTag("Char_prefab");
        foreach(GameObject IM_Char in myChars)
        {   
            if (IM_Char.GetComponent<IM_createPrefab_Char>().id!=0)
            {
                SaveChar(IM_Char.GetComponent<IM_createPrefab_Char>().id,
                IM_Char.GetComponent<IM_createPrefab_Char>().genome[0],
                IM_Char.GetComponent<IM_createPrefab_Char>().genome[1],
                IM_Char.GetComponent<IM_createPrefab_Char>().name,
                IM_Char.GetComponent<IM_createPrefab_Char>().health,
                IM_Char.GetComponent<IM_createPrefab_Char>().volition,
                IM_Char.GetComponent<IM_createPrefab_Char>().energy,
                IM_Char.GetComponent<IM_createPrefab_Char>().fraction);
            }
        }
        myIsles = GameObject.FindGameObjectsWithTag("Isle_prefab");
        foreach(GameObject IM_Isle in myIsles)
        {   
            if (IM_Isle.GetComponent<IM_createPrefab_Isle>().id!=0)
            {
            SaveIsle(IM_Isle.GetComponent<IM_createPrefab_Isle>().id,
            IM_Isle.GetComponent<IM_createPrefab_Isle>().name,
            IM_Isle.GetComponent<IM_createPrefab_Isle>().seed,
            IM_Isle.GetComponent<IM_createPrefab_Isle>().coordinates[0],
            IM_Isle.GetComponent<IM_createPrefab_Isle>().coordinates[1]);
            }
        }
    }
    void SaveDNA(int ID,
    int gen1val,//class
    float gen2val,//speed
    int gen3val,//health
    int gen4val,//vitality
    int gen5val,//stamina
    bool gensex,
    float genXval,//jump
    int dominance)
    {
        XmlDocument doc = new XmlDocument();
        
        XmlElement root = doc.CreateElement("genome_descr");
        doc.AppendChild(root);
        
        XmlElement gen1 = doc.CreateElement("gen1");
        root.AppendChild(gen1);
        
        XmlElement gen2 = doc.CreateElement("gen2");
        root.AppendChild(gen2);
        
        XmlElement gen3 = doc.CreateElement("gen3");
        root.AppendChild(gen3);
        
        XmlElement gen4 = doc.CreateElement("gen4");
        root.AppendChild(gen4);
        
        XmlElement gen5 = doc.CreateElement("gen5");
        root.AppendChild(gen5);
        
        XmlElement genX = doc.CreateElement("genX");
        root.AppendChild(genX);
        
        XmlElement genD = doc.CreateElement("genD");
        root.AppendChild(genD);
        
        XmlAttribute attr = doc.CreateAttribute("id");
        attr.Value = Convert.ToString(ID);
        root.Attributes.Append(attr);
        
        XmlElement gen1class = doc.CreateElement("class");
        gen1class.InnerText = Convert.ToString(gen1val);
        gen1.AppendChild(gen1class);
        
        XmlElement gen2speed = doc.CreateElement("speed");
        gen2speed.InnerText = Convert.ToString(gen2val);
        gen2.AppendChild(gen2speed);
        
        XmlElement gen3h = doc.CreateElement("health");
        gen3h.InnerText = Convert.ToString(gen3val);
        gen3.AppendChild(gen3h);
        
        XmlElement gen4v = doc.CreateElement("volution");
        gen4v.InnerText = Convert.ToString(gen4val);
        gen4.AppendChild(gen4v);
        
        XmlElement gen5s = doc.CreateElement("energy");
        gen5s.InnerText = Convert.ToString(gen5val);
        gen5.AppendChild(gen5s);
        
        XmlAttribute attrX = doc.CreateAttribute("sex");
        attrX.Value = Convert.ToString(gensex);
        genX.Attributes.Append(attrX);
	if(!gensex)
	{
		XmlElement genXj = doc.CreateElement("jump");
		genXj.InnerText = Convert.ToString(genXval);
		genX.AppendChild(genXj);
	}
        XmlElement genDs = doc.CreateElement("dominance");
        genDs.InnerText = Convert.ToString(dominance);
        genD.AppendChild(genDs);
	string[] paths = {AppDomain.CurrentDomain.BaseDirectory, "saveGame","genomes"};
	string fullPath = Path.Combine(paths);
	Debug.Log(fullPath);
	if(!Exists(fullPath)){
		CreateDirectory(fullPath);
	}
	string[] paths1 = {AppDomain.CurrentDomain.BaseDirectory, "saveGame","genomes","genome_"+Convert.ToString(ID)+".xml"};
	Debug.Log(AppDomain.CurrentDomain.BaseDirectory);
	string fullPath1 = Path.Combine(paths1);
        doc.Save(fullPath1);
    }

    void SaveState(int ID,
    string nameVal,
    string colorVal)
    {
        XmlDocument doc = new XmlDocument();
        
        XmlElement root = doc.CreateElement("state_descr");
        doc.AppendChild(root);

        XmlElement name = doc.CreateElement("name");
        XmlElement color = doc.CreateElement("color");
        
		name.InnerText = nameVal;
		color.InnerText = colorVal;
        root.AppendChild(name);
        root.AppendChild(color);
        
        XmlAttribute attr = doc.CreateAttribute("id");
        attr.Value = Convert.ToString(ID);
        root.Attributes.Append(attr);
	string[] paths = {AppDomain.CurrentDomain.BaseDirectory, "saveGame","states"};
	string fullPath = Path.Combine(paths);
	Debug.Log(fullPath);
	if(!Exists(fullPath)){
		CreateDirectory(fullPath);
	}
	string[] pathsfile = {AppDomain.CurrentDomain.BaseDirectory, "saveGame","states","state_"+Convert.ToString(name.InnerText)+".xml"};
	Debug.Log(AppDomain.CurrentDomain.BaseDirectory);
	string fullPathfile = Path.Combine(pathsfile);
        doc.Save(fullPathfile);
    }
    
    void SaveChar(int ID,
    int genomeM, int genomeF,
    string name,
    int health,
    int volition,
    int energy,
    int fractionVal)
    {
        XmlDocument doc = new XmlDocument();
        
        XmlElement root = doc.CreateElement("char_descr");
        doc.AppendChild(root);
        
        XmlElement gens = doc.CreateElement("gens");
        root.AppendChild(gens);
        
        XmlElement genM = doc.CreateElement("father_genome");
        genM.InnerText = Convert.ToString(genomeM);
        gens.AppendChild(genM);

        XmlElement genF = doc.CreateElement("mother_genome");
        genF.InnerText = Convert.ToString(genomeF);
        gens.AppendChild(genF);
        
        XmlElement nameSave = doc.CreateElement("name");
        root.AppendChild(nameSave);
		nameSave.InnerText = name;

        XmlElement statsNow= doc.CreateElement("stats");
        root.AppendChild(statsNow);

        XmlElement healthSave = doc.CreateElement("health");
        statsNow.AppendChild(healthSave);
		healthSave.InnerText = Convert.ToString(health);

        XmlElement volitionSave = doc.CreateElement("volition");
        statsNow.AppendChild(volitionSave);
		volitionSave.InnerText = Convert.ToString(volition);

        XmlElement energySave = doc.CreateElement("energy");
        statsNow.AppendChild(energySave);
		energySave.InnerText = Convert.ToString(energy);

        XmlElement fractionSave = doc.CreateElement("fraction");
        root.AppendChild(fractionSave);
		fractionSave.InnerText = Convert.ToString(fractionVal);
        
        XmlAttribute attr = doc.CreateAttribute("id");
        attr.Value = Convert.ToString(ID);
        root.Attributes.Append(attr);
	string[] paths = {AppDomain.CurrentDomain.BaseDirectory, "saveGame","characters"};
	string fullPath = Path.Combine(paths);
	Debug.Log(fullPath);
	if(!Exists(fullPath)){
		CreateDirectory(fullPath);
	}
	string[] pathsfile = {AppDomain.CurrentDomain.BaseDirectory, "saveGame","characters","char_"+Convert.ToString(nameSave.InnerText)+".xml"};
	Debug.Log(AppDomain.CurrentDomain.BaseDirectory);
	string fullPathfile = Path.Combine(pathsfile);
        doc.Save(fullPathfile);
    }
    void SaveIsle(int ID,
    string nameVal,
    string seedVal,
    int coord1,
    int coord2)
    {
        XmlDocument doc = new XmlDocument();
        
        XmlElement root = doc.CreateElement("state_descr");
        doc.AppendChild(root);

        XmlElement name = doc.CreateElement("name");
		name.InnerText = nameVal;
        root.AppendChild(name);
        XmlElement seed = doc.CreateElement("seed");
		seed.InnerText = Convert.ToString(seedVal);
        root.AppendChild(seed);
        XmlElement coordinates = doc.CreateElement("coordinates");
        root.AppendChild(coordinates);
        XmlElement coordX = doc.CreateElement("X");
        coordinates.AppendChild(coordX);
		coordX.InnerText = Convert.ToString(coord1);
        XmlElement coordY = doc.CreateElement("Y");
        coordinates.AppendChild(coordY);
		coordY.InnerText = Convert.ToString(coord2);
        
        
        XmlAttribute attr = doc.CreateAttribute("id");
        attr.Value = Convert.ToString(ID);
        root.Attributes.Append(attr);
	string[] paths = {AppDomain.CurrentDomain.BaseDirectory, "saveGame","isles"};
	string fullPath = Path.Combine(paths);
	Debug.Log(fullPath);
	if(!Exists(fullPath)){
		CreateDirectory(fullPath);
	}
	string[] pathsfile = {AppDomain.CurrentDomain.BaseDirectory, "saveGame","isles","isle_"+Convert.ToString(name.InnerText)+".xml"};
	Debug.Log(AppDomain.CurrentDomain.BaseDirectory);
	string fullPathfile = Path.Combine(pathsfile);
        doc.Save(fullPathfile);
    }
}
