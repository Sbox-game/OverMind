using UnityEngine;
using TMPro;

public class StateManager : MonoBehaviour
{
    public static StateManager Instance;

    GameManager gm;

    [SerializeField] TextMeshProUGUI hp_amount;

    [SerializeField] TextMeshProUGUI sp_amount;

    [SerializeField] TextMeshProUGUI st_amount;

    [SerializeField] Animator hp_image;

    [SerializeField] Animator sp_image;

    [SerializeField] Animator st_image;
    

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        gm = GameManager.Instance;
    }

    void Update()
    {
        hp_amount.text = $"{gm.Hp}";
        sp_amount.text = $"{gm.Sp}";
        st_amount.text = $"{gm.St}";

        SetState(hp_amount, gm.Hp, hp_image);
        SetState(sp_amount, gm.Sp, sp_image);
        SetState(st_amount, gm.St, st_image);
    }

    void SetState(TextMeshProUGUI text, int amount, Animator anim)
    {
        if(amount >= 11)
        {
            text.color = Color.yellow;
            anim.SetInteger("Amount",2);
        }
        else if(amount <= 2)
        {
            text.color = Color.red;
            anim.SetInteger("Amount",0);
        }
        else
        {
            text.color = Color.white;
            anim.SetInteger("Amount",1);
        }
    }
}
