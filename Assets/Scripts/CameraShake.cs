
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public float duration = 0.25f;
    public float magnitude = 0.15f;

    private Vector3 originalPosition;
    private float shakeTimer;

    void Awake()
    {
        originalPosition = transform.localPosition;
    }

    public void Shake()
    {
        shakeTimer = duration;
    }

    void LateUpdate()
    {
        if (shakeTimer > 0)
        {
            Vector2 offset =
                Random.insideUnitCircle * magnitude;

            transform.localPosition =
                originalPosition +
                transform.localRotation *
                new Vector3(offset.x, offset.y, 0);

            shakeTimer -= Time.deltaTime;
        }
        else
        {
            transform.localPosition = originalPosition;
        }
    }

    void OnDisable()
    {
        transform.localPosition = originalPosition;
    }
}
