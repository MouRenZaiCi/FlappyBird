using UnityEngine;

public class CreateObstacle : MonoBehaviour
{
    public GameObject[] obstacles;
    public Transform spawnPoint;
    public bool isStart = true;
    public float timeInterval = 1f;
    public GameManager gameManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (gameManager.gameStarted && !gameManager.gameOver)
        {
            if (isStart)
            {
                Instantiate(obstacles[Random.Range(0, obstacles.Length)], spawnPoint.position, spawnPoint.rotation);
                Invoke("ResetisStart", timeInterval);
                isStart = false;
            }
        }
    }
    public void ResetisStart()
    {
        isStart = true;
    }
}
