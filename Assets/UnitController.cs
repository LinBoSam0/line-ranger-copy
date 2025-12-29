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
        // 攻擊敵人
        if (other.CompareTag("Enemy"))
        {
            isAttacking = true;
            EnemyController enemy = other.GetComponent<EnemyController>();
            if (enemy != null)
            {
                enemy.TakeDamage(attack);
            }
        }
        // 攻擊敵方基地
        else if (other.CompareTag("EnemyBase"))
        {
            isAttacking = true;
            BaseController baseCtrl = other.GetComponent<BaseController>();
            if (baseCtrl != null)
            {
                baseCtrl.TakeDamage(attack);
            }
            Die(); // 攻擊基地後自爆
        }
    }

    // 玩家角色受傷
    public void TakeDamage(int damage)
    {
        hp -= damage;
        Debug.Log(gameObject.name + " HP: " + hp);

        if (hp <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log(gameObject.name + " 死亡！");
        Destroy(gameObject);
    }
}