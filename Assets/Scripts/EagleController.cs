using UnityEngine;

public class EagleController : MonoBehaviour
{
    GameObject player; //検索対象
    public float searchRange; //索敵範囲
    int sinTime = 50; //Sin関数に使う反復スピードの係数

    void Start()
    {
        //プレイヤー情報を取得
        player = GameObject.FindGameObjectWithTag("Player");
    }

    void Update()
    {
        //プレイヤーとの直線距離を取得
        float dis = Vector2.Distance(player.transform.position, transform.position);

        //範囲内なら
        if (dis < searchRange)
        {
            //2者間の差をｘ成分（底辺）、ｙ成分（高さ）に分解
            float dx = player.transform.position.x - transform.position.x;
            float dy = player.transform.position.y - transform.position.y;

            //底辺と高さを用いて角度情報を入手（逆タンジェント関数を利用）
            float rad = Mathf.Atan2(dy, dx);

            //角度情報からあらためて、長辺を1とした時のxとyの比率をそれぞれ入手
            float vx = Mathf.Cos(rad);
            float vy = Mathf.Sin(rad);

            //Rigidbody2Dのベロシティにx比とy比で導いたVector値(正規化もしておくと〇)を与える
            //※ただし値が弱いので力を3倍にしてみた
            GetComponent<Rigidbody2D>().linearVelocity = (new Vector2(vx, vy).normalized) * 3;
        }
        else //範囲外
        {
            //範囲内の時に与えられたベロシティがリセットされるようにしておく
            Rigidbody2D rbody = GetComponent<Rigidbody2D>();
            rbody.linearVelocity = Vector2.zero;

            //Sin関数に時間を与えて正負の値を取得
            float val = Mathf.Sin(Time.time * sinTime);
            transform.position += new Vector3(val* 0.1f, 0,0);　//正負に応じた値だけx座標を変化させる
            
            //※ Time.timeに掛ける数字(周期）　や　x座標の移動量は　好みや用途で変えていければそれでＯＫ
        }
    }

    //対象物を選択したときだけGizumoが出る
    void OnDrawGizmosSelected()
    {
        //円（ワイヤー）を表示 (中心から、変数searchRangeの半径で）
        Gizmos.DrawWireSphere(transform.position, searchRange);
    }
}
