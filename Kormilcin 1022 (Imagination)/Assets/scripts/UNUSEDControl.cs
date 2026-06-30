using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class UNUSEDControl : MonoBehaviour {
	public float speed = 5f;
	
	void Update () {
		float x = 0f;
        if (Input.GetKey(KeyCode.A)||Input.GetKey(KeyCode.LeftArrow))
            x -= 1f;
        if (Input.GetKey(KeyCode.D)||Input.GetKey(KeyCode.RightArrow))
            x += 1f;

        transform.Translate(Vector3.right * x * speed * Time.deltaTime);
	}
}
