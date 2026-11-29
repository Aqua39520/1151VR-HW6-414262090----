
using UnityEngine;

public class ItemController : MonoBehaviour
{
    public float speed = 3f;

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        // 控制物件向下掉落
        rb.MovePosition(
            rb.position + Vector3.down * speed * Time.fixedDeltaTime
        );

        // 掉出舞台後自動銷毀
        if (rb.position.y < -2f)
        {
            Destroy(gameObject);
        }
    }
}
