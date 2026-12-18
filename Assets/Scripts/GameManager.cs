using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager :  Singleton<GameManager>
{
    [SerializeField]private int currentScore;
    public event Action<int> OnEnemyKilled;
    public List<GameObject> enemies = new List<GameObject>();
    [SerializeField]private Text ScoreHUD;

    public void AddScore(int score)
    {
        currentScore += score;
    }

    public void AddEnemiesToList(GameObject enemy)
    {
        enemies.Add(enemy);
    }    
    
    public void RemoveEnemiesFromList(GameObject enemy)
    {
        enemies.Remove(enemy);
        AddScore(10);
        OnEnemyKilled?.Invoke(currentScore);
    }
}
