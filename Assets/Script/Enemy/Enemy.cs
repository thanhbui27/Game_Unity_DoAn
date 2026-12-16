using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Script cha quản lý hành vi chung của quái vật: cân bằng theo màn chơi, đuổi đánh, đẩy lùi, hiệu ứng trúng đòn và rơi đồ theo cấp màn
public class Enemy : MonoBehaviour, IAgent
{
    protected GameObject Player;                        // Tham chiếu tới đối tượng Player trong màn chơi
    public float _speed = 50;                           // Tốc độ đuổi theo Player
    public float chaseDistanceThreshold = 1f;           // Bán kính phát hiện để bắt đầu đuổi theo
    public float attackDistanceThreshold = 0.3f;        // Bán kính đủ gần để ra đòn đánh
    public int _health = 5;                             // Máu gốc trong Prefab
    public int _maxHp = 5;                              // Máu tối đa gốc trong Prefab
    public float attackDelay = 1;                       // Thời gian nghỉ giữa 2 lần đánh
    public float passTime = 1;                          // Bộ đếm thời gian chờ đánh
    public bool _target = true;                         // Trạng thái có thể bị tấn công hay không
    public bool _isLive = true;                         // Trạng thái còn sống hay đã chết
    public int _armor = 0;                              // Giáp của quái (giảm sát thương nhận vào)
    public float _dame = 1;                             // Sát thương gốc trong Prefab
    public int _exp = 1;                                // Kinh nghiệm gốc trong Prefab
    public int _level = 1;                              // Cấp độ quái

    // Các thông số hiệu ứng đẩy lùi (Knockback) khi quái bị đánh trúng
    protected bool isKnockedBack = false;               // Quái đang bị đẩy lùi hay không
    protected Vector2 knockBackVelocity = Vector2.zero; // Vận tốc đẩy lùi hiện tại
    protected float knockBackDuration = 0.14f;          // Thời gian bị đẩy lùi (giây)
    protected float knockBackSpeed = 2.4f;              // Tốc độ văng lùi
    protected float knockBackMultiplier = 1f;           // Hệ số đẩy lùi (Boss nhỏ hơn, quái cây = 0)

    // Điều khiển animation trúng đòn để tránh bị lỗi xếp hàng trigger "hit" chạy lặp sau khi đánh xong
    protected bool allowHitAnimation = true;            // Boss sẽ tắt cờ này để không bị ngắt chiêu/lỗi anim
    private float nextHitAnimTime = 0f;                 // Thời điểm sớm nhất được chạy lại anim hit

    // Lưu màu gốc để làm hiệu ứng nháy đỏ khi bị đánh (không chỉnh localScale để tránh méo hình và méo thanh máu)
    protected Color originalColor = Color.white;
    private Coroutine hitFlashCoroutine;
    private Coroutine knockBackCoroutine;

    protected Animator animator;
    protected Rigidbody2D rb;
    protected new Collider2D collider2D;                // Dùng 'new' để tránh cảnh báo trùng tên với Component.collider2D
    protected SpriteRenderer spriteRenderer;
    protected CanvasEnemy CanvasController;             // Thanh máu hiển thị trên đầu quái
    public EnemyModel enemyModel;                       // Dữ liệu chỉ số thực tế của quái khi chạy game
    public List<GameObject> listDropItem = new List<GameObject>(); // Danh sách vật phẩm có thể rơi ra khi chết

    // Lưu sẵn kết quả kiểm tra animation chạy trái/phải để không phải tìm lại mỗi frame
    private bool hasFireRunRight;
    private bool hasFireRunLeft;

    // Cờ chống gọi hàm Death() nhiều lần gây rơi đồ và cộng EXP 2 lần
    private bool isDeadProcessed = false;

    public bool TargetAttack
    {
        get { return _target; }
        set
        {
            _target = value;
            if (rb != null) rb.simulated = value;
            if (collider2D != null) collider2D.enabled = value;
        }
    }

    public void Awake()
    {
        // Khởi tạo dữ liệu quái từ các thông số gắn trên Inspector
        enemyModel = new EnemyModel(_speed, _isLive, _maxHp, _health, _level, _armor, _dame, _exp, chaseDistanceThreshold, attackDistanceThreshold);
    }

    public void Start()
    {
        Player = GameObject.Find("Player");
        animator = GetComponent<Animator>();
        collider2D = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();
        animator.SetBool("isLive", enemyModel._isLive);
        CanvasController = GetComponentInChildren<CanvasEnemy>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }

        // Kiểm tra 1 lần lúc bắt đầu xem quái có animation chạy riêng cho hướng phải/trái không
        hasFireRunRight = FindAnimation("fire-run-right") != null;
        hasFireRunLeft = FindAnimation("fire-run-left") != null;

        InitEnemy();

        // Cập nhật thanh máu ban đầu trên đầu quái
        if (CanvasController != null)
        {
            CanvasController.UpdateHP(enemyModel._health, enemyModel._maxHP);
        }
    }

    // Cân bằng máu, sát thương và EXP của quái thường theo màn chơi hiện tại (màn càng cao quái càng mạnh đều đặn)
    public virtual void InitEnemy()
    {
        int mapStage = SceneManager.GetActiveScene().buildIndex;

        // Xác định chỉ số cơ bản theo từng màn (Màn 1 = Map 2 ... Màn 5 = map 6, Màn 6 = Map 1 Boss)
        int baseHp = 22;
        float baseDame = 5f;
        int baseExp = 5;
        int baseArmor = 0;

        if (mapStage == 1)
        {
            // Màn 1 (Map 2): Player mới chơi, quái vừa tay (3-4 chém chết)
            baseHp = 22;
            baseDame = 5f;
            baseExp = 6;
            baseArmor = 0;
        }
        else if (mapStage == 2)
        {
            // Màn 2 (Map 3)
            baseHp = 50;
            baseDame = 9f;
            baseExp = 10;
            baseArmor = 1;
        }
        else if (mapStage == 3)
        {
            // Màn 3 (map 4)
            baseHp = 90;
            baseDame = 15f;
            baseExp = 15;
            baseArmor = 2;
        }
        else if (mapStage == 4)
        {
            // Màn 4 (map 5)
            baseHp = 140;
            baseDame = 21f;
            baseExp = 22;
            baseArmor = 3;
        }
        else if (mapStage >= 5)
        {
            // Màn 5 (map 6) & quái lính ở màn Boss cuối (Map 1)
            baseHp = 195;
            baseDame = 28f;
            baseExp = 30;
            baseArmor = 4;
        }

        // Tạo chút khác biệt nhỏ giữa quái khỏe và quái yếu dựa trên _maxHp gốc trong Prefab
        if (_maxHp >= 10)
        {
            baseHp = Mathf.RoundToInt(baseHp * 1.15f);
            baseDame = Mathf.Round(baseDame * 1.1f);
        }

        this.enemyModel._maxHP = baseHp;
        this.enemyModel._health = baseHp;
        this.enemyModel._dame = baseDame;
        this.enemyModel._exp = baseExp;
        this.enemyModel._armor = baseArmor;
    }

    void FixedUpdate()
    {
        // Nếu Player không tồn tại hoặc quái đã chết thì dừng hẳn mọi hoạt động
        if (Player == null || !enemyModel._isLive)
        {
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
            }
            return;
        }

        // Nếu quái đang bị đẩy lùi thì ưu tiên trượt lùi mượt và tắt anim chạy
        if (isKnockedBack)
        {
            animator.SetBool("isMoving", false);
            if (rb != null)
            {
                rb.MovePosition(rb.position + knockBackVelocity * Time.fixedDeltaTime);
            }
            return;
        }

        // Tính khoảng cách và hướng tương đối giữa quái với Player
        float distance = Vector2.Distance(Player.transform.position, transform.position);
        Vector3 enemyDirectionLocal = Player.transform.InverseTransformPoint(transform.position);

        // Xoay hướng mặt của quái nhìn về phía Player
        if (enemyDirectionLocal.x < 0)
        {
            if (hasFireRunRight)
            {
                animator.SetBool("run-right", true);
                animator.SetBool("run-left", false);
            }
            else
            {
                spriteRenderer.flipX = false;
            }
        }
        else
        {
            if (hasFireRunLeft)
            {
                animator.SetBool("run-right", false);
                animator.SetBool("run-left", true);
            }
            else
            {
                spriteRenderer.flipX = true;
            }
        }

        // Xử lý hành vi dựa vào khoảng cách tới Player
        if (distance < enemyModel.chaseDistanceThreshold)
        {
            if (distance <= enemyModel.attackDistanceThreshold)
            {
                // Đã vào tầm đánh -> dừng di chuyển và tung đòn nếu hết thời gian chờ
                rb.linearVelocity = Vector2.zero;
                animator.SetBool("isMoving", false);

                if (passTime >= attackDelay)
                {
                    passTime = 0;
                    animator.SetTrigger("attack");
                }
            }
            else
            {
                // Đang trong tầm phát hiện -> di chuyển đuổi theo Player
                Vector2 v = (Player.transform.position - transform.position);
                rb.AddForce(v.normalized * enemyModel._speed * Time.fixedDeltaTime);
                animator.SetBool("isMoving", true);
            }
        }
        else
        {
            // Ngoài tầm phát hiện -> dừng đứng yên
            rb.linearVelocity = Vector2.zero;
            animator.SetBool("isMoving", false);
        }

        // Đếm thời gian hồi đòn đánh (dùng Time.fixedDeltaTime vì đang ở trong FixedUpdate)
        if (passTime <= attackDelay)
        {
            passTime += Time.fixedDeltaTime;
        }
    }

    // Vẽ vòng tròn tầm phát hiện và tầm đánh trong cửa sổ Scene để dễ chỉnh sửa
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, chaseDistanceThreshold);
        Gizmos.DrawWireSphere(transform.position, attackDistanceThreshold);
    }

    // Quái nhận sát thương (có trừ giáp của quái, tối thiểu mất 1 máu + chạy hiệu ứng nháy đỏ và tia lửa)
    public virtual void OnHit(float dame)
    {
        if (!enemyModel._isLive)
        {
            return;
        }

        // Tính sát thương thực tế sau khi trừ giáp
        float actualDamage = dame - enemyModel._armor;
        if (actualDamage < 1f)
        {
            actualDamage = 1f;
        }

        enemyModel._health -= actualDamage;
        if (enemyModel._health < 0)
        {
            enemyModel._health = 0;
        }

        CheckIsDie();

        // Chỉ chạy animation "hit" khi quái CÒN SỐNG, không bị spam liên tục để tránh lỗi giật anim sau khi đánh xong
        if (enemyModel._isLive && allowHitAnimation && Time.time >= nextHitAnimTime)
        {
            nextHitAnimTime = Time.time + 0.35f;
            animator.ResetTrigger("hit");
            animator.SetTrigger("hit");
            StartCoroutine(ClearHitTriggerSoon());
        }
        else if (!enemyModel._isLive)
        {
            // Nếu quái vừa chết thì xóa sạch trigger "hit" để chuyển thẳng sang animation chết mượt mà
            animator.ResetTrigger("hit");
        }

        // Chạy hiệu ứng nháy đỏ sáng và bắn tia lửa trúng đòn
        PlayHitVisualFeedback();
        CombatVFX.SpawnHitEffect(transform.position, new Color(1f, 0.9f, 0.6f), 8);

        if (CanvasController != null)
        {
            CanvasController.UpdateHP(enemyModel._health, enemyModel._maxHP);
        }
    }

    // Xóa trigger "hit" còn tồn đọng sau 0.15s để quái không tự chạy lại anim hit khi người chơi đã ngừng đánh
    private IEnumerator ClearHitTriggerSoon()
    {
        yield return new WaitForSeconds(0.15f);
        if (animator != null)
        {
            animator.ResetTrigger("hit");
        }
    }

    // Quái nhận sát thương kèm đẩy lùi mượt
    public void OnHit(float dame, Vector2 knock)
    {
        if (!enemyModel._isLive)
        {
            return;
        }

        OnHit(dame);

        // Nếu quái còn sống, có lực đẩy và cho phép đẩy lùi (knockBackMultiplier > 0) thì đẩy lùi mượt
        if (enemyModel._isLive && knock.sqrMagnitude > 0.01f && knockBackMultiplier > 0f)
        {
            if (knockBackCoroutine != null)
            {
                StopCoroutine(knockBackCoroutine);
            }
            knockBackCoroutine = StartCoroutine(KnockBackRoutine(knock.normalized));
        }
    }

    // Coroutine đẩy lùi quái mượt trong thời gian ngắn rồi dừng lại
    private IEnumerator KnockBackRoutine(Vector2 direction)
    {
        isKnockedBack = true;
        float elapsed = 0f;
        float startSpeed = knockBackSpeed * knockBackMultiplier;

        while (elapsed < knockBackDuration)
        {
            // Giảm dần tốc độ văng lùi theo thời gian cho tự nhiên
            float t = elapsed / knockBackDuration;
            knockBackVelocity = direction * Mathf.Lerp(startSpeed, 0f, t);

            elapsed += Time.deltaTime;
            yield return null;
        }

        knockBackVelocity = Vector2.zero;
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }
        isKnockedBack = false;
        knockBackCoroutine = null;
    }

    // Kích hoạt hiệu ứng nháy màu đỏ khi quái trúng đòn (không đổi scale để tránh làm méo hình và thanh máu)
    protected void PlayHitVisualFeedback()
    {
        if (hitFlashCoroutine != null)
        {
            StopCoroutine(hitFlashCoroutine);
            if (spriteRenderer != null)
            {
                spriteRenderer.color = originalColor;
            }
        }
        hitFlashCoroutine = StartCoroutine(HitFlashRoutine());
    }

    // Coroutine nháy đỏ trong 0.1 giây rồi trả lại màu gốc
    private IEnumerator HitFlashRoutine()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = new Color(1f, 0.35f, 0.35f, 1f);
        }

        yield return new WaitForSeconds(0.1f);

        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }
        hitFlashCoroutine = null;
    }

    // Kiểm tra máu về 0 thì chuyển quái sang trạng thái chết để chạy animation chết
    public void CheckIsDie()
    {
        if (enemyModel._health <= 0 && enemyModel._isLive)
        {
            enemyModel.EnemyDie();
            animator.SetBool("isLive", enemyModel._isLive);
        }
    }

    // Được gọi từ Animation Event khi quái chạy xong animation chết
    public void Death()
    {
        // Chống gọi lặp 2 lần
        if (isDeadProcessed)
        {
            return;
        }
        isDeadProcessed = true;

        // Hiệu ứng hạt nổ tung khi quái bị tiêu diệt
        CombatVFX.SpawnDeathEffect(transform.position, new Color(1f, 0.5f, 0.25f));

        // Rơi vật phẩm phù hợp với màn chơi hiện tại
        if (listDropItem != null && listDropItem.Count > 0)
        {
            DropItem();
        }

        // Cộng kinh nghiệm cho Player (kiểm tra Player còn tồn tại để tránh lỗi)
        if (Player != null)
        {
            PlayerController pc = Player.GetComponent<PlayerController>();
            if (pc != null)
            {
                pc.TextCT("+" + this.enemyModel._exp.ToString() + " EXP", Color.cyan);
                pc.IncreaExp(this.enemyModel._exp);
            }
        }

        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlaySFX("monster kill");
        }

        Destroy(gameObject);
    }

    // Được gọi từ Animation Event ở đúng khung hình quái tung đòn đánh
    public void AttackPlayer()
    {
        if (!enemyModel._isLive)
        {
            return;
        }

        // Quét tất cả collider xung quanh quái trong bán kính tầm đánh
        Collider2D[] col = Physics2D.OverlapCircleAll(transform.position, attackDistanceThreshold);
        for (int i = 0; i < col.Length; i++)
        {
            if (col[i].gameObject.CompareTag("Player"))
            {
                IAgent agent = col[i].gameObject.GetComponent<IAgent>();
                if (agent != null)
                {
                    Vector2 direction = (col[i].gameObject.transform.position - transform.position).normalized;
                    direction = direction * 2;

                    if (AudioManager.instance != null)
                    {
                        AudioManager.instance.PlaySFX("monster attack");
                    }

                    agent.OnHit(this.enemyModel._dame, direction);

                    // Đánh trúng Player rồi thì thoát vòng lặp để không gây sát thương 2 lần trong 1 đòn
                    break;
                }
            }
        }
    }

    // Rơi vật phẩm theo cấp độ màn chơi: màn thấp rơi đồ yếu, màn cao rơi đồ xịn + tỉ lệ rơi bình máu ổn định
    public void DropItem()
    {
        int mapStage = SceneManager.GetActiveScene().buildIndex;

        // Tìm bình máu trong danh sách (ưu tiên khoảng 30% tỉ lệ rơi bình máu để người chơi đủ hồi phục qua màn)
        GameObject hpPotionPrefab = null;
        List<GameObject> validItems = new List<GameObject>();

        for (int i = 0; i < listDropItem.Count; i++)
        {
            GameObject prefab = listDropItem[i];
            if (prefab == null)
            {
                continue;
            }

            Item itemComp = prefab.GetComponent<Item>();
            if (itemComp == null || itemComp.InventoryItem == null)
            {
                continue;
            }

            ItemModel item = itemComp.InventoryItem;

            // Lưu riêng bình HP (ID == 2)
            if (item.ID == 2)
            {
                hpPotionPrefab = prefab;
            }

            // Chỉ đưa vào danh sách rơi những món đồ phù hợp với cấp độ màn hiện tại
            if (IsItemAllowedForMap(item, mapStage))
            {
                validItems.Add(prefab);
            }
        }

        // 30% cơ hội rơi thẳng bình máu (nếu quái có bình máu trong danh sách)
        if (hpPotionPrefab != null && Random.Range(0, 100) < 30)
        {
            Instantiate(hpPotionPrefab, gameObject.transform.position, Quaternion.identity);
            return;
        }

        // Nếu lọc được đồ hợp màn thì rơi ngẫu nhiên trong danh sách đó
        if (validItems.Count > 0)
        {
            int randomIndex = Random.Range(0, validItems.Count);
            Instantiate(validItems[randomIndex], gameObject.transform.position, Quaternion.identity);
            return;
        }

        // Phòng hờ nếu quái chỉ gắn 1 món duy nhất (như Slime chỉ gắn bình HP)
        int fallbackIndex = Random.Range(0, listDropItem.Count);
        if (listDropItem[fallbackIndex] != null)
        {
            Instantiate(listDropItem[fallbackIndex], gameObject.transform.position, Quaternion.identity);
        }
    }

    // Kiểm tra xem món đồ có phù hợp để rơi ở màn mapStage hay không (tránh màn 1 rơi đồ cuối quá mạnh)
    private bool IsItemAllowedForMap(ItemModel item, int mapStage)
    {
        // Bình máu (ID 2) và Vàng/Đá quý (type == 0) được phép rơi ở mọi màn
        if (item.ID == 2 || item.type == 0)
        {
            return true;
        }

        // Màn 1 (Map 2): chỉ rơi đồ cấp 1 (Dao nhỏ +3, Kiếm bạc +5, Mũ Vải/Bạc <= 10 HP, Giáp bạc <= 2, Giày bạc)
        if (mapStage <= 1)
        {
            if (item.type == 4 && item.dame <= 5) return true;
            if (item.type == 1 && item.HP <= 10) return true;
            if (item.type == 2 && item.Armor <= 2) return true;
            if (item.type == 3 && item.Speed <= 1) return true;
            return false;
        }

        // Màn 2 (Map 3): rơi đồ cấp 2 (Kiếm 5..10 Dame, Mũ 10..20 HP, Giáp 2..4 Armor, Giày)
        if (mapStage == 2)
        {
            if (item.type == 4 && item.dame >= 5 && item.dame <= 10) return true;
            if (item.type == 1 && item.HP >= 10 && item.HP <= 20) return true;
            if (item.type == 2 && item.Armor >= 2 && item.Armor <= 4) return true;
            if (item.type == 3) return true;
            return false;
        }

        // Màn 3 (map 4): rơi đồ cấp 3 (Kiếm 10 Dame, Mũ 20..25 HP, Giáp 4..5 Armor, Giày)
        if (mapStage == 3)
        {
            if (item.type == 4 && item.dame >= 10 && item.dame <= 15) return true;
            if (item.type == 1 && item.HP >= 20 && item.HP <= 25) return true;
            if (item.type == 2 && item.Armor >= 4 && item.Armor <= 5) return true;
            if (item.type == 3) return true;
            return false;
        }

        // Màn 4 (map 5): rơi đồ cấp 4 (Kiếm 10..20 Dame, Mũ 25..30 HP, Giáp 5..8 Armor, Giày)
        if (mapStage == 4)
        {
            if (item.type == 4 && item.dame >= 10 && item.dame <= 20) return true;
            if (item.type == 1 && item.HP >= 25 && item.HP <= 30) return true;
            if (item.type == 2 && item.Armor >= 5 && item.Armor <= 8) return true;
            if (item.type == 3) return true;
            return false;
        }

        // Màn 5 (map 6) & Màn Boss (Map 1): rơi đồ cấp cao nhất (Kiếm >= 20 Dame, Mũ >= 25 HP, Giáp >= 5 Armor)
        if (item.type == 4 && item.dame >= 20) return true;
        if (item.type == 1 && item.HP >= 25) return true;
        if (item.type == 2 && item.Armor >= 5) return true;
        if (item.type == 3) return true;
        return false;
    }

    // Kiểm tra xem Animator có chứa tham số tên paramName hay không
    public bool HasParameter(string paramName)
    {
        if (animator == null)
        {
            return false;
        }

        foreach (AnimatorControllerParameter param in animator.parameters)
        {
            if (param.name == paramName)
            {
                return true;
            }
        }
        return false;
    }

    // Tìm AnimationClip theo tên trong Animator của quái
    public AnimationClip FindAnimation(string name)
    {
        if (animator == null || animator.runtimeAnimatorController == null)
        {
            return null;
        }

        foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
        {
            if (clip.name == name)
            {
                return clip;
            }
        }

        return null;
    }
}
