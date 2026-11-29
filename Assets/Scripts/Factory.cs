
using UnityEngine;

public class Factory : MonoBehaviour
{
    public GameObject applePrefab;
    public GameObject bombPrefab;

    public float interval = 1.2f;
    public float speed = 3f;

    [Range(0, 100)]
    public int bombRate = 10;

    public float spawnHeight = 5f;
    public float gridSize = 2f;

    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        // 到達生成時間
        if (timer >= interval)
        {
            timer = 0f;
            SpawnItem();
        }
    }

    void SpawnItem()
    {
        // 隨機選擇九宮格位置
        float x = Random.Range(-1, 2) * gridSize;
        float z = Random.Range(-1, 2) * gridSize;

        Vector3 spawnPosition =
            new Vector3(x, spawnHeight, z);

        // 隨機決定生成蘋果或炸彈
        GameObject prefab;

        if (Random.Range(0, 100) < bombRate)
        {
            prefab = bombPrefab;
        }
        else
        {
            prefab = applePrefab;
        }

        // 生成物件
        GameObject item = Instantiate(
            prefab,
            spawnPosition,
            Quaternion.identity
        );

        // 設定掉落速度
        item.GetComponent<ItemController>().speed = speed;
    }
}
