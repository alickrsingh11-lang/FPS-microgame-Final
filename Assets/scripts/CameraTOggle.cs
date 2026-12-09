using UnityEngine;

public class CameraTOggle : MonoBehaviour
{
public Camera firstPerson;
public Camera thirdPerson;  // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        thirdPerson.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.V))
        {
            firstPerson.enabled = !firstPerson.enabled;
            thirdPerson.enabled = !thirdPerson.enabled;
        }
    }
}
