using UnityEngine;

public class BaseEntity : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] protected string entityname = "";

    protected HealthComponent health;
    protected virtual void Start()
    {
       health = GetComponent<HealthComponent>();
        if (health == null )
        {
            Debug.LogWarning(entityname + "is missing a health component");
        }
    }

    public virtual void OnDeath()
    {
        Debug.Log(entityname + "base OnDeath called");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
