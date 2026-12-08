using Unity.VisualScripting;
using UnityEngine;

public class LogicScript : MonoBehaviour
{
    public GameObject player;
    public string currentItem;
    public GameObject InvCanvas;
    public InputActionScript inputActionScript;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void InvSetFalse()
    {
        InvCanvas.SetActive(false);
        inputActionScript.open = false;
    } 
}
