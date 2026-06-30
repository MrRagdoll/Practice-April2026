using UnityEngine;

public class IM_createPrefab_Isle : MonoBehaviour
{
	public int id;
	public string name;
	public string seed;
	public int[] coordinates = new int[2];
	private GameObject Collection;
    void Start()
    {
		Collection=GameObject.Find("IM_data");
		gameObject.transform.SetParent(Collection.transform);
		gameObject.tag = "Isle_prefab";
    }
}
