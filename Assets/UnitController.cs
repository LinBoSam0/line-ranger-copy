using UnityEngine;

public class UnitController : MonoBehaviour
{
    public float speed = 2f;
    public int hp = 100;
    public int attack = 10;
    private bool isAttacking = false;

    void Update()
    {
        if (!isAttacking)
        {
            transform.Translate(Vector2.right * speed * Time.deltaTime);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            isAttacking = true;
            // 攻擊敵人
            EnemyController enemy = other.GetComponent<EnemyController>();
            if (enemy != null)
            {
                enemy.TakeDamage(attack);
            }
        }
    }

    public void TakeDamage(int damage)
    {
        hp -= damage;
        if (hp <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log(gameObject.name + " 死亡！");
        Destroy(gameObject); // 消失
    }
}