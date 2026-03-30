using UnityEngine;
using UnityEngine.UI;

public class PlayerScript : MonoBehaviour
{
    public float speed = 6f;
    public Rigidbody2D rb;
    public int score = 0;
    public GameManager gameManager;
    public GameObject gameOverUI;
    public Text scoreText;
    public Text scoreTextBest;
    public GameObject[] images;
    public GameObject bigScore;
    public GameObject newImage;
    public AudioSource sound;
    public AudioClip[] soundClips;
    private int scoreMax = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreMax = PlayerPrefs.GetInt("BestScore", 0);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (!gameManager.gameOver)
            {
                rb.linearVelocity = new Vector2(0, speed);
                sound.PlayOneShot(soundClips[0]);
            }
        }

        Quaternion rotation = transform.rotation;
        Quaternion targetRotation = Quaternion.Euler(0, 0, 0);

        if (rb.linearVelocity.y > 0)
        {
            targetRotation = Quaternion.Euler(0, 0, 30);
        }
        else if (rb.linearVelocity.y < 0)
        {
            targetRotation = Quaternion.Euler(0, 0, -30);
        }
        else
        {
            targetRotation = Quaternion.Euler(0, 0, 0);
        }
        transform.rotation = Quaternion.RotateTowards(rotation, targetRotation, 500 * Time.deltaTime);
        if (gameManager.gameStarted)
        {
            BirdFree();
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Obstacle" || collision.gameObject.tag == "Floor")
        {
            GameEnd();
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "ScoreCheck")
        {
            score++;
        }
    }
    private void GameEnd()
    {
        gameManager.gameOver = true;
        rb.constraints = RigidbodyConstraints2D.FreezeAll;
        sound.PlayOneShot(soundClips[1]);
        Invoke("StopGame", 1.8f);
    }
    private void BirdFree()
    {
        if (!gameManager.gameOver)
        {
            rb.constraints = RigidbodyConstraints2D.None;
        }
    }
    private void StopGame()
    {
        Time.timeScale = 0;
        bigScore.SetActive(false);
        gameOverUI.SetActive(true);
        scoreText.text = score.ToString();
        if (score > scoreMax)
        {
            scoreMax = score;
            PlayerPrefs.SetInt("BestScore", scoreMax);
            newImage.SetActive(true);
        }
        scoreTextBest.text = scoreMax.ToString();
        if (score >= 5 && score < 15)
        {
            images[0].SetActive(true);
        }
        else if (score >= 15 && score < 30)
        {
            images[1].SetActive(true);
        }
        else if (score >= 30 && score < 50)
        {
            images[2].SetActive(true);
        }
        else if (score >= 50)
        {
            images[3].SetActive(true);
        }
    }
}
