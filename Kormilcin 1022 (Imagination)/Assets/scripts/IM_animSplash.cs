using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IM_animSplash : MonoBehaviour {
	public float param0;
	public float param1;
	public float param2;
	public int param3;
	private GameObject IM_Canvas;
	void Start(){
		IM_Canvas=GameObject.Find("Menu_canvas");
		gameObject.transform.SetParent(IM_Canvas.transform);
		gameObject.transform.localScale=new Vector3(param0,param0,param0);
		gameObject.transform.position=new Vector3(0,0,0);
	}
	void Update(){
		Anim(param1,param2,param3);
	}
	public void Anim (float IM_scale, float IM_rotate, int IM_time)
	{
		transform.localPosition=new Vector3(0,0,0);
		transform.localScale *= IM_scale;
		transform.Rotate(0, 0, IM_rotate * Time.deltaTime);
		Destroy(gameObject,IM_time);
	}
		
}
