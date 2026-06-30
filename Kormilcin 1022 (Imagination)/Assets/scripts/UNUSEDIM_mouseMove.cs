using UnityEngine;

public class UNUSEDIM_mouseMove : MonoBehaviour
{
		
	public GameObject go;
	public float   sensitivity = 1F;
	private Camera  goCamera;
	private Vector3  MousePos;
	private float   MyAngle = 0F;

	void Start(){
		// Инициализируем кординаты мышки и ищем главную камеру
		goCamera = GetComponent<Camera>();
		go    = goCamera.transform.parent.gameObject;
	}
    void Update()
    {
    MousePos = Input.mousePosition;
    Vector3 mouseScreenPos = Input.mousePosition;
    Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(mouseScreenPos);
    if (Input.GetMouseButtonDown(0))
    {
	    float x = Input.GetAxis("Horizontal");
	    Debug.Log(x);
		Debug.Log("lbutton");
    }
     
    
    if (Input.GetKeyDown(KeyCode.Space))
    {
        Debug.Log("jump");
    }   
    }
      /// <summary>
  /// Скрипт управления камерой через мышку
  /// GameObject - объект, к которому привязана камера (вращаемся вокруг этого объекта)
  /// sensitivity - чувствительность мышки
  /// </summary>


  void FixedUpdate () {
    if(Input.GetMouseButton(1)) {
    MyAngle = 0;
      // расчитываем угол, как:
      // разница между позицией мышки и центром экрана, делённая на размер экрана
      //  (чем дальше от центра экрана тем сильнее поворот)
      // и умножаем угол на чуствительность из параметров
    MyAngle = sensitivity*((MousePos.x-(Screen.width/2))/Screen.width);
    goCamera.transform.RotateAround(go.transform.position, goCamera.transform.up, MyAngle);
    MyAngle = sensitivity*((MousePos.y-(Screen.height/2))/Screen.height);
    goCamera.transform.RotateAround(go.transform.position, goCamera.transform.right, -MyAngle);
  }
  }
}
