using UnityEngine;

public class Destroy : MonoBehaviour
{
    [SerializeField] GameObject point;
    private UI_Control uiControl;

    private void Start()
    {
        uiControl = FindFirstObjectByType<UI_Control>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.tag=="Player")
        {
            if(uiControl != null)
            {
                uiControl.Addscore(1);
            }
            Destroy(point);
        }
    }
}
