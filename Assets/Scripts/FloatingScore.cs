
using UnityEngine;
using TMPro;

public class FloatingScore : MonoBehaviour
{
    public float moveSpeed = 1.5f;
    public float lifetime = 0.8f;

    private TMP_Text scoreText;
    private Color originalColor;
    private float timer;

    public void Setup(int amount)
    {
        scoreText = GetComponent<TMP_Text>();

        if (amount > 0)
        {
            scoreText.text = "+" + amount;

            ColorUtility.TryParseHtmlString(
                "#1976A8", out originalColor);
        }
        else
        {
            scoreText.text = amount.ToString();

            ColorUtility.TryParseHtmlString(
                "#C53D36", out originalColor);
        }

        scoreText.color = originalColor;
    }

    void Update()
    {
        if (scoreText == null)
            return;

        timer += Time.deltaTime;

        // 文字向上飄動
        transform.position +=
            Vector3.up * moveSpeed * Time.deltaTime;

        // 文字面向攝影機
        if (Camera.main != null)
        {
            transform.rotation =
                Camera.main.transform.rotation;
        }

        // 文字逐漸淡出
        Color color = originalColor;

        color.a = Mathf.Clamp01(
            1f - timer / lifetime);

        scoreText.color = color;

        // 自動刪除文字
        if (timer >= lifetime)
        {
            Destroy(gameObject);
        }
    }
}
