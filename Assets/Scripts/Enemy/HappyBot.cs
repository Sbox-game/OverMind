using UnityEngine;

public class HappyBot : EnemyBase
{
    Rigidbody2D rb;

    Vector2 ForceAdd;

    protected override void Init()
    {
        rb = GetComponent<Rigidbody2D>();    
    }

    void FixedUpdate()
    {
        ForceAdd *= 0.9f;
        if(distance() <= 10)
        {
        rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, TargetDirection() + ForceAdd, 0.3f);
        }
        else rb.linearVelocity = Vector2.zero;
    }

    protected override void HitMotion(Vector3 pos)
    {
        Instantiate(DamageParticle,transform.position,Quaternion.identity);
        ForceAdd = (Vector2)(transform.position - pos).normalized * 25;
        SoundManager.instance.PlaySFX("EHit");
    }
}
