using System.Collections;
using UnityEngine;

// Script giúp Camera bám mượt và kịp tốc độ của nhân vật, kèm rung Camera nhẹ khi chiến đấu
public class CameraFollow : MonoBehaviour
{
    public static CameraFollow instance;

    public Transform target;        // Đối tượng cần đi theo (thường là Player)
    public float lerpSpeed = 10.0f; // Tốc độ bám theo (đặt >= 10 để luôn theo kịp nhân vật)

    private Vector3 offset;         // Khoảng cách ban đầu giữa Camera và target
    private Vector3 targetPos;
    private Vector3 shakeOffset = Vector3.zero; // Độ lệch tạm thời khi đang rung màn hình
    private Coroutine shakeCoroutine;

    private void Awake()
    {
        instance = this;
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }

    private void Start()
    {
        if (target == null)
        {
            return;
        }

        // Nếu trong Scene cũ đang để lerpSpeed quá thấp (như 1) thì tự nâng lên 10 để Camera bám kịp Player
        if (lerpSpeed < 10f)
        {
            lerpSpeed = 10f;
        }

        // Lưu lại khoảng cách ban đầu (giữ nguyên trục Z của camera 2D)
        offset = transform.position - target.position;
    }

    // Dùng LateUpdate để camera di chuyển sau khi nhân vật cập nhật vị trí xong, giúp hình ảnh không bị giật
    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        targetPos = target.position + offset;

        // Tính tỉ lệ di chuyển trong frame này (giới hạn tối đa là 1)
        float t = lerpSpeed * Time.deltaTime;
        if (t > 1f)
        {
            t = 1f;
        }

        Vector3 smoothPos = Vector3.Lerp(transform.position, targetPos, t);

        // Cộng thêm độ rung (nếu đang rung màn hình)
        transform.position = smoothPos + shakeOffset;
    }

    // Gọi hàm này để rung nhẹ Camera trong thời gian duration (giây) với độ mạnh magnitude
    public void ShakeCamera(float duration, float magnitude)
    {
        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
        }
        shakeCoroutine = StartCoroutine(ShakeRoutine(duration, magnitude));
    }

    // Coroutine tạo độ lệch ngẫu nhiên rồi giảm dần về 0
    private IEnumerator ShakeRoutine(float duration, float magnitude)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            // Giảm dần độ mạnh theo thời gian cho mượt
            float percent = 1f - (elapsed / duration);
            float x = Random.Range(-1f, 1f) * magnitude * percent;
            float y = Random.Range(-1f, 1f) * magnitude * percent;

            shakeOffset = new Vector3(x, y, 0f);
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        shakeOffset = Vector3.zero;
        shakeCoroutine = null;
    }
}
