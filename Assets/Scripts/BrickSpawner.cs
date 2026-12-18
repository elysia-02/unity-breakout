using UnityEngine;

/// <summary>
/// 用字符串画关卡布局，再循环生成砖块。
/// '#' = 有砖块，'.' = 空，一行字符串对应一行砖。
/// </summary>
public class BrickSpawner : MonoBehaviour
{
    [Header("引用")]
    public GameObject brickPrefab;

    [Header("布局：# 是砖块，. 是空")]
    public string[] rows =
    {
        "########",
        "########",
        "#..##..#"
    };

    [Header("排列参数")]
    [Tooltip("每列之间的水平间距")]
    public float spacingX = 1.8f;

    [Tooltip("每行之间的垂直间距")]
    public float spacingY = 0.65f;

    [Tooltip("第一行的 y 坐标，往下依次递减")]
    public float topY = 4.2f;

    private int bricksLeft;

    void OnEnable()
    {
        Brick.OnBrickDestroyed += HandleBrickDestroyed;
    }

    void OnDisable()
    {
        Brick.OnBrickDestroyed -= HandleBrickDestroyed;
    }

    void Start()
    {
        if (brickPrefab == null)
        {
            Debug.LogError("BrickSpawner 没有指定 Brick Prefab，砖块不会生成");
            return;
        }

        // 以最长的一行为准，避免各行长度不一致时整体偏移
        int colCount = 0;
        for (int r = 0; r < rows.Length; r++)
        {
            if (rows[r].Length > colCount) colCount = rows[r].Length;
        }

        for (int r = 0; r < rows.Length; r++)
        {
            string row = rows[r];

            for (int c = 0; c < row.Length; c++)
            {
                if (row[c] != '#') continue;

                // 居中：让整排砖左右对称
                float x = (c - (colCount - 1) * 0.5f) * spacingX;
                float y = topY - r * spacingY;

                Instantiate(brickPrefab, new Vector3(x, y, 0f), Quaternion.identity, transform);
                bricksLeft++;
            }
        }

        Debug.Log("生成了 " + bricksLeft + " 块砖");
    }

    void HandleBrickDestroyed(Brick brick)
    {
        bricksLeft--;

        if (bricksLeft <= 0 && GameManager.Instance != null)
        {
            GameManager.Instance.LevelCleared();
        }
    }
}
