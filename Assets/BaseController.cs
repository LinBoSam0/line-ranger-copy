using UnityEngine;

public class BaseController : MonoBehaviour
{
    public int hp = 500;
    public GameManager gameManager;
    public string baseName; // "PlayerBase" 或 "EnemyBase"

    public void TakeDamage(int damage)
    {
        hp -= damage;
        Debug.Log(baseName + " HP: " + hp);

        if (hp <= 0)
        {
            Debug.Log(baseName + " 被摧毀！");
            if (gameManager != null)
            {
                if (baseName == "EnemyBase")
                {
                    gameManager.EndGame("Victory!");
                }
                else if (baseName == "PlayerBase")
                {
                    gameManager.EndGame("Game Over!");
                }
            }
            Debug.Log("呼叫結束畫面！");
        }
    }
} 