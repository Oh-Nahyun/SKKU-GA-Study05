using UnityEngine;

public class TaskTest : MonoBehaviour
{
    public Transform Cube;

    private void Update()
    {
        Cube.Rotate(new Vector3(0f, 0f, 90f * Time.deltaTime));
    }
}
