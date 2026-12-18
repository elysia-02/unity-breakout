using UnityEngine;

/// <summary>
/// 挡板：左右移动，限制在屏幕范围内。
/// 2D 版和 3D 版的区别只有两点：没有 z 轴、以及用 transform 直接移动（挡板设 Kinematic）。
/// </summary>
public class PaddleController : MonoBehaviour
{
    [Header("移动")]
    public float speed = 12f;

    [Header("左右边界")]
    public float minX = -8.6f;
    public float maxX = 8.6f;

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");   // A/D 或 左右方向键

        Vector3 pos = transform.position;
        pos.x += h * speed * Time.deltaTime;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);     // 撞到边界就停在边界

        transform.position = pos;
    }
}
