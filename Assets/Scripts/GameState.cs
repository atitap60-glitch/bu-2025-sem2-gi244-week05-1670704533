using UnityEngine;

public class GameState : MonoBehaviour
{
    public int hitcount = 0;
    public const string ENEMY_TAG = ("Enemy");
    void OnTriggerEnter(Collider other)
    {
        /*
        if (other.gameObject.tag == "Enemy")
        {
            hitcount++;
        }
        */
        if (other.gameObject.gameObject.tag == ("Enemy"))
        {
            hitcount++;
        }

        if (hitcount >= 5)  
        {
            Debug.Log("game joeover");
            Time.timeScale = 0;
            
        }
    }
}
