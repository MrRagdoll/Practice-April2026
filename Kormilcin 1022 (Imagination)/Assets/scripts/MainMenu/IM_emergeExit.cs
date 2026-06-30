using UnityEngine;
#if UNITY_EDITOR
    using UnityEditor;
#endif

public class IM_emergeExit : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
			#if UNITY_EDITOR
			    EditorApplication.isPlaying = false;
			#endif
        }
    }
}
