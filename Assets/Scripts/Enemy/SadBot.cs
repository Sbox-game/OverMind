using System;
using UnityEngine;

public class SadBot : EnemyBase
{
    Rigidbody2D rb;
    Vector2 ForceAdd;

    [SerializeField] GameObject Bullet;
    [SerializeField] GameObject PopParticle;

    float timer;

    protected override void Init()
    {
        rb = GetComponent<Rigidbody2D>();    
    }

    void FixedUpdate()
    {
        timer += Time.deltaTime;

        if(timer >= 1.5f)
        {
            timer = 0;
            if(distance() <= 15)
            {
                Shoot();
            }
        }

        ForceAdd *= 0.9f;
        if(distance() <= 15)
        {
            rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, ForceAdd, 0.3f);
        }
        else rb.linearVelocity = Vector2.zero;
    }

    protected override void HitMotion(Vector3 pos)
    {
        Instantiate(DamageParticle,transform.position,Quaternion.identity);
        ForceAdd = (Vector2)(transform.position - pos).normalized * 25;
        SoundManager.instance.PlaySFX("EHit");
    }

    void Shoot()
    {
        GameObject bullet = Instantiate(Bullet, (Vector2)transform.position, Quaternion.identity);
        Instantiate(PopParticle, transform.position, Quaternion.identity);
        Rigidbody2D b_rb = bullet.GetComponent<Rigidbody2D>();
        b_rb.linearVelocity = TargetDirection()*1.5f;
    }
}
