using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class controlReturn : MonoBehaviour
{
    public InputAction confirmControl;
    public canvasScript canvas;

    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (confirmControl.triggered)
        {
            canvas.menuStart();
        }
    }
    private void OnEnable()
    {
        confirmControl.Enable();
    }
    private void OnDisable()
    {
        confirmControl.Disable();
    }
}
