using TMPro;
using UnityEngine;

// Script điều khiển chữ nổi (sát thương, chí mạng, hồi máu, thông báo): nảy phình lên, bay lên trên và mờ dần
public class TextMeshDame : MonoBehaviour
{
    [SerializeField]
    private float speed = 45f;        // Tốc độ bay lên trên

    [SerializeField]
    private float TimeToLive = 0.9f;  // Thời gian tồn tại trước khi tự xóa (giây)

    [SerializeField]
    private float TimeELapsed = 0.0f; // Thời gian đã trôi qua

    private Vector3 moveDirection;    // Hướng bay (bay lên và hơi lệch ngang ngẫu nhiên để các số không đè nhau)
    private RectTransform rectTransform;
    private TMP_Text textComponent;
    private Vector3 baseScale;
    private Color baseColor;

    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        textComponent = GetComponent<TMP_Text>();

        if (rectTransform != null)
        {
            baseScale = rectTransform.localScale;
        }
        if (textComponent != null)
        {
            baseColor = textComponent.color;
        }

        // Cho chữ hơi lệch sang trái hoặc phải ngẫu nhiên để khi chém liên tục các số không đè lên nhau
        float randomX = Random.Range(-0.4f, 0.4f);
        moveDirection = new Vector3(randomX, 1f, 0f);
    }

    public void Update()
    {
        if (rectTransform == null)
        {
            return;
        }

        // Dùng unscaledDeltaTime để chữ thông báo (vd "Hp đang đầy") vẫn bay và tự xóa ngay cả khi mở túi đồ (timeScale == 0)
        TimeELapsed += Time.unscaledDeltaTime;

        // Tỉ lệ thời gian đã trôi qua (từ 0 đến 1)
        float progress = TimeELapsed / TimeToLive;

        // Bay lên nhanh lúc đầu rồi chậm dần ở cuối
        float currentSpeed = speed * (1f - progress * 0.5f);
        rectTransform.position += moveDirection * currentSpeed * Time.unscaledDeltaTime;

        // Hiệu ứng nảy to ra trong 20% thời gian đầu rồi thu về kích thước bình thường
        if (progress < 0.2f)
        {
            float popScale = 1f + (progress / 0.2f) * 0.35f;
            rectTransform.localScale = baseScale * popScale;
        }
        else
        {
            float shrinkProgress = (progress - 0.2f) / 0.8f;
            float backScale = Mathf.Lerp(1.35f, 0.9f, shrinkProgress);
            rectTransform.localScale = baseScale * backScale;
        }

        // Mờ dần (Fade out) ở nửa sau thời gian tồn tại
        if (textComponent != null && progress > 0.5f)
        {
            float alpha = 1f - ((progress - 0.5f) / 0.5f);
            if (alpha < 0f)
            {
                alpha = 0f;
            }
            Color c = baseColor;
            c.a = alpha;
            textComponent.color = c;
        }

        if (TimeELapsed > TimeToLive)
        {
            Destroy(gameObject);
        }
    }
}
