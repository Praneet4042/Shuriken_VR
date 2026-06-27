using Oculus.Interaction.Editor;
using UnityEngine;

public class HealthComponent : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField]
    private float maxhealth = 100f;
    private float _currenthealth = 0f;

    public float CurrentHealth => _currenthealth;

    public bool IsDead => (_currenthealth <= 0f);
    void Start()
    {
        _currenthealth = maxhealth;

    }

    // Update is called once per frame
    void Update()
    {
        //if (Input.GetKeyDown(KeyCode.Space))
        //{
        //    _currenthealth += 10;
        //    Debug.Log($"Current Health = {_currenthealth}");
        //}
        //TakeDamage(20);
    }

    public void TakeDamage(float amount)
    {
        if (IsDead) return;

        _currenthealth -= amount;
        _currenthealth = Mathf.Max(_currenthealth, 0f);
        Debug.Log("After taking DamageCurrent Heath is:"+_currenthealth);

        if (IsDead)
        {
            Die();
        }

    }

    public void Heal(float amount)
    {
        if (IsDead) return;

        _currenthealth += amount;
        _currenthealth = Mathf.Min(_currenthealth, maxhealth);
        Debug.Log("After taking heal Current Heath is:"+_currenthealth);
    }

    private void Die()
    {
        Debug.Log(gameObject.name+"Has died");
        GetComponent<BaseEntity>()?.OnDeath();
    }
}


