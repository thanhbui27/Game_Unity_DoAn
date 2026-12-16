using UnityEngine;

// Script điều khiển rương báu: nếu có stoneMagic thì mở ra rơi đồ, nếu không có thì biến thành quái giả (Mimic)
public class Chest : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    public Sprite img;              // Hình ảnh rương ở trạng thái đã mở
    public GameObject Mimic;        // Prefab quái rương giả (nếu đây là rương bẫy)
    public GameObject stoneMagic;   // Prefab vật phẩm rơi ra khi mở rương thật

    // Cờ đánh dấu rương đã mở để không thể mở lặp lại lần 2
    private bool isOpened = false;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Khi Player bước tới chạm vào rương
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Chỉ cho phép chính Player mở rương (tránh quái hoặc vật khác chạm vào làm nổ rương Mimic)
        if (isOpened || !collision.CompareTag("Player") || collision.name != "Player")
        {
            return;
        }

        if (stoneMagic != null)
        {
            // Rương thật -> đổi sang hình rương mở và sinh vật phẩm phần thưởng
            isOpened = true;
            if (spriteRenderer != null && img != null)
            {
                spriteRenderer.sprite = img;
            }
            Instantiate(stoneMagic, transform.position, Quaternion.identity);
        }
        else if (Mimic != null)
        {
            // Rương giả -> sinh ra quái Mimic tại chỗ và xóa chiếc rương
            isOpened = true;
            Instantiate(Mimic, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}
