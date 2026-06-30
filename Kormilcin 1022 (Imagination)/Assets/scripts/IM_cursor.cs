using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IM_cursor : MonoBehaviour {

	public Transform cursor;
	
	void OnMouseDrag (){
	Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
	cursor.position = new Vector2(mousePos.x, cursor.position.y);
	}
}
