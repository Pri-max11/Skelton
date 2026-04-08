using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public int damage = 20;          // Normal bug damage
    public int bossDamage = 30;      // Boss damage
    public float attackRange = 1f;
    public LayerMask bugLayer;       // Assign "Bug" and "Boss" layers in Unity

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Attack();
        }
    }

    void Attack()
    {
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(transform.position, attackRange, bugLayer);

        foreach (Collider2D enemy in hitEnemies)
        {
            // Check if it's a normal bug
            BugHealth bug = enemy.GetComponent<BugHealth>();
            if (bug != null)
            {
                bug.TakeDamage(damage);
                continue;
            }

            // Check if it's the Boss
            BossBug boss = enemy.GetComponent<BossBug>();
            if (boss != null)
            {
                boss.TakeDamage(bossDamage);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
