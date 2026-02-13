using UnityEngine;

public class HealthV1 : MonoBehaviour
{
    public int healt = 100;
    
    public void TakeDamage(int damage)
    {
        healt -= damage;
        if (healt <= 0)
        {
            Destroy(gameObject);
        }
    }
}
