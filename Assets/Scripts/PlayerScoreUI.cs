using NUnit.Framework;
using TMPro;
using UnityEngine;

public class PlayerScoreUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;

    // Handles events for ring scoring, right now we only have 1 ring, but we can easily add more in the future
    [SerializeField] private RingScore ringScore;

    private void OnEnable()
    {
        ringScore.OnScore += UpdateScore;
    }

    private void OnDisable()
    {
        ringScore.OnScore -= UpdateScore;
    }

    private void UpdateScore()
    {
        //Don't need to save scores for now, just need to update the UI
        int currentScore = int.Parse(scoreText.text);
        currentScore++;
        scoreText.text = currentScore.ToString();
    }
}
