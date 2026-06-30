using UnityEngine;
using System;
using System.Globalization;
using System.Xml;
using System.Xml.Linq;
using System.IO;
using static System.IO.Directory;
using System.Xml.Serialization;

public class IM_saveRead : MonoBehaviour
{
	public GameObject IM_Genome;
	public GameObject IM_Char;
	public GameObject IM_State;
	public GameObject IM_Isle;
	public bool NewGame;
	    void Start()
	    {
		if (PlayerPrefs.HasKey("NewGameSelected"))
		    NewGame =
		    System.Convert.ToBoolean(PlayerPrefs.GetInt("NewGameSelected"));
		else
		    NewGame = true;
		if (!NewGame)
		{
			LoadSave();		
	    }
		}


	void LoadSave()
	{
		string FolderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "saveGame");
		if (Directory.Exists(FolderPath))
		{
		string[] FilePaths = Directory.GetFiles(FolderPath, "*.xml", SearchOption.AllDirectories);
		foreach (string FilePath in FilePaths)
					{
						Debug.Log(FilePath);
						string FileContent = File.ReadAllText(FilePath);
						Debug.Log($"FileName: {Path.GetFileName(FilePath)}");
						XmlDocument xmlDoc = new XmlDocument();
						xmlDoc.LoadXml(FileContent);

						XmlNodeList itemNodes1 = xmlDoc.GetElementsByTagName("state_descr");
						if (itemNodes1!=null)
						{
							foreach (XmlNode node in itemNodes1)
							{	
								int idstate = Convert.ToInt32(node.Attributes["id"].Value);
								string name = node["name"].InnerText;
								string color = node["color"].InnerText;
							IM_State.GetComponent<IM_createPrefab_State>().id=idstate;
							IM_State.GetComponent<IM_createPrefab_State>().name=name;
							IM_State.GetComponent<IM_createPrefab_State>().color=color;
							if (IM_State != null)
							{
								GameObject newObject = Instantiate(IM_State,new Vector3(0,0,0), Quaternion.Euler(0,0,0));
								newObject.name = "state_"+name;
								IM_State.GetComponent<IM_createPrefab_State>().id=0;
							}
							}
						}
						
						XmlNodeList itemNodes2 = xmlDoc.GetElementsByTagName("genome_descr");
						if (itemNodes2!=null)
						{
							foreach (XmlNode node in itemNodes2)
							{	
								XmlNode nodeSex = xmlDoc.GetElementsByTagName("genX")[0];
								int idgenome = Convert.ToInt32(node.Attributes["id"].Value);
								Debug.Log(idgenome);
								int gen1 = System.Convert.ToInt32(node["gen1"].InnerText);
								Debug.Log(gen1);
								float gen2 = float.Parse(node["gen2"].InnerText,new CultureInfo("ru-RU"));
								Debug.Log(gen2);
								int gen3 = System.Convert.ToInt32(node["gen3"].InnerText);
								Debug.Log(gen3);
								int gen4 = System.Convert.ToInt32(node["gen4"].InnerText);
								Debug.Log(gen4);
								int gen5 = System.Convert.ToInt32(node["gen5"].InnerText);
								Debug.Log(gen5);
								bool gensex = true;
								float genX = 0;
								if (nodeSex.Attributes["sex"].Value == "False")
								{
									gensex = false;
									genX = float.Parse(node["genX"].InnerText,new CultureInfo("ru-RU"));
								}
								int dominance = System.Convert.ToInt32(node["genD"].InnerText);
								IM_Genome.GetComponent<IM_createPrefab_Genome>().id=idgenome;
								IM_Genome.GetComponent<IM_createPrefab_Genome>().gen1=gen1;
								IM_Genome.GetComponent<IM_createPrefab_Genome>().gen2=gen2;
								IM_Genome.GetComponent<IM_createPrefab_Genome>().gen3=gen3;
								IM_Genome.GetComponent<IM_createPrefab_Genome>().gen4=gen4;
								IM_Genome.GetComponent<IM_createPrefab_Genome>().gen5=gen5;
								IM_Genome.GetComponent<IM_createPrefab_Genome>().gensex=gensex;
								IM_Genome.GetComponent<IM_createPrefab_Genome>().genX=genX;
								IM_Genome.GetComponent<IM_createPrefab_Genome>().dominance=dominance;
								if (IM_Genome != null)
								{
									GameObject newObject = Instantiate(IM_Genome,new Vector3(0,0,0), Quaternion.Euler(0,0,0));
									newObject.name = "genome_"+idgenome;
									IM_Genome.GetComponent<IM_createPrefab_Genome>().id=0;
								}
							}
						}
						
				
					}
		}
		else
		{
					Debug.LogWarning("Folder not found: " + FolderPath);
		}
	}

		//не используется
    static void GenerateStates(int ID, string state_name, string state_color)
    {
        XmlDocument doc = new XmlDocument();
        
        XmlElement root = doc.CreateElement("state_descr");
        doc.AppendChild(root);
        
        XmlElement name = doc.CreateElement("name");
        XmlElement color = doc.CreateElement("color");
        switch (ID)
	{
	    case 1:
		name.InnerText = "South";
		color.InnerText = "blue";
		break;
	    case 2:
		name.InnerText = "North";
		color.InnerText = "red";
		break;
	    case 3:
		name.InnerText = "Central";
		color.InnerText = "green";
		break;
	    case 4:
		name.InnerText = "Consortium";
		color.InnerText = "yellow";
		break;
	}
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
	string[] pathsfile = {AppDomain.CurrentDomain.BaseDirectory, "saveGame","states","state"+Convert.ToString(name.InnerText)+".xml"};
	Debug.Log(AppDomain.CurrentDomain.BaseDirectory);
	string fullPathfile = Path.Combine(pathsfile);
        doc.Save(fullPathfile);
    }
}
