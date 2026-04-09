using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private HoopBottom ringScore;

    private void OnEnable()
    {
        ringScore.OnScore += HandleRingScored;
    }

    private void OnDisable()
    {
        ringScore.OnScore -= HandleRingScored;
    }

    private void HandleRingScored()
    {
        PlayerScoreUI.Instance.AddScore();
        AudioManager.Instance.PlayReward();
        EffectsManager.Instance.PlayEffect();
    }
}
