using UnityEngine;

public class Bread : MonoBehaviour
{
    public float movementSpeed;

    void Update()
    {
        transform.position += Vector3.right * movementSpeed * Time.deltaTime;
    }
}
