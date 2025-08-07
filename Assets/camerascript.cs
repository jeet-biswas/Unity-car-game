using UnityEngine;

public class camerascript : MonoBehaviour
{
    public Transform ballposition;
    public Vector3 distance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = ballposition.position - distance;
    }
}
