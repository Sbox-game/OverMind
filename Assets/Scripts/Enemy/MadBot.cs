using UnityEngine;

public class MadBot : EnemyBase
{
    Rigidbody2D rb;
    Vector2 ForceAdd;

    float timer;
    float speed;

    protected override void Init()
    {
        rb = GetComponent<Rigidbody2D>();    
        speed = 0.5f;
    }

    void FixedUpdate()
    {
        timer += Time.deltaTime;
        ForceAdd *= 0.9f;
        
        if(timer >= 1f)
        {
            timer = 0;
            if(distance() <= 15)
            {
                Dash();
            }
        }

        if(distance() <= 10)
        {
            speed = Mathf.Lerp(speed,0.5f,0.3f);
            rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, TargetDirection()*speed + ForceAdd, 0.3f);
        }
        else rb.linearVelocity = Vector2.zero;
    }

    protected override void HitMotion(Vector3 pos)
    {
        Instantiate(DamageParticle,transform.position,Quaternion.identity);
        ForceAdd = (Vector2)(transform.position - pos).normalized * 25;
        SoundManager.instance.PlaySFX("EHit");
    }

    void Dash()
    {
        speed = 4;   
    }
}
