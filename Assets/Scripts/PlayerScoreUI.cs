using NUnit.Framework;
using TMPro;
using UnityEngine;

public class PlayerScoreUI : MonoBehaviour
{
    public static PlayerScoreUI Instance { get; private set; }

    [SerializeField] private TextMeshProUGUI scoreText;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        } 
        Instance = this;
    }
       
    //We have no restart game, we don't need to set the score to 0
    public void AddScore()
    {
        int currentScore = int.Parse(scoreText.text);
        currentScore++;
        scoreText.text = currentScore.ToString();
    }
}
