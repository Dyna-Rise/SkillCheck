using System.Collections;
using UnityEngine;

public class PigController : MonoBehaviour
{
    public float toFallTime; //落下までの時間

    void Start()
    {
        //コルーチン発動
        StartCoroutine(PigColliderControl());
    }

    IEnumerator PigColliderControl()
    {
        //変数toFallTime秒待つ
        yield return new WaitForSeconds(toFallTime);
        //ピッグのコライダーを取得して無効化
        GetComponent<CircleCollider2D>().enabled = false;

        //1秒待つ
        yield return new WaitForSeconds(1);
        //ピッグのコライダーを取得して有効化
        GetComponent<CircleCollider2D>().enabled = true;
    }

    //Deadタグにぶつかったら削除
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Dead")
        {
            Destroy(gameObject);
        }
    }
}
