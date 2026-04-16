using UnityEngine;

public class CombatSystem : MonoBehaviour
{
    public CardStats PlayerCard;
    public CardStats EnemyCard;

    public Transform playerPos;
    public Transform enemyPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CardLocate();

        if (PlayerCard.GetAttack() >= EnemyCard.GetAttack())
        {
            StartCoroutine(AttackPlayer());
        }
        else
        {
            AttackEnemy();
        }
    }

    private void CardLocate()
    {
        PlayerCard.transform.parent = playerPos;
        PlayerCard.transform.localPosition = Vector3.zero; // new Vector(0.0.0)
        PlayerCard.GetComponent<SpriteRenderer>().flipX = true;

        EnemyCard.transform.parent = enemyPos;
        EnemyCard.transform.localPosition = Vector3.zero ; // new Vector(0.0.0)

    }

    private void AttackPlayer()
    {
        yield return new WaitForSeconds(1);
        Destroy(EnemyCard.gameObject);
    }

    private void AttackEnemy()
    {
        yield return new WaitForSeconds(1);
        Destroy(PlayerCard.gameObject);
    }
}
    