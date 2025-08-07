using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class player : MonoBehaviour
{
    public Rigidbody ball;
    public float ballforce;
    public Text score;

    void Start()
    {
    }

    void Update()
    {
        score.text = ball.position.z.ToString("0");

        if (Input.GetKey("w"))
            ball.AddForce(0f, 0f, ballforce);

        if (Input.GetKey("a"))
            ball.AddForce(-ballforce, 0f, 0f);

        if (Input.GetKey("d"))
            ball.AddForce(ballforce, 0f, 0f);

        if (ball.position.y < -5)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Obstacle")
        {
            Debug.Log("Game Over: Hit an obstacle!");
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
