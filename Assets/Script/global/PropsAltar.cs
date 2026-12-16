using System.Collections.Generic;
using UnityEngine;

// Script trang trí cho bệ đá cổ (Altar): khi nhân vật đi vào gần thì các ký tự rune sáng dần lên, đi ra thì mờ dần
public class PropsAltar : MonoBehaviour
{
    public List<SpriteRenderer> runes; // Danh sách các hình ký tự rune trên bệ đá
    public float lerpSpeed;            // Tốc độ sáng dần / mờ dần

    // Khởi tạo màu trắng trong suốt (alpha = 0) để lúc sáng lên không bị chuyển qua màu đen xám
    private Color curColor = new Color(1, 1, 1, 0);
    private Color targetColor = new Color(1, 1, 1, 0);

    // Có vật đi vào vùng trigger -> bật sáng rune
    private void OnTriggerEnter2D(Collider2D other)
    {
        targetColor = new Color(1, 1, 1, 1);
    }

    // Đi ra khỏi vùng trigger -> làm mờ rune
    private void OnTriggerExit2D(Collider2D other)
    {
        targetColor = new Color(1, 1, 1, 0);
    }

    private void Update()
    {
        if (runes == null)
        {
            return;
        }

        curColor = Color.Lerp(curColor, targetColor, lerpSpeed * Time.deltaTime);

        foreach (var r in runes)
        {
            if (r != null)
            {
                r.color = curColor;
            }
        }
    }
}
