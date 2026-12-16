using System;
using System.Collections;
using UnityEngine;

// Script gắn lên các vật phẩm rơi dưới đất để Player chạy tới nhặt vào túi đồ
public class Item : MonoBehaviour
{
    public ItemModel InventoryItem; // Thông tin của vật phẩm này (gán sẵn trong Inspector)
    public int quantity;            // Số lượng nhận được khi nhặt

    [SerializeField]
    private float duration = 0.3f;  // Thời gian chạy hiệu ứng thu nhỏ khi nhặt

    private InventoryManager InventoryManager;
    private bool isPickedUp = false; // Cờ đánh dấu đã nhặt để tránh nhặt trùng 2 lần liên tiếp

    public Action<Event> pointClickEvent, pointClickRight;

    void Start()
    {
        // Tìm InventoryManager trong scene để khi nhặt sẽ thêm đồ vào túi
        GameObject invObj = GameObject.Find("InventoryCanvas");
        if (invObj != null)
        {
            InventoryManager = invObj.GetComponent<InventoryManager>();
        }

        // Hiển thị hình ảnh của vật phẩm lên SpriteRenderer
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null && InventoryItem != null)
        {
            sr.sprite = InventoryItem.ItemImage;
        }
    }

    // Khi Player chạm vào vật phẩm dưới đất
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isPickedUp)
        {
            return;
        }

        if (collision.gameObject.CompareTag("Player"))
        {
            if (InventoryManager == null)
            {
                return;
            }

            // Chỉ xóa vật phẩm dưới đất khi thêm vào túi thành công (túi chưa đầy)
            bool added = InventoryManager.AddItem(InventoryItem, quantity);
            if (added)
            {
                isPickedUp = true;
                DestroyItem();
            }
        }
    }

    // Tắt collider và chạy hiệu ứng thu nhỏ trước khi xóa vật phẩm
    public void DestroyItem()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.enabled = false;
        }
        StartCoroutine(AnimateItemPickup());
    }

    // Hiệu ứng thu nhỏ vật phẩm từ kích thước hiện tại về 0 rồi hủy GameObject
    private IEnumerator AnimateItemPickup()
    {
        Vector3 startScale = transform.localScale;
        Vector3 endScale = Vector3.zero;
        float currentTime = 0;
        while (currentTime < duration)
        {
            currentTime += Time.deltaTime;
            transform.localScale = Vector3.Lerp(startScale, endScale, currentTime / duration);
            yield return null;
        }
        Destroy(gameObject);
    }
}
