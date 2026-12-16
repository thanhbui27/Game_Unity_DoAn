using UnityEngine;

// Script hiệu ứng đổi màu liên tục cho SpriteRenderer theo dải màu Gradient (dùng cho vật thể trang trí phát sáng)
public class SpriteColorAnimation : MonoBehaviour
{
    public Gradient gradient; // Dải màu thay đổi theo thời gian
    public float time;        // Thời gian chạy hết 1 chu kỳ đổi màu (giây)

    private SpriteRenderer sr;
    private float timer;

    private void Start()
    {
        // Bắt đầu ở thời điểm ngẫu nhiên để nhiều vật thể cạnh nhau không nhấp nháy giống hệt nhau
        timer = time * Random.value;
        sr = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        // Kiểm tra time > 0 để tránh lỗi chia cho 0
        if (sr != null && gradient != null && time > 0f)
        {
            timer += Time.deltaTime;
            if (timer > time)
            {
                timer = 0.0f;
            }

            sr.color = gradient.Evaluate(timer / time);
        }
    }
}
