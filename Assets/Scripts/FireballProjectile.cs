using UnityEngine;

public class FireballProjectile : MonoBehaviour
{
    private SpellData _data;
    /*[SerializeField] private GameObject particle;*/

    public void Initialize(SpellData data)
    {
        _data = data;
    }

    /*private void ParticleSystem(GameObject gameObject)
    {
        Instantiate(gameObject,gameObject.transform.position, gameObject.transform.rotation);
    }*/



    private void Start()
    {
        Destroy(gameObject, 20f); // failsafe if it never hits
    }

    private void OnCollisionEnter(Collision collision)
    {
        /*ParticleSystem(GameObject);*/
        //Instantiate(_data.ImpactPrefabVFX, collision.contacts[0].point, Quaternion.identity);
        if (collision.gameObject.CompareTag("Player")) return;
        if (collision.gameObject.TryGetComponent(out Health health))
            health.TakeDamage(_data.damage);

        if (_data.ImpactPrefabVFX != null)
            Instantiate(_data.ImpactPrefabVFX, collision.contacts[0].point, Quaternion.identity);

        Destroy(gameObject);
        Destroy(gameObject);
    }
}