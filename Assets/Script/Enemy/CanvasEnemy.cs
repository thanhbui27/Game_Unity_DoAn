using UnityEngine;
using UnityEngine.UI;

// Script cập nhật thanh máu nhỏ hiển thị trên đầu mỗi con quái
public class CanvasEnemy : MonoBehaviour
{
    [SerializeField]
    private Slider slider; // Thanh Slider biểu thị phần trăm máu của quái

    // Cập nhật giá trị thanh máu (tránh lỗi chia cho 0 và giữ giá trị trong khoảng 0..1)
    public void UpdateHP(float currentHp, float maxHP)
    {
        if (slider == null || maxHP <= 0)
        {
            return;
        }

        float hpPercent = currentHp / maxHP;
        if (hpPercent < 0f)
        {
            hpPercent = 0f;
        }
        if (hpPercent > 1f)
        {
            hpPercent = 1f;
        }
        slider.value = hpPercent;
    }
}
