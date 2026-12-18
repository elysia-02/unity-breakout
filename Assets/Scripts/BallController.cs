using UnityEngine;

/// <summary>
/// 球：固定速度 + 撞击挡板后按碰撞点算反弹角度 + 掉出底部重置。
/// 速度由代码接管，不依赖物理反弹的能量守恒（物理每次碰撞都会掉一点速）。
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class BallController : MonoBehaviour
{
    [Header("速度")]
    [Tooltip("球的恒定速度，改这个就是改整体节奏")]
    public float speed = 7f;

    [Tooltip("竖直方向的最小速度，防止球水平来回弹到天荒地老")]
    public float minVerticalSpeed = 2f;

    [Tooltip("球速上限，防止碎砖加速累积到无法接住")]
    public float maxSpeed = 12f;

    [Header("发射")]
    public Vector2 launchDirection = new Vector2(1f, 1.5f);
    public Vector3 startPosition = new Vector3(0f, -3f, 0f);

    [Header("反弹角度")]
    [Tooltip("撞到挡板边缘时的最大横向力度，越大越斜；0 表示永远垂直弹回")]
    public float maxSideFactor = 1f;

    [Header("掉出判定")]
    public float resetY = -7f;

    [Header("音效（可留空）")]
    public AudioClip bounceClip;
    public AudioClip loseClip;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Launch();
    }

    void Update()
    {
        if (transform.position.y >= resetY) return;

        if (loseClip != null)
        {
            AudioSource.PlayClipAtPoint(loseClip, transform.position, 0.8f);
        }

        // 掉出底部：扣一条命
        if (GameManager.Instance != null)
        {
            GameManager.Instance.LoseLife();

            // 命用完了就停下，等玩家按 R
            if (GameManager.Instance.IsOver)
            {
                rb.velocity = Vector2.zero;
                transform.position = startPosition;
                return;
            }
        }

        Launch();
    }

    void FixedUpdate()
    {
        Vector2 v = rb.velocity;
        if (v.sqrMagnitude < 0.0001f) return;   // 速度为 0 时先不动

        // ① 速度大小永远保持 speed：抵消物理碰撞的能量损失
        v = v.normalized * speed;

        // ② 竖直方向不许太平：太平时强行抬起来，避免水平死循环
        if (Mathf.Abs(v.y) < minVerticalSpeed)
        {
            float signY = (v.y >= 0f) ? 1f : -1f;
            v.y = minVerticalSpeed * signY;
            v = v.normalized * speed;
        }

        rb.velocity = v;
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (!col.collider.CompareTag("Paddle")) return;

        if (bounceClip != null)
        {
            AudioSource.PlayClipAtPoint(bounceClip, col.contacts[0].point, 0.6f);
        }

        // 碰撞点相对挡板中心的偏移：-1 = 最左，0 = 正中，+1 = 最右
        float half = col.collider.bounds.extents.x;
        float offset = (col.contacts[0].point.x - col.collider.bounds.center.x) / half;
        offset = Mathf.Clamp(offset, -1f, 1f);

        // 偏移越大，横向分量越大 → 反弹角越斜
        Vector2 dir = new Vector2(offset * maxSideFactor, 1f);
        rb.velocity = dir.normalized * speed;
    }

    /// <summary>砖块打碎时调用，让球越来越快（有上限）</summary>
    public void SpeedUp(float percent)
    {
        speed = Mathf.Min(speed * (1f + percent), maxSpeed);
    }

    public void Launch()
    {
        transform.position = startPosition;

        float signX = (Random.value < 0.5f) ? -1f : 1f;   // 每次随机左右发射
        Vector2 dir = new Vector2(launchDirection.x * signX, launchDirection.y);
        rb.velocity = dir.normalized * speed;
    }

    /// <summary>立刻停住球（过关 / 结算时用）</summary>
    public void Stop()
    {
        if (rb != null) rb.velocity = Vector2.zero;
    }
}
