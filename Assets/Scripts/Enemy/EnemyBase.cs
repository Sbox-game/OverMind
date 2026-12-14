using Unity.VisualScripting;
using UnityEngine;

public class EnemyBase : MonoBehaviour, HitInterface
{
    Transform PlayerTs;

    [SerializeField] public MindSet enemyMind;

    [SerializeField] protected int hp = 1;
    [SerializeField] protected GameObject DamageParticle;

    protected Vector2 TargetDirection() => PlayerTs.position - transform.position;

    void Start()
    {
        if(PlayerTs == null)
        {
        GameManager.Instance.PlayerTs = GameObject.FindWithTag("Player").transform;
        PlayerTs = GameManager.Instance.PlayerTs;
        }
        else
        PlayerTs = GameManager.Instance.PlayerTs;

        Init();
    }

    protected virtual void Init()
    {}


    void OnCollisionEnter2D(Collision2D collision)
    {
        
    }    

    public void PlayerBulletHit(Vector3 pos)
    {
        TakeDamage(pos);
    }

    public virtual void TakeDamage(Vector3 pos)
    {
        hp -= GameManager.Instance.St;
        if(hp <= 0)
        {
            DeathMotion();
        }
        HitMotion(pos);
    }

    public float distance() => Vector2.Distance(PlayerTs.position,transform.position);

    protected virtual void DeathMotion()
    {
        SoundManager.instance.PlaySFX("EDeath");
        Instantiate(DamageParticle,transform.position,Quaternion.identity);
        GameManager.Instance.MindChange(enemyMind);
        Destroy(gameObject);
    }

    protected virtual void HitMotion(Vector3 pos)
    {
        SoundManager.instance.PlaySFX("EHit");
        Instantiate(DamageParticle,transform.position,Quaternion.identity);
    }
}
