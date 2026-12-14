using UnityEngine;

public class CameraMove : MonoBehaviour
{
    Vector3 FollowPos;

    Vector3 ShackVec;
    float ShakeTime;

    float ShakeAmount;

    [SerializeField] Transform PlayerTs;

    [SerializeField] PlayerShoot ps;
    
    Color init_color;

    void Start()
    {
        init_color = Camera.main.backgroundColor;
        PlayerTs = GameObject.FindWithTag("Player").transform;
        ps = PlayerTs.gameObject.GetComponent<PlayerShoot>();
    }


    void FixedUpdate()
    {
        Camera.main.backgroundColor = Color.Lerp(Camera.main.backgroundColor, init_color, 0.1f);
    }

    void LateUpdate()
    {
        ShackVec = Random.onUnitCircle;
        ShakeTime = Mathf.Max(0,ShakeTime - Time.fixedDeltaTime);
        if(ShakeTime <= 0) ShakeAmount = 0;
        FollowPos = Vector3.Lerp(FollowPos,PlayerTs.position + ps.ShootDir(), 0.2f);
        transform.position = Vector3.Lerp(transform.position, FollowPos + ShackVec*ShakeAmount + new Vector3(0,0,-10), 0.4f);
    }

    public void ShakeVec(float time = 0, float amount = 1)
    {
        ShakeTime += time;
        ShakeAmount = Mathf.Max(ShakeAmount,amount);
    }

    public void BlendGBColor(Color c)
    {
        Camera.main.backgroundColor = Color.Lerp(Camera.main.backgroundColor, c, 0.2f);
    }
}