using UnityEngine;
using UnityEngine.AI;

public class IceShardProjectile : MonoBehaviour
{
    private SpellData _data;

    // how much to slow the enemy (0.3 = 30% of normal speed)
    private const float SlowMultiplier = 0.3f;
    private const float SlowDuration = 3f;

    public void Initialize(SpellData data)
    {
        _data = data;
    }

    private void Start()
    {
        Destroy(gameObject, 20f);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player")) return;

        // deal damage
        if (collision.gameObject.TryGetComponent(out Health health))
            health.TakeDamage(_data.damage);

        // slow the enemy
        if (collision.gameObject.TryGetComponent(out EnemyMove enemy))
            enemy.ApplySlow(0.3f, 3f);

        // impact VFX
        if (_data.ImpactPrefabVFX != null)
            Instantiate(_data.ImpactPrefabVFX, collision.contacts[0].point,
                        Quaternion.identity);

        Destroy(gameObject);
    }

    
}