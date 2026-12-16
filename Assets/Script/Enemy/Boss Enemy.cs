using UnityEngine;

// Script dành cho Boss Rồng (kế thừa từ Enemy): máu trâu, 2 chiêu đánh cận chiến/phun cầu lửa, có trạng thái Nổi giận dưới 50% máu
public class BossEnemy : Enemy
{
    public float passTimeAttack2;    // Bộ đếm thời gian hồi chiêu phun cầu lửa
    public float attackDelayAttack2; // Thời gian nghỉ giữa 2 lần phun cầu lửa
    public GameObject FireBall;      // Prefab cầu lửa được bắn ra khi dùng chiêu 2

    public float fireBallDamage = 32f; // Sát thương riêng của chiêu phun cầu lửa (cân bằng để Player né và đấu được)
    private bool isEnraged = false;    // Đã kích hoạt giai đoạn 2 (Nổi giận khi máu <= 50%) hay chưa
    private float bossMoveSpeed = 0.45f; // Tốc độ tiến chậm về phía Player để Boss không đứng đơ 1 chỗ

    private new void Start()
    {
        base.Start();

        // Boss to nặng nên chỉ bị đẩy lùi nhẹ (25% so với quái thường)
        knockBackMultiplier = 0.25f;

        // Tắt animation "hit" trên Boss để không bị lỗi khựng/ngắt chiêu tấn công (vẫn nháy đỏ + bắn tia lửa rõ ràng)
        allowHitAnimation = false;
    }

    // Cân bằng riêng chỉ số cho Boss Rồng (máu đủ dày để đánh đã tay, sát thương vừa phải không 1-hit Player)
    public override void InitEnemy()
    {
        this.enemyModel._maxHP = 550;
        this.enemyModel._health = 550;
        this.enemyModel._armor = 8;
        this.enemyModel._dame = 36f;   // Sát thương đánh cận chiến
        this.enemyModel._exp = 80;
    }

    // Ghi đè hàm nhận sát thương để kiểm tra kích hoạt trạng thái Nổi giận khi Boss dưới 50% máu
    public override void OnHit(float dame)
    {
        base.OnHit(dame);

        // Khi máu Boss tụt xuống dưới hoặc bằng 50% -> kích hoạt Nổi giận 1 lần duy nhất
        if (enemyModel._isLive && !isEnraged && enemyModel._health <= enemyModel._maxHP * 0.5f)
        {
            isEnraged = true;

            // Đổi màu Boss hơi rực đỏ cam và đánh nhanh hơn 25%
            originalColor = new Color(1f, 0.72f, 0.55f, 1f);
            if (spriteRenderer != null)
            {
                spriteRenderer.color = originalColor;
            }
            attackDelay = attackDelay * 0.75f;
            attackDelayAttack2 = attackDelayAttack2 * 0.75f;

            // Hiệu ứng bùng lửa + rung nhẹ Camera + chữ báo động
            CombatVFX.SpawnDeathEffect(transform.position, new Color(1f, 0.35f, 0.1f));
            if (CameraFollow.instance != null)
            {
                CameraFollow.instance.ShakeCamera(0.25f, 0.1f);
            }
            if (Player != null)
            {
                PlayerController pc = Player.GetComponent<PlayerController>();
                if (pc != null)
                {
                    pc.TextCTAtPosition(transform.position + new Vector3(0f, 0.4f, 0f), "BOSS NỔI GIẬN!", new Color(1f, 0.3f, 0.1f));
                }
            }
        }
    }

    private void FixedUpdate()
    {
        // Nếu Player không tồn tại hoặc Boss đã chết thì dừng hẳn
        if (Player == null || !enemyModel._isLive)
        {
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
            }
            return;
        }

        // Nếu đang bị đẩy lùi nhẹ thì trượt theo lực đẩy
        if (isKnockedBack)
        {
            if (rb != null)
            {
                rb.MovePosition(rb.position + knockBackVelocity * Time.fixedDeltaTime);
            }
            return;
        }

        float distance = Vector2.Distance(Player.transform.position, transform.position);
        Vector3 enemyDirectionLocal = Player.transform.InverseTransformPoint(transform.position);

        // Xoay hướng mặt Boss nhìn về phía Player
        if (enemyDirectionLocal.x < 0)
        {
            spriteRenderer.flipX = false;
        }
        else
        {
            spriteRenderer.flipX = true;
        }

        // Nếu Player nằm trong vùng chiến đấu của Boss
        if (distance < chaseDistanceThreshold)
        {
            if (distance <= attackDistanceThreshold)
            {
                // Player đứng gần -> dùng đòn đánh cận chiến (attack 1)
                rb.linearVelocity = Vector2.zero;
                animator.SetBool("isMoving", false);

                if (passTime >= attackDelay)
                {
                    passTime = 0;
                    animator.SetTrigger("attack 1");
                }
            }
            else
            {
                // Player đứng tầm trung -> tiến chậm về phía Player và phun cầu lửa (attack 2)
                Vector2 moveDir = (Player.transform.position - transform.position).normalized;
                rb.MovePosition(rb.position + moveDir * bossMoveSpeed * Time.fixedDeltaTime);

                if (passTimeAttack2 >= attackDelayAttack2)
                {
                    passTimeAttack2 = 0;
                    animator.SetTrigger("attack 2");
                }
            }
        }

        // Đếm thời gian hồi cho cả 2 chiêu (dùng Time.fixedDeltaTime trong FixedUpdate)
        if (passTime <= attackDelay)
        {
            passTime += Time.fixedDeltaTime;
        }
        if (passTimeAttack2 <= attackDelayAttack2)
        {
            passTimeAttack2 += Time.fixedDeltaTime;
        }
    }

    // Được gọi từ Animation Event ở đúng khung hình Boss phun cầu lửa
    public void Attack2()
    {
        if (!enemyModel._isLive || FireBall == null)
        {
            return;
        }

        // Bắn tia lửa cam xung quanh Boss khi gồng chiêu phun cầu lửa
        CombatVFX.SpawnHitEffect(transform.position, new Color(1f, 0.45f, 0.1f), 10);

        GameObject fireBallObj = Instantiate(FireBall);

        // Gán chính con Boss hiện tại cho cầu lửa để lấy đúng sát thương cầu lửa
        FireBall fb = fireBallObj.GetComponent<FireBall>();
        if (fb != null)
        {
            fb.enemy = this;
        }
    }
}
