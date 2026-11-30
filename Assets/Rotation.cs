using UnityEngine;

public class Rotation : MonoBehaviour
{

    [SerializeField]
    float speed = 2f;

    Vector3 StartPos;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartPos = transform.localPosition;
    }

    // Update is called once per frame
    void Update()
    {

        transform.Rotate(0, 0, speed * Time.deltaTime);

    }
}
