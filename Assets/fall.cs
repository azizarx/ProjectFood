using UnityEngine;

public class fall : MonoBehaviour
{
    public float rotationSpeed = 100f;

    private void Update()
    {
        transform.Rotate(Vector3.forward * rotationSpeed * Time.deltaTime);
        transform.Translate(Vector3.down * Time.deltaTime * 5, Space.World);
    }
}
