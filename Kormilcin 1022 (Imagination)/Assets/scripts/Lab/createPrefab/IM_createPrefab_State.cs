using UnityEngine;

public class IM_createPrefab_State : MonoBehaviour
{
	public int id;
	public string name;
	public string color;
	private GameObject Collection;
    void Start()
    {
		Collection=GameObject.Find("IM_data");
		gameObject.transform.SetParent(Collection.transform);
		gameObject.tag = "State_prefab";
    }
}
