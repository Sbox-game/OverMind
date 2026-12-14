using UnityEngine;

public class PlayerBullet : MonoBehaviour
{
    public Sprite happy;
    public Sprite mad;
    public Sprite sad;
    public Sprite fun;

    public GameObject Yay;

    public GameObject Grr;

    public GameObject Sob;

    public GameObject Ha;

    public MindSet bullet_mind;

    float timer;

    void Start()
    {
        GetComponent<SpriteRenderer>().sprite = bullet_mind switch
        {
            MindSet.happy => happy,
            MindSet.madness => mad,
            MindSet.sadness => sad,
            MindSet.funny => fun,
            _ => fun
        };
    }

    void FixedUpdate()
    {
        timer += Time.deltaTime;

        if(timer >= 5)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.layer == LayerMask.NameToLayer("Player")) return;
        
        if(collision.TryGetComponent<HitInterface>(out HitInterface hit))
            hit.PlayerBulletHit(transform.position);
        
        Instantiate(
        bullet_mind switch
        {
            MindSet.happy => Yay,
            MindSet.madness => Grr,
            MindSet.sadness => Sob,
            MindSet.funny => Ha,
            _ => Ha
        }
        ,transform.position,Quaternion.identity);
        
        Destroy(gameObject);
    }

}
