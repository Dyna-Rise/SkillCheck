using UnityEngine;

public class BearController : MonoBehaviour
{
    public float toFallTime; //落下までの時間

    void Start()
    {
        //変数toFallTime後にメソッド発動
        Invoke("BearColliderNone", toFallTime);
    }

    //ベアのコライダーをなくす
    void BearColliderNone()
    {
        //ベアのコライダーを取得して無効化
        GetComponent<CapsuleCollider2D>().enabled = false;
        //1秒後にコライダー復活のメソッド発動
        Invoke("BearColliderReturn", 1);
    }

    //ベアのコライダー復活のメソッド
    void BearColliderReturn()
    {
        GetComponent<CapsuleCollider2D>().enabled = true;
    }

    //Deadタグにぶつかったら削除
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Dead")
        {
            Destroy(gameObject);
        }
    }
}
