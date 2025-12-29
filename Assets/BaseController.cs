using UnityEngine;

public class BaseController : MonoBehaviour
{
    public int hp = 500;

    public void TakeDamage(int damage)
    {
        hp -= damage;
        Debug.Log(gameObject.name + " Base HP: " + hp);

        if (hp <= 0)
        {
            Debug.Log(gameObject.name + " 被摧毀！");
            // 這裡可以加上遊戲結束邏輯
        }
    }
}