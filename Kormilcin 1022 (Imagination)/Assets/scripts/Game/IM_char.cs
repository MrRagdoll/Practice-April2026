using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IM_char : MonoBehaviour {
    public int health = 100;
    public int volition = 100;
    public int energy = 100;
    
    public int[] rate = new int[4];

    private int bullets = 0;
    
    public float speed = 5.5f;
    float jumpHeight = 2.2f;
    float damage = 1.75f;
    float armor = 1.75f;
    bool isAlive = true;
    bool hasKey = false;
    bool isGamePaused = false;
    string playerName = "Robert";
    Vector3 startPosition = new Vector3(0f, 1f, 0f);
    Vector3 jumpForce = new Vector3(0f, 5f, 0f);
    
	// Use this for initialization
	void Start () {
		int tmpEndurance = health;
		int tmpVitality = volition;
		int tmpStamina = energy;
		bool tmpAlive = isAlive;
		Debug.Log("8888888: " + playerName);
		transform.position = startPosition;
		int[] numbers = new int[3];
		numbers[0] = 10;
        numbers[1] = 20;
        numbers[2] = 30;
        Debug.Log("11111555555: " + numbers[1]);
        
        string[] names1 = { "Anya", "Bob", "Sonya" };

        Debug.Log("123456, " + names1[0]);
        
        
        List<string> names2 = new List<string>() { "Anya", "Bob", "Sonya" };

        names2.Add("Tina");
        names2.Add("Leo");

        names2.RemoveAt(0);

        Debug.Log("11111111111: " + names2.Count);
	}
	
	// Update is called once per frame
	void Update () {
        float tmpSpeed = speed;
		
	}
	
}
