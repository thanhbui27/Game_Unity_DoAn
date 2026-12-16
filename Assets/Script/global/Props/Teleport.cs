using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Script gắn vào cổng qua màn: yêu cầu Player có Chìa khóa (ID = 90) trong túi đồ mới mở cổng và chuyển sang màn tiếp theo
public class Teleport : MonoBehaviour
{
    private InventoryManager inventory;
    private SpriteRenderer sprite;
    public Sprite newSprite;                // Hình ảnh cổng sau khi đã mở
    private new BoxCollider2D collider2D;   // Dùng 'new' để tránh cảnh báo trùng tên với Component.collider2D

    // Cờ chống kích hoạt chuyển màn nhiều lần khi Player đứng ở cổng trong 5 giây chờ
    private bool isTeleporting = false;

    private void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        collider2D = GetComponent<BoxCollider2D>();

        GameObject invObj = GameObject.Find("InventoryCanvas");
        if (invObj != null)
        {
            inventory = invObj.GetComponent<InventoryManager>();
        }
    }

    // Khi Player bước vào vùng cổng dịch chuyển
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isTeleporting)
        {
            return;
        }

        if (collision.CompareTag("Player"))
        {
            if (inventory == null)
            {
                return;
            }

            // Tìm xem trong túi đồ có ô nào chứa Chìa khóa (ID == 90) hay không
            InventorySlot keySlot = null;
            var items = inventory.listOfUIItems;
            for (int i = 0; i < items.Count; i++)
            {
                // Kiểm tra slot không trống và itemModel != null TRƯỚC khi đọc ID để tránh lỗi NullReferenceException
                if (!items[i].isEmpty && items[i].itemModel != null && items[i].itemModel.ID == 90)
                {
                    keySlot = items[i];
                    break;
                }
            }

            PlayerController pl = collision.GetComponent<PlayerController>();

            if (keySlot != null)
            {
                isTeleporting = true;

                // Trừ 1 chìa khóa khi mở cổng (vì mỗi màn chơi đều có chìa khóa riêng)
                keySlot.ChangeQuantity(keySlot.quantity - 1);

                // Đổi hình cổng sang trạng thái mở
                if (sprite != null && newSprite != null)
                {
                    sprite.sprite = newSprite;
                }
                if (collider2D != null)
                {
                    collider2D.isTrigger = true;
                }

                if (pl != null)
                {
                    pl.TextCT("Đã mở cổng! Chuyển màn sau 5 giây...", Color.green);
                }

                StartCoroutine(delayTime());
            }
            else
            {
                Debug.Log("Không có chìa khóa");
                if (pl != null)
                {
                    pl.TextCT("Cần chìa khóa để qua màn!", Color.yellow);
                }
            }
        }
    }

    // Chờ 5 giây rồi lưu game và chuyển sang màn chơi tiếp theo
    IEnumerator delayTime()
    {
        yield return new WaitForSecondsRealtime(5);

        if (DataSaveGameManager.instance != null)
        {
            DataSaveGameManager.instance.SaveGame();
        }

        // Kiểm tra màn tiếp theo có tồn tại trong Build Settings không trước khi load
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            Debug.LogWarning("Không còn màn chơi tiếp theo trong Build Settings!");
        }
    }
}
