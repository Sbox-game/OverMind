using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    Rigidbody2D rb;

    SpriteRenderer sr;
    float input_x;
    float input_y;

    float ApplySp;
    Vector2 AddedForce;

    CameraMove cm;

    [SerializeField] float speed = 7;

    [SerializeField] Sprite Happy_1;
    [SerializeField] Sprite Happy_2;
    [SerializeField] Sprite Happy_3;
    [SerializeField] Sprite Mad_1;
    [SerializeField] Sprite Mad_2;
    [SerializeField] Sprite Mad_3;
    [SerializeField] Sprite Sad_1;
    [SerializeField] Sprite Sad_2;
    [SerializeField] Sprite Sad_3;
    [SerializeField] Sprite Funny_1;
    [SerializeField] Sprite Funny_2;
    [SerializeField] Sprite Funny_3;
    [SerializeField] Sprite Dead;

    List<Sprite> HappyList;
    List<Sprite> MadList;
    List<Sprite> SadList;
    List<Sprite> FunnyList;

    bool isdead = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        cm = Camera.main.GetComponent<CameraMove>();  
        
        HappyList = new List<Sprite>{Happy_1,Happy_2,Happy_3};
        MadList = new List<Sprite>{Mad_1,Mad_2,Mad_3};
        SadList = new List<Sprite>{Sad_1,Sad_2,Sad_3};
        FunnyList = new List<Sprite>{Funny_1,Funny_2,Funny_3};
    }

    void Update()
    {
        SetForm();
        input_x = Input.GetAxisRaw("Horizontal");
        input_y = Input.GetAxisRaw("Vertical");
    }

    void FixedUpdate() 
    {
        AddedForce = Vector2.Lerp(AddedForce,Vector2.zero,0.5f);
        ApplySp = Mathf.Clamp(GameManager.Instance.Sp - 4,0.5f,7);

        if(GameManager.Instance.Hp <= 0)
        {
            if(!isdead)
            {
               StartCoroutine(Death()); 
            }

            rb.linearVelocity = Vector2.zero;
            return;
        }
        rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, new Vector2(input_x,input_y).normalized*(speed+ApplySp) + AddedForce ,0.3f);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Hit(collision.gameObject);
    }

    public void Hit(GameObject obj)
    {
        if(obj.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            SoundManager.instance.PlaySFX("Hurt");
            cm.ShakeVec(0.5f,0.5f);
            AddedForce += (Vector2)(transform.position - obj.transform.position).normalized * 75;
            GameManager.Instance.Hp -= 1;
        }
    }

    
    void SetForm()
    {
        if(GameManager.Instance.Hp <= 0)
        {
            sr.sprite = Dead;
            return;
        }
        switch (GameManager.Instance.PlayerMind)
        {
            case MindSet.happy:
                sr.sprite = HappyList[GameManager.Instance.MindStr-1];
            break;

            case MindSet.madness:
                sr.sprite = MadList[GameManager.Instance.MindStr-1];
            break;

            case MindSet.sadness:
                sr.sprite = SadList[GameManager.Instance.MindStr-1];
            break;

            case MindSet.funny:
                sr.sprite = FunnyList[GameManager.Instance.MindStr-1];
            break;
        }

    }

    IEnumerator Death()
    {
        GetComponent<Collider2D>().enabled = false;
        yield return new WaitForSeconds(1f);
        GameManager.Instance.Hp = 5;
        SceneManager.LoadSceneAsync(GameManager.Instance.current_stage);
    }
}
