using UnityEngine;

/// <summary>
/// 砖块：被球撞到就消失、加分、让球变快一点。
/// 通过静态事件通知 BrickSpawner「又碎了一块」，砖块不需要认识 Spawner。
/// </summary>
public class Brick : MonoBehaviour
{
    /// <summary>某块砖被打碎时触发，参数是被打碎的那块</summary>
    public static event System.Action<Brick> OnBrickDestroyed;

    [Header("数值")]
    public int score = 10;

    [Tooltip("打碎后球速增加的比例，0.05 表示 +5%")]
    public float ballSpeedUp = 0.05f;

    [Header("音效（可留空）")]
    public AudioClip hitClip;

    private bool broken;   // 防止同一帧被判定两次

    void OnCollisionEnter2D(Collision2D col)
    {
        if (broken) return;
        if (!col.collider.CompareTag("Ball")) return;

        broken = true;

        // 球加速
        BallController ball = col.collider.GetComponent<BallController>();
        if (ball != null)
        {
            ball.SpeedUp(ballSpeedUp);
        }

        // 加分
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(score);
        }

        if (hitClip != null)
        {
            AudioSource.PlayClipAtPoint(hitClip, transform.position);
        }

        // 通知外面：又少了一块
        if (OnBrickDestroyed != null)
        {
            OnBrickDestroyed(this);
        }

        Destroy(gameObject);
    }
}
