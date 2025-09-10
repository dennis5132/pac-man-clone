using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class UISelectScript : MonoBehaviour
{
    public Vector2 firstOption;
    public Vector2 secondOption;
    public Vector2 thirdOption;

    public InputAction selectControls;
    public InputAction confirmControl;
    public float selectDir;
    public float confirmbtn;

    public bool thirdPresent;
    public Transform Transform;

    private float previousSelectDir = 0f; // Nieuwe variabele om vorige input bij te houden
    float previousConfirmValue;

    public canvasScript canvas;

    void Start()
    {
        Transform.position = firstOption;
    }

    void Update()
    {
        selectDir = selectControls.ReadValue<float>();
        confirmbtn = confirmControl.ReadValue<float>();

        // Alleen actie uitvoeren als de richting net is veranderd (edge detection)
        if (selectDir != 0 && previousSelectDir == 0)
        {
            if (selectDir == -1)
            {
                if (Transform.position.y == secondOption.y)
                {
                    Transform.position = firstOption;
                }
                else if (Transform.position.y == thirdOption.y)
                {
                    Transform.position = secondOption;
                }
            }
            else if (selectDir == 1)
            {
                if (Transform.position.y == secondOption.y && thirdPresent)
                {
                    Transform.position = thirdOption;
                }
                else if (Transform.position.y == firstOption.y)
                {
                    Transform.position = secondOption;
                }
            }
        }

        // Update de vorige richting
        previousSelectDir = selectDir;

        float currentValue = confirmControl.ReadValue<float>();
        

        if (confirmControl.triggered)
        {
            if (transform.position.y == firstOption.y)
            {
                    canvas.startgame();
            }
            if (transform.position.y == secondOption.y)
            {
                if (thirdPresent)
                {
                    canvas.controlStart();
                }
                else 
                {
                    canvas.menuStart();
                }
                    
            }
            if (transform.position.y == thirdOption.y)
            {
                canvas.stopgame();
            }
        }
        
        previousConfirmValue = currentValue;
    }

    private void OnEnable()
    {
        selectControls.Enable();
        confirmControl.Enable();
    }

    private void OnDisable()
    {
        selectControls.Disable();
        confirmControl.Disable();
    }
}

//{
//    public Vector2 firstOption;
//    public Vector2 secondOption;
//    public Vector2 thirdOption;

//    public InputAction selectControls;
//    public InputAction confirmControl;
//    public float selectDir;

//    public bool thirdPresent;
//    public bool keyRelease;
//    public RectTransform rectTransform;

//    // Start is called before the first frame update
//    void Start()
//    {
//        rectTransform.position = new Vector2(firstOption.x, firstOption.y);
//    }

//    // Update is called once per frame
//    void Update()
//    {
//        selectDir = selectControls.ReadValue<float>(); 
//        if (selectDir == -1)
//        {
//            if (rectTransform.position.y == secondOption.y)
//            {
//                rectTransform.position = firstOption;
//            }
//            if (rectTransform.position.y == thirdOption.y)
//            {
//                rectTransform.position = secondOption;
//            }
//        }

//        if (selectDir == 1)
//        {
//            if (rectTransform.position.y == secondOption.y && thirdPresent == true)
//            {
//                rectTransform.position = thirdOption;
//            }
//            if (rectTransform.position.y == firstOption.y)
//            {
//                rectTransform.position = secondOption;
//            }
//        }

//    }
//    private void OnEnable()
//    {
//        selectControls.Enable();
//    }
//    private void OnDisable()
//    {
//        selectControls.Disable();
//    }
//}
