using UnityEngine;

public class BallController : MonoBehaviour
{
    public float deleteTime;

    void Start()
    {
        Destroy(gameObject, deleteTime);
    }

}
