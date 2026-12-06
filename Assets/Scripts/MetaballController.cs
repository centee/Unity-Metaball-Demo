
using UnityEngine;
using System.Collections.Generic;

public class MetaballController : MonoBehaviour
{
    [Header("元球设置")]

    // 最大元球数量
    public int maxBalls = 32;

    // 元球半径
    public float ballRadius = 0.12f;

    [Header("运动设置")]

    // 元球移动速度
    public float moveSpeed = 0.7f;

    // 元球移动范围
    public float moveRange = 0.3f;

    // 保存元球初始位置
    private List<Vector3> ballPositions = new List<Vector3>();

    // 保存每个元球的运动相位
    private List<float> ballPhases = new List<float>();

    // 保存Shader需要的固定长度数组
    private Vector4[] ballArray;

    // 材质
    private Material metaballMaterial;

    void Start()
    {
        MeshRenderer mr = GetComponent<MeshRenderer>();

        metaballMaterial = mr.material;

        // 重要：一开始就分配32个位置
        ballArray = new Vector4[maxBalls];

        // 初始化Shader数组长度
        metaballMaterial.SetVectorArray(
            "_Balls",
            ballArray
        );

        // 初始创建两个元球
        AddBall(new Vector3(-0.12f, 0.15f, 0f));

        AddBall(new Vector3(0.12f, -0.15f, 0f));

        UpdateBalls();
    }

    void Update()
    {
        // 按空格增加元球
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (ballPositions.Count < maxBalls)
            {
                Vector3 randomPosition = new Vector3(
                    Random.Range(-0.28f, 0.28f),
                    Random.Range(-0.28f, 0.28f),
                    Random.Range(-0.28f, 0.28f)
                );

                AddBall(randomPosition);

                Debug.Log(
                    "当前元球数量：" + ballPositions.Count
                );
            }
            else
            {
                Debug.Log("元球数量已达到上限！");
            }
        }

        // 更新元球运动
        UpdateMovement();

        // 将最新位置传递给Shader
        UpdateBalls();
    }

    // 创建元球
    void AddBall(Vector3 position)
    {
        ballPositions.Add(position);

        ballPhases.Add(
            Random.Range(0f, Mathf.PI * 2f)
        );
    }

    // 元球自动运动
    void UpdateMovement()
    {
        for (int i = 0; i < ballPositions.Count; i++)
        {
            float phase = ballPhases[i];

            float t = Time.time * moveSpeed;

            Vector3 offset = new Vector3(
                Mathf.Sin(t + phase),
                Mathf.Sin(t * 0.8f + phase * 1.3f),
                Mathf.Cos(t * 0.7f + phase)
            ) * moveRange;

            // 以初始位置为中心进行运动
            Vector3 originalPosition = ballPositions[i];

            // 使用小幅度运动
            Vector3 movement = offset * 0.2f;

            ballArray[i] = new Vector4(
                originalPosition.x + movement.x,
                originalPosition.y + movement.y,
                originalPosition.z + movement.z,
                ballRadius
            );
        }
    }

    // 更新Shader数据
    void UpdateBalls()
    {
        // 清空数组
        for (int i = 0; i < maxBalls; i++)
        {
            ballArray[i] = Vector4.zero;
        }

        // 写入当前所有元球的位置
        for (int i = 0; i < ballPositions.Count; i++)
        {
            float phase = ballPhases[i];

            float t = Time.time * moveSpeed;

            Vector3 originalPosition = ballPositions[i];

            Vector3 offset = new Vector3(
                Mathf.Sin(t + phase),
                Mathf.Sin(t * 0.8f + phase * 1.3f),
                Mathf.Cos(t * 0.7f + phase)
            ) * moveRange * 0.2f;

            Vector3 currentPosition = originalPosition + offset;

            ballArray[i] = new Vector4(
                currentPosition.x,
                currentPosition.y,
                currentPosition.z,
                ballRadius
            );
        }

        // 传递固定长度的32个位置
        metaballMaterial.SetVectorArray(
            "_Balls",
            ballArray
        );

        // 告诉Shader当前实际元球数量
        metaballMaterial.SetInt(
            "_BallCount",
            ballPositions.Count
        );
    }
}
