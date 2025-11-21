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
            // 在這裡觸發攻擊邏輯
        }
    }
}