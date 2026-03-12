using UnityEditor;
using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    public GameObject prefabObject; //投擲物
    public GameObject gate; //発射口
    public float interval; //発射間隔
    public float count; //時間カウント

    public float searchRange; //索敵範囲
    GameObject player; //索敵対象

    void Start()
    {
        //プレイヤー情報を取得
        player = GameObject.FindGameObjectWithTag("Player");
    }

    void Update()
    {
        //プレイヤーとの直線距離を取得
        float dis = Vector2.Distance(player.transform.position,transform.position);

        //範囲内なら
        if(dis < searchRange)
        {
            count += Time.deltaTime; //時間をカウント
            if (count >= interval) //一定時間が経ったら
            {
                //ボールを生成
                GameObject obj = Instantiate(
                    prefabObject,
                    gate.transform.position,
                    Quaternion.identity);

                //ボールのRigidbody2Dを取得
                Rigidbody2D rbody = obj.GetComponent<Rigidbody2D>();
                //ボールを左に飛ばす
                rbody.AddForce(new Vector2(-1, 0) * 3, ForceMode2D.Impulse);

                //次の間隔に向けてカウントリセット
                count = 0;
            }
        }
        else //範囲外なら
        {
            count = 0; //カウントリセットして数え直すようにする
        }
    }

    //対象物を選択したときだけGizumoが出る
    void OnDrawGizmosSelected()
    {
        //円（ワイヤー）を表示 (中心から、変数searchRangeの半径で）
        Gizmos.DrawWireSphere(transform.position, searchRange);
    }
}
