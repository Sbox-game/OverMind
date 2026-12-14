using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

public class Goal : MonoBehaviour
{
    [SerializeField] List<GameObject> EnemyList;

    public string NextStage;
    public Sprite Opened;

    public bool UnLocked = false;

    bool touched = false;

    SpriteRenderer sr;
    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        CheckEnemy();
    }

    void CheckEnemy()
    {
        if(UnLocked) return;

        foreach(GameObject i in EnemyList)
        {
            if(i != null) return;
        }

        Debug.Log("UnLock");
        UnLocked = true;
        sr.sprite = Opened;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(!UnLocked || touched) return;
        if(collision.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            touched = true;
            GameManager.Instance.current_stage = NextStage;
            SceneManager.LoadSceneAsync(NextStage);

        }
    }
}
