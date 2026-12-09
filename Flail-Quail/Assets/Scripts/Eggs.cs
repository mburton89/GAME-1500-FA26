using System.Threading;
using UnityEngine;

public class Eggs : MonoBehaviour
{
    public float movementSpeed;

    void Update()
    {
        switch(tag)
        {
            case "Egg Copy 1":
                transform.position += new Vector3(1f, 1f, 0f) * movementSpeed * Time.deltaTime;
                break;
            case "Egg Copy 2":
                transform.position += new Vector3(1f, 0.5f, 0f) * movementSpeed * Time.deltaTime;
                break;
            case "Egg Copy 3":
                transform.position += new Vector3(1f, 0f, 0f) * movementSpeed * Time.deltaTime;
                break;
            case "Egg Copy 4":
                transform.position += new Vector3(1f, -0.5f, 0f) * movementSpeed * Time.deltaTime;
                break;
            case "Egg Copy 5":
                transform.position += new Vector3(1f, -1f, 0f) * movementSpeed * Time.deltaTime;
                break;
        }
    }
}
