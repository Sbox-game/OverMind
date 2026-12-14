using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    float timer;
    void FixedUpdate()
    {
        timer += Time.deltaTime;

        if(timer >= 3)
        {
            Destroy(gameObject);
        }
    }
    
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.layer == LayerMask.NameToLayer("Wall"))
            Destroy(gameObject);

        if(collision.gameObject.layer != LayerMask.NameToLayer("Player")) return;
        
        collision.GetComponent<PlayerMovement>().Hit(gameObject);
        Destroy(gameObject);
    }
}
