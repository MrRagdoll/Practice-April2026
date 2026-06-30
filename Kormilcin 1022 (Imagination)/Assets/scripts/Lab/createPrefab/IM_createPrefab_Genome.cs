using UnityEngine;

public class IM_createPrefab_Genome : MonoBehaviour
{
	public int id;
    public int gen1;//class
    public float gen2;//speed
    public int gen3;//health
    public int gen4;//volition
    public int gen5;//energy
    public bool gensex;
    public float genX;//jump
    public int dominance;
	private GameObject Collection;
    void Start()
    {
		Collection=GameObject.Find("IM_data");
		gameObject.transform.SetParent(Collection.transform);
		gameObject.tag = "Genome_prefab";
    }
}
