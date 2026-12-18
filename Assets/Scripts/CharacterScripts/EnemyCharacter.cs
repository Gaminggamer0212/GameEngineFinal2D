using UnityEngine;

public class EnemyCharacter : BaseCharacter
{
    private GameManager gameManager;

    void OnEnable()
    {
        if (gameManager == null)
        {
            gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        }
        
        gameManager.AddEnemiesToList(this.gameObject);
    }

    void OnDisable()
    {
        gameManager.RemoveEnemiesFromList(this.gameObject);
    }

    protected override void Death()
    {
        base.Death();
        
        this.gameObject.SetActive(false);
    }
}
