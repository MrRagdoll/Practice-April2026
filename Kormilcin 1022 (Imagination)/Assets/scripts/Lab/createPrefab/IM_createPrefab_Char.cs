using UnityEngine;

public class IM_createPrefab_Char : MonoBehaviour
{
	public int id;
	public int[] genome = new int[2];
	public string name;
	public int health;
	public int volition;
	public int energy;
	public int[] quest = new int[2]; //номер острова и квеста на нём
	public int fraction; //к какой фракции принадлежит
	private GameObject Collection;
    void Start()
    {
		Collection=GameObject.Find("IM_data");
		gameObject.transform.SetParent(Collection.transform);
		gameObject.tag = "Char_prefab";
    }
}
