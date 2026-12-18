using UnityEngine;
using UnityEngine.UI;

public class ScoreHUD : MonoBehaviour
{
    private GameManager gameManager;
    [SerializeField] private Text gameScoreText;

    void OnEnable()
    {
        if (gameManager == null)
        {
            gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        }
        
        gameManager.OnEnemyKilled += ChangeScore;
    }

    void OnDisable()
    {
        gameManager.OnEnemyKilled -= ChangeScore;
    }

    void ChangeScore(int score)
    {
        gameScoreText.text = score.ToString();
    }
}
