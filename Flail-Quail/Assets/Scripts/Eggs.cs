using UnityEngine;

public class Eggs : MonoBehaviour
{
    public float movementSpeed;

    void Update()
    {
        transform.position += Vector3.right * movementSpeed * Time.deltaTime;
    }
}
