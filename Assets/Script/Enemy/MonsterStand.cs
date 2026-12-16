using UnityEngine;

// Script dành cho quái đứng yên một chỗ (như quái cây Plant): chỉ quay mặt và đánh khi Player lại gần, không di chuyển và không bị đẩy lùi
public class MonsterStand : Enemy
{
    private new void Start()
    {
        base.Start();

        // Quái cắm rễ đứng yên 1 chỗ nên không bị đẩy lùi khi trúng đòn (chỉ nháy đỏ và co giãn)
        knockBackMultiplier = 0f;
    }

    void FixedUpdate()
    {
        // Nếu Player không tồn tại hoặc quái đã chết thì dừng hẳn
        if (Player == null || !enemyModel._isLive)
        {
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
            }
            return;
        }

        // Tính khoảng cách từ quái tới Player
        float distance = Vector2.Distance(Player.transform.position, transform.position);

        // Xác định Player ở bên trái hay bên phải để xoay mặt quái
        Vector3 enemyDirectionLocal = Player.transform.InverseTransformPoint(transform.position);
        if (enemyDirectionLocal.x < 0)
        {
            spriteRenderer.flipX = false;
        }
        else
        {
            spriteRenderer.flipX = true;
        }

        // Nếu Player bước vào tầm đánh thì tung đòn tấn công
        if (distance < chaseDistanceThreshold)
        {
            if (distance <= attackDistanceThreshold)
            {
                rb.linearVelocity = Vector2.zero;
                animator.SetBool("isMoving", false);

                if (passTime >= attackDelay)
                {
                    passTime = 0;
                    animator.SetTrigger("attack");
                }
            }
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
            animator.SetBool("isMoving", false);
        }

        // Đếm thời gian hồi đòn đánh
        if (passTime <= attackDelay)
        {
            passTime += Time.fixedDeltaTime;
        }
    }
}
