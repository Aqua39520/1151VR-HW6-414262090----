
using UnityEngine;

public class BasketCatch : MonoBehaviour
{
    [Header("Score Settings")]
    public int score = 0;

    [Header("Particle Effects")]
    public GameObject appleEffectPrefab;
    public GameObject bombEffectPrefab;

    [Header("Floating Score")]
    public GameObject floatingScorePrefab;

    [Header("Camera Shake")]
    public CameraShake cameraShake;

    private void OnTriggerEnter(Collider other)
    {
        if (!isActiveAndEnabled)
            return;

        if (other.CompareTag("Apple"))
        {
            score += 100;

            PlayEffect(appleEffectPrefab);
            ShowFloatingScore(100);

            Debug.Log("Apple caught! Score: " + score);

            other.gameObject.SetActive(false);
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Bomb"))
        {
            score -= 200;

            PlayEffect(bombEffectPrefab);
            ShowFloatingScore(-200);

            // 鏡頭震動
            if (cameraShake != null)
            {
                cameraShake.Shake();
            }

            Debug.Log("Bomb caught! Score: " + score);

            other.gameObject.SetActive(false);
            Destroy(other.gameObject);
        }
    }

    // 播放粒子特效
    void PlayEffect(GameObject effectPrefab)
    {
        if (effectPrefab == null)
            return;

        Vector3 effectPosition =
            transform.position + Vector3.up * 0.6f;

        Instantiate(
            effectPrefab,
            effectPosition,
            effectPrefab.transform.rotation
        );
    }

    // 顯示浮動分數
    void ShowFloatingScore(int amount)
    {
        if (floatingScorePrefab == null)
            return;

        Vector3 spawnPosition =
            transform.position + Vector3.up * 1.2f;

        GameObject floatingText = Instantiate(
            floatingScorePrefab,
            spawnPosition,
            Camera.main != null
                ? Camera.main.transform.rotation
                : floatingScorePrefab.transform.rotation
        );

        FloatingScore floatingScore =
            floatingText.GetComponent<FloatingScore>();

        if (floatingScore != null)
        {
            floatingScore.Setup(amount);
        }
    }
}
