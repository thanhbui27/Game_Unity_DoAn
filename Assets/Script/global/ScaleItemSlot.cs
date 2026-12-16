using UnityEngine;
using UnityEngine.UI;

// Script tự động co giãn kích thước ô vật phẩm trong túi đồ (GridLayoutGroup) theo chiều rộng màn hình
public class ScaleItemSlot : MonoBehaviour
{
    public GameObject container; // Object chứa GridLayoutGroup của các ô túi đồ

    // Lưu sẵn component để không phải gọi GetComponent liên tục mỗi frame trong Update()
    private RectTransform containerRect;
    private GridLayoutGroup gridLayout;

    void Start()
    {
        if (container != null)
        {
            containerRect = container.GetComponent<RectTransform>();
            gridLayout = container.GetComponent<GridLayoutGroup>();
        }
    }

    void Update()
    {
        if (containerRect == null || gridLayout == null)
        {
            return;
        }

        // Chia chiều rộng khung chứa thành khoảng 10 cột ô vuông (tối đa không quá 100px mỗi ô)
        float width = containerRect.rect.width;
        Vector2 newSize = new Vector2(width / 10.4f, width / 10.4f);
        if (newSize.y < 100 && newSize.x < 100)
        {
            gridLayout.cellSize = newSize;
        }
    }
}
