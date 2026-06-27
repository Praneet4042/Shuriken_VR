
using UnityEngine;

public class EnemyEntity : BaseEntity
{
    [SerializeField] private int scoreValue = 10;

    private void OnMouseDown()
    {
        health.TakeDamage(34);
    }

    public override void OnDeath()
    {
        Debug.Log(entityname + "died! Score +" + scoreValue + "points");
        GameManager.instance.AddScore(scoreValue);
        gameObject.SetActive(false);
    }
}