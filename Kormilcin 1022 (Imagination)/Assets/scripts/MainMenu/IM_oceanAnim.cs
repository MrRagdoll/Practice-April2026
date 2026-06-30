using UnityEngine;

public class IM_oceanAnim : MonoBehaviour
{
    float IM_pos = 0f;
    public float IM_speed = -0.03f;
    void Update()
    {
        if(IM_pos<=-1f||IM_pos>=1f)
        {
            IM_pos = 0f;
        }
        IM_pos = IM_pos+IM_speed;
		gameObject.transform.position=new Vector3(0, 0, IM_pos);
    }
}
