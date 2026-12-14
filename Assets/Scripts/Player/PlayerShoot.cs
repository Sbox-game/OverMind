using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    CameraMove cm;

    float ShootDelay = 0.5f;
    float ShootTimer = 0;

    [SerializeField] GameObject shootHand;

    [SerializeField] GameObject BulletObj;

    [SerializeField] GameObject PopParticleObj;


    void Awake()
    {
        cm = Camera.main.GetComponent<CameraMove>();   
    }

    void Update()
    {
        if(Input.GetMouseButton(0) && ShootTimer >= ShootDelay)
        {
            ShootTimer = 0;
            Shoot();
        }
    }

    void FixedUpdate()
    {
        ShootTimer += Time.fixedDeltaTime;
        float rotZ = Mathf.Atan2(ShootDir().y, ShootDir().x) * Mathf.Rad2Deg;
        shootHand.transform.rotation = Quaternion.Euler(0,0,rotZ);
    }

    public Vector3 ShootDir()
    {
        Vector3 mousePosition = Input.mousePosition;
        mousePosition.z = 0;
        mousePosition = Camera.main.ScreenToWorldPoint(mousePosition);
        mousePosition.z = 0;
        return (mousePosition - transform.position).normalized;
    }

    void Shoot()
    {
        SoundManager.instance.PlaySFX("Shoot");
        cm.ShakeVec(0.5f,0.5f);
        GameObject bullet = Instantiate(BulletObj, shootHand.transform.position + ShootDir()*2, Quaternion.identity);
        Instantiate(PopParticleObj, shootHand.transform.position + ShootDir()*2, Quaternion.identity);
        Rigidbody2D rb_b = bullet.GetComponent<Rigidbody2D>();
        PlayerBullet playerBullet = bullet.GetComponent<PlayerBullet>();
        playerBullet.bullet_mind = GameManager.Instance.PlayerMind;
        rb_b.linearVelocity = ShootDir()*40;
    }
}
