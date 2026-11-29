
using UnityEngine;
using UnityEngine.InputSystem;

public class BasketController : MonoBehaviour
{
    public float gridSize = 2f;
    public float moveSpeed = 15f;

    private Camera mainCamera;
    private Vector3 targetPosition;

    void Start()
    {
        mainCamera = Camera.main;
        targetPosition = transform.position;
    }

    void Update()
    {
        if (Mouse.current == null)
            return;

        // 取得滑鼠位置
        Vector2 mousePosition =
            Mouse.current.position.ReadValue();

        // 從相機向滑鼠位置發射射線
        Ray ray = mainCamera.ScreenPointToRay(mousePosition);

        // 建立與舞台表面同高度的平面
        Plane plane = new Plane(
            Vector3.up, new Vector3(0, 0.1f, 0));

        if (plane.Raycast(ray, out float distance))
        {
            Vector3 hitPoint = ray.GetPoint(distance);

            // 對齊九宮格中心
            float x = Mathf.Round(hitPoint.x / gridSize) * gridSize;
            float z = Mathf.Round(hitPoint.z / gridSize) * gridSize;

            // 限制移動範圍
            x = Mathf.Clamp(x, -gridSize, gridSize);
            z = Mathf.Clamp(z, -gridSize, gridSize);

            targetPosition = new Vector3(x, 0.1f, z);
        }

        // 平滑移動籃子
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );
    }
}
