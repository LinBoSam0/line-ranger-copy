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
            transform.Translate(Vector2.left * speed * Time.deltaTime);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PlayerUnit"))
        {
            isAttacking = true;
            UnitController unit = other.GetComponent<UnitController>();
            if (unit != null)
            {
                unit.TakeDamage(attack);
            }
        }
        else if (other.CompareTag("PlayerBase"))
        {
            isAttacking = true;
            BaseController baseCtrl = other.GetComponent<BaseController>();
            if (baseCtrl != null)
            {
                baseCtrl.TakeDamage(attack);
            }
            Die(); // 攻擊基地後自爆消失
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
        Destroy(gameObject);
    }
}