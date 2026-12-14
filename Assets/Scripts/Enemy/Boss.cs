using System.Collections.Generic;
using UnityEngine;

public class Boss : EnemyBase
{
    Rigidbody2D rb;
    Vector2 ForceAdd;

    Animator anim;

    [SerializeField] GameObject Bullet;
    [SerializeField] GameObject PopParticle;

    float timer;
    float mindTimer;

    float speed = 2;

    int mind = 0;

    protected override void Init()
    {
        rb = GetComponent<Rigidbody2D>();    
        anim = GetComponent<Animator>();
    }

    void FixedUpdate()
    {
        ForceAdd *= 0.9f;
        timer += Time.deltaTime;
        mindTimer += Time.deltaTime;

        if(timer >= 1.5f && enemyMind == MindSet.sadness)
        {
            timer = 0;
            Shoot();
        }

        if(timer >= 0.6f && enemyMind == MindSet.happy)
        {
            timer = 0;
            Shoot();
        }

        if(timer >= 1f && enemyMind == MindSet.madness)
        {
            timer = 0;
            Shoot();
        }

        rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, TargetDirection()*speed + ForceAdd, 0.3f);

        if(mindTimer >= 7f)
        {
            mindTimer = 0;
            MindChange();
        }
    }

    protected override void HitMotion(Vector3 pos)
    {
        Instantiate(DamageParticle,transform.position,Quaternion.identity);
        ForceAdd = (Vector2)(transform.position - pos).normalized * 25;
        GameManager.Instance.MindChange(enemyMind);
        SoundManager.instance.PlaySFX("EHit");
    }

    protected override void DeathMotion()
    {
        SoundManager.instance.PlaySFX("EDeath");
        Instantiate(DamageParticle,transform.position,Quaternion.identity);
        Destroy(gameObject);
    }

    void Shoot()
    {
        GameObject bullet = Instantiate(Bullet, (Vector2)transform.position, Quaternion.identity);
        Instantiate(PopParticle, transform.position, Quaternion.identity);
        Instantiate(PopParticle, transform.position, Quaternion.identity);
        Instantiate(PopParticle, transform.position, Quaternion.identity);
        Rigidbody2D b_rb = bullet.GetComponent<Rigidbody2D>();
        b_rb.linearVelocity = TargetDirection()*1.2f;
    }


    void MindChange()
    {
        SoundManager.instance.PlaySFX("Robot");
        if(mind == 3) mind = 0;
        else mind += 1;

        enemyMind = (MindSet)mind;

        if(enemyMind == MindSet.happy) 
        {
            speed = 2;
        }
        if(enemyMind == MindSet.madness) 
        {
            speed = 1;
        }
        if(enemyMind == MindSet.sadness) 
        {
            speed = 0;
        }
        if(enemyMind == MindSet.funny) 
        {
            speed = 4;
        }

        anim.SetInteger("Mind", mind);
    }
}