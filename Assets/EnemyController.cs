using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public float speed = 2f;
    public int hp = 100;
    public int attack = 10;
    private bool isAttacking = false;

    void Update()
    {
        if (!isAttacking)
        {
            // 向左移動（和玩家相反）
            transform.Translate(Vector2.left * speed * Time.deltaTime);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PlayerBase"))
        {
            isAttacking = true;
            other.GetComponent<BaseController>().TakeDamage(attack);
        }
    }

    public void TakeDamage(int damage)
    {
        hp -= damage;
        if (hp <= 0)
        {
            Destroy(gameObject);
        }
    }
}