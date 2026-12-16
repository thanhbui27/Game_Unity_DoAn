using UnityEngine;

// Interface chung cho các nhân vật có thể bị tấn công và chết (Player và Enemy)
public interface IAgent
{
    // Bật/tắt trạng thái có thể bị tấn công (bật/tắt physics và collider)
    public bool TargetAttack { set; get; }

    // Hàm xử lý khi nhận sát thương (không có lực đẩy lùi)
    public void OnHit(float dame);

    // Hàm xử lý khi nhận sát thương kèm lực đẩy lùi (knockback)
    public void OnHit(float dame, Vector2 knock);

    // Hàm xử lý khi nhân vật/quái chết (thường được gọi từ Animation Event)
    public void Death();
}
