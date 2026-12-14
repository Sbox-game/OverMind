using System;
using System.Diagnostics;
using UnityEngine;
public enum MindSet
{
    happy,
    madness,
    sadness,
    funny
}
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int Hp = 5;

    public int Sp = 5;

    public int St = 5;

    int hp;

    int sp;

    int st;

    public int MindStr = 1;

    public string current_stage = "Stage_1";

    public Transform PlayerTs;

    public MindSet PlayerMind = MindSet.happy;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            Hp = 5;
            Sp = 5;
            St = 5;
            
        }
        else
        {
            Destroy(gameObject);
        }
        
    }

    void Update()
    {
        
    }


    public void MindChange(MindSet mindSet)
    {
        if(PlayerMind == mindSet) 
            MindStr = Mathf.Min(MindStr+1,3);
        else
            MindStr -= 1;
        
        if(MindStr <= 0)
        {
            MindStr = 1;
            PlayerMind = mindSet;
        }

        CalculateState(mindSet);
    }

    public void CalculateState(MindSet mindSet)
    {
        hp = Hp;
        sp = Sp;
        st = St;

        switch(mindSet)
        {
            case MindSet.happy:
                ApplyHappy();
            break;
            case MindSet.madness:
                ApplyMad();
            break;
            case MindSet.sadness:
                ApplySad();
            break;
            case MindSet.funny:
                ApplyFun();
            break;

            default:
            break;
        }

        Hp = Mathf.Clamp(hp,1,11);
        Sp = Mathf.Clamp(sp,1,11);
        St = Mathf.Clamp(st,1,11);
    }

    void ApplyHappy()
    {
        Camera.main.GetComponent<CameraMove>().BlendGBColor(Color.limeGreen);
        switch (MindStr)
        {
            case 1:
                hp += 2;
                sp -= 1;
                st -= 1;
            break;
            case 2:
                hp += 3;
                sp -= 1;
                st -= 1;
            break;
            case 3:
                hp = 11;
                sp -= 1;
                st -= 1;
            break;
            default:
            break;
        }
    }

    void ApplySad()
    {
        Camera.main.GetComponent<CameraMove>().BlendGBColor(Color.aquamarine);
        switch (MindStr)
        {
            case 1:
                hp += 2;
                sp -= 1;
                st -= 2;
            break;
            case 2:
                hp += 2;
                sp -= 1;
                st -= 2;
            break;
            case 3:
                hp += 4;
                sp -= 1;
                st -= 2;
            break;
            default:
            break;
        }
    }

    void ApplyMad()
    {
        Camera.main.GetComponent<CameraMove>().BlendGBColor(Color.red);
        switch (MindStr)
        {
            case 1:
                st += 4;
            break;
            case 2:
                hp -= 1;
                sp += 2;
                st += 2;
            break;
            case 3:
                hp -= 2;
                sp += 2;
                st = 11;
            break;
            default:
            break;
        }
    }

    void ApplyFun()
    {
        Camera.main.GetComponent<CameraMove>().BlendGBColor(Color.yellow);
        switch (MindStr)
        {
            case 1:
                hp += 1;
                sp += 2;
                st += 1;
            break;
            case 2:
                hp -= 1;
                sp += 3;
                st += 1;
            break;
            case 3:
                hp -= 2;
                sp = 11;
                st += 1;
            break;
            default:
            break;
        }
    }
    
}
