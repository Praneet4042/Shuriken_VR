using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public static GameManager instance;
    private int _score = 0;

    private void Awake()
    {
        instance=this;
    }

   public void AddScore(int amount)
    {
        _score += amount;
        Debug.Log(("Score :-" + _score));
    }
}
