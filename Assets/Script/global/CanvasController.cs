using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Script quản lý HUD (giao diện trên màn hình khi chơi): thanh máu, số máu, thanh EXP và số Level của nhân vật
public class CanvasController : MonoBehaviour
{
    [SerializeField]
    private Slider slider;           // Thanh hiển thị phần trăm máu

    [SerializeField]
    private TMP_Text currentHp = null; // Chữ hiển thị máu hiện tại

    [SerializeField]
    private TMP_Text HpMax = null;   // Chữ hiển thị máu tối đa

    [SerializeField]
    private Slider sliderExp;        // Thanh hiển thị kinh nghiệm

    [SerializeField]
    private TMP_Text Level = null;   // Chữ hiển thị cấp độ hiện tại

    // Cập nhật thanh kinh nghiệm
    public void UpdateExp(float currentexp, float maxexp)
    {
        if (sliderExp == null || maxexp <= 0)
        {
            return;
        }

        sliderExp.maxValue = maxexp;
        sliderExp.value = currentexp;
    }

    // Cập nhật số máu hiện tại và số máu tối đa (dạng chữ)
    public void initInfoHp(float currentHp, float maxHP)
    {
        if (this.currentHp != null)
        {
            this.currentHp.text = Mathf.Round(currentHp).ToString();
        }
        if (this.HpMax != null)
        {
            this.HpMax.text = maxHP.ToString();
        }
    }

    // Cập nhật thanh máu và số máu hiện tại
    public void UpdateHP(float currentHp, float maxHP)
    {
        if (this.currentHp != null)
        {
            this.currentHp.text = Mathf.Round(currentHp).ToString();
        }

        // Tránh chia cho 0 nếu maxHP <= 0 và giữ giá trị thanh máu trong khoảng 0 đến 1
        if (slider != null && maxHP > 0)
        {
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

    // Cập nhật chữ hiển thị cấp độ nhân vật
    public void UpdateLevel(int level)
    {
        if (Level != null)
        {
            Level.text = level.ToString();
        }
    }
}
