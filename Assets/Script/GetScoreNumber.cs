using UnityEngine;
using UnityEngine.UI;

public class GetScoreNumber : MonoBehaviour
{
    public PlayerScript player;
    public Text scoreText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        scoreText.text = player.score.ToString();
    }
}
