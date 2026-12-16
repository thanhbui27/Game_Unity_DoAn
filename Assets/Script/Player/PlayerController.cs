using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// Script điều khiển chính của nhân vật: di chuyển, tấn công, chí mạng, đẩy lùi, bất tử tạm thời, VFX và lưu/tải dữ liệu
public class PlayerController : MonoBehaviour, IAgent, IDataSaveGame
{
    public float deplayAttack = 1f;           // Thời gian hồi giữa 2 lần đánh
    public float knockBackForce;              // Lực đẩy lùi quái khi đánh trúng
    public GameObject healthText;             // Prefab chữ bay hiển thị sát thương / hồi máu / thông báo
    public GameObject EndSceen;               // Prefab màn hình Pause / Game Over
    private Vector2 movementInput;            // Hướng di chuyển nhận từ bàn phím (WASD / phím mũi tên)
    private Vector2 lastMoveDirection = new Vector2(0f, -1f); // Lưu hướng nhìn cuối cùng để đứng yên vẫn chém đúng hướng
    public CanvasController CanvasController; // Script cập nhật thanh máu, thanh EXP và Level trên màn hình
    private bool blockAttack { get; set; } = false; // Cờ khóa đánh khi đang chờ hồi chiêu

    // Biến xử lý đẩy lùi và bất tử ngắn sau khi bị quái đánh trúng
    private bool isKnockedBack = false;       // Đang bị đẩy lùi hay không
    private Vector2 knockBackVelocity;        // Vận tốc đẩy lùi hiện tại
    private bool isInvincible = false;        // Đang trong thời gian bất tử tạm thời (tránh bị cắn chết tức khắc)
    public float invincibleTime = 0.4f;       // Thời gian bất tử sau mỗi lần trúng đòn (giây)

    // Biến tạo bụi dưới chân khi chạy
    private float dustTimer = 0f;
    private float dustInterval = 0.25f;

    // Biến lưu màu và kích thước gốc để chạy hiệu ứng nháy màu / co giãn khi trúng đòn
    private SpriteRenderer spriteRenderer;
    private Color originalColor = Color.white;
    private Vector3 originalScale = Vector3.one;

    private Rigidbody2D rb;
    private Animator animator;

    [SerializeField]
    public PlayerModel playerModel;           // Dữ liệu chỉ số, trang bị và túi đồ của nhân vật

    private GameData GameData;
    public bool TargetAttack { get; set; }

    public void Awake()
    {
        // Khởi tạo dữ liệu mặc định cho nhân vật (sẽ được ghi đè nếu có file save khi LoadData chạy)
        playerModel = new PlayerModel();
        playerModel.initItemBody();
        playerModel.initItemToBag();
    }

    public void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
        originalScale = transform.localScale;

        animator.SetBool("isLive", playerModel._isLive);

        // Hiển thị đầy đủ máu, EXP và Level lên giao diện ngay khi vào màn
        UpdateUIInfo();
    }

    public void Update()
    {
        // Nếu nhân vật đã chết thì không cập nhật animation di chuyển nữa
        if (!playerModel._isLive)
        {
            return;
        }

        // Chỉ cập nhật hướng nhìn khi người chơi có bấm phím di chuyển
        // Nhờ vậy khi đứng yên bấm đánh, nhân vật vẫn chém theo đúng hướng đang quay mặt thay vì luôn chém xuống dưới
        if (movementInput.sqrMagnitude > 0.01f)
        {
            lastMoveDirection = movementInput.normalized;

            // Tạo hiệu ứng bụi nhỏ ngay gót chân ngược hướng chạy
            dustTimer += Time.deltaTime;
            if (dustTimer >= dustInterval)
            {
                dustTimer = 0f;
                CombatVFX.SpawnDustEffect(transform.position, lastMoveDirection);
            }
        }
        else
        {
            dustTimer = dustInterval;
        }

        animator.SetFloat("Horizontal", lastMoveDirection.x);
        animator.SetFloat("Vertical", lastMoveDirection.y);
        animator.SetFloat("speed", movementInput.sqrMagnitude);

        if (CanvasController != null)
        {
            CanvasController.UpdateExp(playerModel._exp, playerModel.ExpToUpLevel());
        }
    }

    private void FixedUpdate()
    {
        // Đã chết thì đứng yên, không cho di chuyển
        if (!playerModel._isLive)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // Nếu đang bị quái đẩy lùi thì di chuyển theo hướng đẩy lùi (mượt và dừng hẳn sau khi hết thời gian)
        if (isKnockedBack)
        {
            rb.MovePosition(rb.position + knockBackVelocity * Time.fixedDeltaTime);
            return;
        }

        // Giữ vận tốc vật lý bằng 0 để nhân vật không bị trôi trượt do LinearDrag = 0
        rb.linearVelocity = Vector2.zero;

        // Di chuyển nhân vật theo phím bấm
        rb.MovePosition(rb.position + movementInput * playerModel._speed * Time.fixedDeltaTime);
    }

    // Hàm nhận sự kiện di chuyển từ Unity Input System
    void OnMovement(InputValue value)
    {
        movementInput = value.Get<Vector2>();
    }

    // Hàm nhận sự kiện bấm nút tấn công từ Unity Input System
    void OnAttack()
    {
        Attack();
    }

    // Cập nhật toàn bộ thanh HP, thanh EXP và số Level trên giao diện
    public void UpdateUIInfo()
    {
        if (CanvasController == null || playerModel == null)
        {
            return;
        }

        CanvasController.UpdateHP(playerModel._health, playerModel._maxHP);
        CanvasController.initInfoHp(playerModel._health, playerModel._maxHP);
        CanvasController.UpdateExp(playerModel._exp, playerModel.ExpToUpLevel());
        CanvasController.UpdateLevel(playerModel._level);
    }

    // Xử lý khi nhân vật lên cấp: phát âm thanh, cộng chỉ số, bung hạt vàng, cập nhật UI và hiện thông báo
    public void UpLevel()
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlaySFX("player uplevel");
        }

        playerModel.UpLevel();
        UpdateUIInfo();

        // Hiệu ứng hạt lấp lánh bay lên khi lên cấp
        CombatVFX.SpawnLevelUpEffect(transform.position);
        this.TextCT("Up level " + playerModel._level, Color.yellow);
    }

    // Thực hiện đòn đánh
    public void Attack()
    {
        // Không cho đánh khi đang hồi chiêu, đã chết hoặc game đang tạm dừng (mở túi đồ / pause)
        if (blockAttack || !playerModel._isLive || Time.timeScale == 0)
        {
            return;
        }

        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlaySFX("player attack");
        }

        animator.SetTrigger("isAttack");
        blockAttack = true;
        StartCoroutine(DelayAttack());
    }

    // Chờ hết thời gian hồi chiêu rồi mới cho đánh tiếp
    private IEnumerator DelayAttack()
    {
        yield return new WaitForSeconds(deplayAttack);
        blockAttack = false;
    }

    // Xử lý khi vùng đánh của Player chạm vào quái vật
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            // Kiểm tra nếu quái đã chết rồi thì bỏ qua, không đánh tiếp và không hiện chữ sát thương
            Enemy enemy = collision.gameObject.GetComponent<Enemy>();
            if (enemy != null && enemy.enemyModel != null && !enemy.enemyModel._isLive)
            {
                return;
            }

            IAgent agent = collision.gameObject.GetComponent<IAgent>();
            if (agent != null)
            {
                // Tính tỉ lệ Chí mạng (20% cơ hội gây 1.5 lần sát thương) cho chiến đấu sinh động hơn
                bool isCrit = Random.Range(0, 100) < 20;
                float dealDamage = playerModel._dame;
                if (isCrit)
                {
                    dealDamage = Mathf.Round(playerModel._dame * 1.5f);
                }

                // Tính hướng đẩy lùi từ Player về phía quái
                Vector2 direction = (collision.gameObject.transform.position - transform.position).normalized;
                string nameGameObject = collision.gameObject.name.Split('-')[0];

                // Quái cây (plant) đứng yên tại chỗ nên không bị đẩy lùi
                if (nameGameObject != null && nameGameObject.Equals("plant"))
                {
                    direction = Vector2.zero;
                    agent.OnHit(dealDamage, direction);
                }
                else
                {
                    direction = direction * knockBackForce;
                    agent.OnHit(dealDamage, direction);
                }

                // Tính sát thương thực tế sau khi trừ giáp quái để hiển thị khớp với máu quái mất
                float showDamage = dealDamage;
                if (enemy != null && enemy.enemyModel != null)
                {
                    showDamage = dealDamage - enemy.enemyModel._armor;
                    if (showDamage < 1f)
                    {
                        showDamage = 1f;
                    }
                }

                // Hiện chữ sát thương ngay trên đầu con quái bị đánh (thay vì trên đầu Player)
                Vector3 enemyTopPos = collision.transform.position + new Vector3(0f, 0.25f, 0f);
                if (isCrit)
                {
                    TextCTAtPosition(enemyTopPos, "CRIT -" + showDamage.ToString() + "!", new Color(1f, 0.75f, 0.1f));
                    CombatVFX.SpawnHitEffect(collision.transform.position, new Color(1f, 0.75f, 0.1f), 14);
                    if (CameraFollow.instance != null)
                    {
                        CameraFollow.instance.ShakeCamera(0.12f, 0.06f);
                    }
                }
                else
                {
                    TextCTAtPosition(enemyTopPos, "-" + showDamage.ToString(), Color.cyan);
                    if (CameraFollow.instance != null)
                    {
                        CameraFollow.instance.ShakeCamera(0.06f, 0.03f);
                    }
                }
            }
        }
    }

    // Nhân vật nhận sát thương (không có lực đẩy lùi)
    public void OnHit(float dame)
    {
        // Đã chết hoặc đang trong thời gian bất tử tạm thời thì bỏ qua
        if (!playerModel._isLive || isInvincible)
        {
            return;
        }

        // Tính sát thương thực tế sau khi trừ giáp (tối thiểu luôn mất 1 máu)
        float actualDamage = dame - playerModel._armor;
        if (actualDamage < 1f)
        {
            actualDamage = 1f;
        }

        playerModel._health -= actualDamage;
        if (playerModel._health < 0)
        {
            playerModel._health = 0;
        }

        CheckIsDie();

        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlaySFX("player hit");
        }

        animator.SetTrigger("hit");

        if (CanvasController != null)
        {
            CanvasController.UpdateHP(playerModel._health, playerModel._maxHP);
        }

        // Hiệu ứng trúng đòn: chữ đỏ, tia lửa đỏ và rung nhẹ Camera
        TextCT("-" + actualDamage.ToString(), Color.red);
        CombatVFX.SpawnHitEffect(transform.position, Color.red, 10);

        if (CameraFollow.instance != null)
        {
            CameraFollow.instance.ShakeCamera(0.15f, 0.07f);
        }

        // Nếu vẫn còn sống thì bật bất tử ngắn + nhấp nháy để người chơi kịp né đòn tiếp theo
        if (playerModel._isLive)
        {
            StartCoroutine(InvincibleFlashRoutine());
        }
    }

    // Nhân vật nhận sát thương kèm lực đẩy lùi
    public void OnHit(float dame, Vector2 knock)
    {
        if (!playerModel._isLive || isInvincible)
        {
            return;
        }

        OnHit(dame);

        // Chạy hiệu ứng đẩy lùi mượt trong 0.12 giây rồi dừng hẳn (không bị trôi trượt mãi)
        if (playerModel._isLive && knock.sqrMagnitude > 0.01f)
        {
            StartCoroutine(PlayerKnockBackRoutine(knock.normalized));
        }
    }

    // Coroutine đẩy lùi Player ngắn và gọn rồi dừng hẳn
    private IEnumerator PlayerKnockBackRoutine(Vector2 knockDirection)
    {
        isKnockedBack = true;
        knockBackVelocity = knockDirection * 2.2f;

        yield return new WaitForSeconds(0.12f);

        knockBackVelocity = Vector2.zero;
        isKnockedBack = false;
    }

    // Coroutine tạo thời gian bất tử ngắn kèm nháy đỏ và nhấp nháy mờ cho nhân vật
    private IEnumerator InvincibleFlashRoutine()
    {
        isInvincible = true;

        if (spriteRenderer != null)
        {
            // Nháy đỏ ngay khi vừa trúng đòn
            spriteRenderer.color = new Color(1f, 0.35f, 0.35f, 1f);
            yield return new WaitForSeconds(0.08f);

            // Nhấp nháy trong suốt trong phần thời gian bất tử còn lại
            float elapsed = 0.08f;
            bool isFaded = true;
            while (elapsed < invincibleTime)
            {
                Color c = originalColor;
                if (isFaded)
                {
                    c.a = 0.45f;
                }
                else
                {
                    c.a = 1f;
                }
                spriteRenderer.color = c;
                isFaded = !isFaded;

                yield return new WaitForSeconds(0.07f);
                elapsed += 0.07f;
            }

            // Trả lại màu gốc bình thường
            spriteRenderer.color = originalColor;
        }
        else
        {
            yield return new WaitForSeconds(invincibleTime);
        }

        isInvincible = false;
    }

    // Cộng điểm kinh nghiệm và tự động lên cấp nếu đủ (dùng while phòng trường hợp lên nhiều cấp 1 lúc)
    public void IncreaExp(int exp)
    {
        playerModel._exp += exp;

        while (playerModel._exp >= playerModel.ExpToUpLevel())
        {
            UpLevel();
        }

        UpdateUIInfo();
    }

    // Được gọi từ Animation Event sau khi chạy xong animation chết của nhân vật
    public void Death()
    {
        // Bung hiệu ứng hạt khi nhân vật ngã xuống
        CombatVFX.SpawnDeathEffect(transform.position, Color.red);

        Time.timeScale = 0;
        if (EndSceen != null && EndScreenManager.Instance == null)
        {
            Instantiate(EndSceen);
        }
        if (EndScreenManager.Instance != null)
        {
            EndScreenManager.Instance.ActionGame(true);
        }
        Destroy(gameObject);
    }

    // Xử lý khi bấm phím ESC: nếu túi đồ đang mở thì đóng túi đồ, ngược lại bật/tắt màn hình Pause
    public void OnEsc()
    {
        if (!playerModel._isLive)
        {
            return;
        }

        // Nếu đang mở túi đồ thì nhấn ESC để đóng túi đồ trước (tránh mở chồng màn hình Pause)
        InventoryManager invManager = GetComponentInChildren<InventoryManager>();
        if (invManager != null && invManager.IsInventoryOpen())
        {
            invManager.CloseInventory();
            return;
        }

        // Nếu màn hình Pause đang mở thì đóng lại để chơi tiếp
        if (EndScreenManager.Instance != null)
        {
            EndScreenManager.Instance.CloseUi();
            return;
        }

        // Nếu chưa mở thì tạo màn hình Pause và tạm dừng game
        if (EndSceen != null)
        {
            Instantiate(EndSceen);
            if (EndScreenManager.Instance != null)
            {
                EndScreenManager.Instance.ActionGame(true);
            }
        }
    }

    // Hồi máu cho nhân vật. Trả về true nếu hồi thành công, false nếu máu đã đầy (để không trừ bình máu)
    public bool RestoreHP(int hp)
    {
        if (playerModel._health >= playerModel._maxHP)
        {
            TextCT("Hp đang đầy", Color.yellow);
            return false;
        }

        // Hồi ít nhất 30% máu tối đa (giúp bình máu vẫn hữu ích khi lên màn cao và đánh Boss)
        int minHeal = Mathf.RoundToInt(playerModel._maxHP * 0.3f);
        int healAmount = hp;
        if (minHeal > healAmount)
        {
            healAmount = minHeal;
        }

        playerModel._health += healAmount;
        if (playerModel._health > playerModel._maxHP)
        {
            playerModel._health = playerModel._maxHP;
        }

        if (CanvasController != null)
        {
            CanvasController.UpdateHP(playerModel._health, playerModel._maxHP);
        }

        // Hiệu ứng hạt xanh lá bay lên khi hồi máu
        CombatVFX.SpawnHealEffect(transform.position);
        TextCT("+" + healAmount.ToString() + " HP", Color.green);
        return true;
    }

    // Tạo chữ bay nổi trên màn hình tại vị trí của nhân vật
    public void TextCT(string dame, Color color)
    {
        Vector3 topPos = transform.position + new Vector3(0f, 0.25f, 0f);
        TextCTAtPosition(topPos, dame, color);
    }

    // Tạo chữ bay nổi tại một vị trí bất kỳ trong thế giới game (dùng để hiện sát thương ngay trên đầu quái)
    public void TextCTAtPosition(Vector3 worldPosition, string textContent, Color color)
    {
        if (healthText == null || Camera.main == null)
        {
            return;
        }

        GameObject canvasObj = GameObject.Find("CanvasController");
        if (canvasObj == null)
        {
            return;
        }

        TMP_Text textTMP = Instantiate(healthText).GetComponent<TMP_Text>();
        textTMP.text = textContent;
        textTMP.color = color;

        RectTransform textTransform = textTMP.GetComponent<RectTransform>();
        textTransform.SetParent(canvasObj.transform, false);
        textTransform.position = Camera.main.WorldToScreenPoint(worldPosition);
    }

    // Mặc trang bị và cộng chỉ số
    public void getPowerItem(ItemModel item)
    {
        playerModel.getPowerItem(item, CanvasController);
    }

    // Tháo trang bị và trừ chỉ số
    public void subPowerItem(ItemModel item)
    {
        playerModel.subPowerItem(item, CanvasController);
    }

    // Kiểm tra máu về 0 thì chuyển nhân vật sang trạng thái chết
    public void CheckIsDie()
    {
        if (playerModel._health <= 0 && playerModel._isLive)
        {
            playerModel.PlayerDie();
            if (AudioManager.instance != null)
            {
                AudioManager.instance.PlaySFX("player die");
            }
            animator.SetBool("isLive", playerModel._isLive);
        }
    }

    // Tải dữ liệu nhân vật từ file save
    public void LoadData(GameData gameData)
    {
        if (gameData == null || gameData.player == null)
        {
            return;
        }

        playerModel = gameData.player;

        // Phòng trường hợp file save cũ bị lưu lúc nhân vật đã hết máu -> hồi lại đầy máu để chơi tiếp
        if (!playerModel._isLive || playerModel._health <= 0)
        {
            playerModel._isLive = true;
            playerModel._health = playerModel._maxHP;
        }

        // Đảm bảo danh sách ô trang bị và ô túi đồ luôn đủ số lượng
        if (playerModel.itemBody == null || playerModel.itemBody.Count < 4)
        {
            playerModel.initItemBody();
        }
        if (playerModel.itemToBag == null || playerModel.itemToBag.Count < 40)
        {
            playerModel.initItemToBag();
        }

        if (animator != null)
        {
            animator.SetBool("isLive", playerModel._isLive);
        }

        UpdateUIInfo();
    }

    // Ghi dữ liệu nhân vật vào GameData (chỉ lưu khi nhân vật còn sống)
    public void SaveData(ref GameData gameData)
    {
        if (gameData == null || playerModel == null)
        {
            return;
        }

        // Không ghi đè file save nếu nhân vật đã chết để tránh lần sau Continue bị chết sẵn
        if (!playerModel._isLive || playerModel._health <= 0)
        {
            return;
        }

        gameData.player = playerModel;
    }
}
