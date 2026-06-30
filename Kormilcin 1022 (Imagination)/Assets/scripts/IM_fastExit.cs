using UnityEngine;
#if UNITY_EDITOR
    using UnityEditor;
#endif

public class IM_fastExit : MonoBehaviour {
	public void IM_Exit()
    {
        Application.Quit();
		#if UNITY_EDITOR
		    EditorApplication.isPlaying = false;
		#endif
    }
}
