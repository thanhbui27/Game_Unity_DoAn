using UnityEngine;

// Script điều khiển cầu lửa của Boss Rồng: bay tới vị trí Player kèm đuôi lửa VFX rồi phát nổ và gây sát thương
public class FireBall : MonoBehaviour
{
    private PlayerController player;
    public float speed = 1f;            // Tốc độ bay của cầu lửa
    public BossEnemy enemy;             // Con Boss đã bắn ra cầu lửa này (dùng để lấy sát thương)
    private Vector2 _lastPositionPlayer; // Vị trí mục tiêu của Player lúc cầu lửa mới sinh ra
    private bool isHitPlayer = false;   // Đã chạm trúng Player chưa
    private bool isExploded = false;    // Đã phát nổ chưa (chống nổ và gây sát thương nhiều lần)
    private float trailTimer = 0f;      // Bộ đếm thời gian tạo hạt đuôi lửa khi bay
    private Animator animator;

    void Start()
    {
        // Đặt vị trí xuất phát ngẫu nhiên trên trần phòng Boss
        transform.position = new Vector3(Random.Range(-1.8f, 1.8f), 1.2f, 0);
        animator = GetComponent<Animator>();

        // Tìm Player để lấy tọa độ mục tiêu; nếu Player đã chết thì tự hủy cầu lửa
        GameObject playerObj = GameObject.Find("Player");
        if (playerObj == null)
        {
            Destroy(gameObject);
            return;
        }

        player = playerObj.GetComponent<PlayerController>();
        _lastPositionPlayer = player.transform.position;

        // Xoay góc cầu lửa hướng về phía Player
        Vector3 enemyDirectionLocal = player.transform.InverseTransformPoint(transform.position);
        if (enemyDirectionLocal.x > 0)
        {
            transform.eulerAngles = new Vector3(0, 0, -128f);
        }
        else
        {
            transform.eulerAngles = new Vector3(0, 165, -128f);
        }
    }

    private void FixedUpdate()
    {
        // Nếu đã nổ rồi thì đứng yên chờ animation nổ kết thúc
        if (isExploded)
        {
            return;
        }

        // Di chuyển cầu lửa thẳng tới vị trí mục tiêu
        transform.position = Vector2.MoveTowards(transform.position, _lastPositionPlayer, speed * Time.fixedDeltaTime);

        // Tạo hiệu ứng đuôi lửa bay theo sau cầu lửa
        trailTimer += Time.fixedDeltaTime;
        if (trailTimer >= 0.08f)
        {
            trailTimer = 0f;
            CombatVFX.SpawnFireTrail(transform.position);
        }

        // Khi bay đến sát vị trí mục tiêu thì kích hoạt nổ (dùng Distance thay vì so sánh == float)
        if (Vector2.Distance(transform.position, _lastPositionPlayer) < 0.05f)
        {
            TriggerExplosion();
        }
    }

    // Xử lý khi cầu lửa bay trúng Player
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Đã nổ hoặc đã trúng Player trước đó thì bỏ qua để không dính sát thương 2 lần
        if (isExploded || isHitPlayer)
        {
            return;
        }

        if (collision.CompareTag("Player"))
        {
            IAgent target = collision.GetComponent<IAgent>();
            if (target != null)
            {
                // Lấy sát thương cầu lửa đã cân bằng từ Boss
                float damage = 25f;
                if (enemy != null)
                {
                    damage = enemy.fireBallDamage;
                }

                // Tính hướng đẩy lùi nhẹ từ cầu lửa sang Player
                Vector2 knockDir = (collision.transform.position - transform.position).normalized;
                target.OnHit(damage, knockDir);
                isHitPlayer = true;
                TriggerExplosion();
            }
        }
    }

    // Chạy hiệu ứng nổ, bung tia lửa cam và rung nhẹ Camera
    private void TriggerExplosion()
    {
        if (isExploded)
        {
            return;
        }
        isExploded = true;

        CombatVFX.SpawnHitEffect(transform.position, new Color(1f, 0.4f, 0.1f), 14);
        if (CameraFollow.instance != null)
        {
            CameraFollow.instance.ShakeCamera(0.12f, 0.06f);
        }

        if (animator != null)
        {
            animator.SetTrigger("bum");
        }
    }

    // Được gọi từ Animation Event sau khi chạy xong animation nổ để xóa cầu lửa
    public void DestroyGame()
    {
        Destroy(gameObject);
    }
}
