using UnityEngine;

// Lớp tiện ích tạo nhanh các hiệu ứng hạt (VFX 2D) bằng code mà không cần gắn thêm Prefab trong Inspector
public static class CombatVFX
{
    // Dùng chung 1 Material Sprites/Default để tiết kiệm bộ nhớ và tránh lỗi mất shader (màu hồng)
    private static Material cachedParticleMat;

    private static Material GetParticleMaterial()
    {
        if (cachedParticleMat == null)
        {
            Shader spriteShader = Shader.Find("Sprites/Default");
            if (spriteShader != null)
            {
                cachedParticleMat = new Material(spriteShader);
            }
        }
        return cachedParticleMat;
    }

    // Hiệu ứng tia lửa văng ra khi chém trúng quái hoặc nhận sát thương
    public static void SpawnHitEffect(Vector3 position, Color color, int particleCount)
    {
        SpawnBurst(position, color, particleCount, 0.07f, 2.0f, 0.28f, 0f);
    }

    // Hiệu ứng bung khói / năng lượng khi quái vật bị tiêu diệt
    public static void SpawnDeathEffect(Vector3 position, Color color)
    {
        SpawnBurst(position, color, 16, 0.1f, 2.5f, 0.45f, 0.2f);
    }

    // Hiệu ứng hạt lấp lánh bay lên khi nhân vật lên cấp
    public static void SpawnLevelUpEffect(Vector3 position)
    {
        SpawnBurst(position + new Vector3(0f, 0.1f, 0f), new Color(1f, 0.9f, 0.2f), 20, 0.09f, 2.2f, 0.65f, -1.0f);
    }

    // Hiệu ứng hạt xanh lá bay lên khi nhân vật uống bình hồi máu
    public static void SpawnHealEffect(Vector3 position)
    {
        SpawnBurst(position + new Vector3(0f, 0.1f, 0f), new Color(0.2f, 1f, 0.4f), 12, 0.07f, 1.4f, 0.55f, -0.9f);
    }

    // Hiệu ứng bụi nhỏ ngay sát gót chân khi nhân vật đang chạy
    // (Pivot của Player đã nằm sẵn dưới chân nên chỉ lùi nhẹ ngược hướng di chuyển)
    public static void SpawnDustEffect(Vector3 position, Vector2 moveDirection)
    {
        Vector3 backOffset = new Vector3(-moveDirection.x * 0.04f, -moveDirection.y * 0.02f + 0.01f, 0f);
        Vector3 footPos = position + backOffset;
        SpawnBurst(footPos, new Color(0.85f, 0.85f, 0.8f, 0.65f), 3, 0.035f, 0.18f, 0.22f, 0f);
    }

    // Hiệu ứng tia lửa rơi phía sau cầu lửa của Boss khi đang bay
    public static void SpawnFireTrail(Vector3 position)
    {
        SpawnBurst(position, new Color(1f, 0.45f, 0.1f, 0.85f), 3, 0.06f, 0.6f, 0.22f, -0.2f);
    }

    // Hàm dùng chung để tạo 1 hệ thống ParticleSystem 2D, bắn 1 đợt hạt rồi tự xóa GameObject
    private static void SpawnBurst(Vector3 position, Color color, int count, float size, float speed, float lifetime, float gravity)
    {
        GameObject vfxObj = new GameObject("VFX_Burst");
        vfxObj.transform.position = position;

        ParticleSystem ps = vfxObj.AddComponent<ParticleSystem>();

        // Dừng trước khi cấu hình thông số chính
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        // Cấu hình thông số cơ bản (thời gian sống, tốc độ, kích thước, màu sắc)
        var main = ps.main;
        main.duration = lifetime;
        main.loop = false;
        main.startLifetime = new ParticleSystem.MinMaxCurve(lifetime * 0.6f, lifetime);
        main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.4f, speed);
        main.startSize = new ParticleSystem.MinMaxCurve(size * 0.6f, size);
        main.startColor = color;
        main.gravityModifier = gravity;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        // Phát 1 đợt hạt duy nhất (Burst) tại thời điểm 0 giây
        var emission = ps.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, (short)count) });

        // Bắn tỏa nhẹ xung quanh điểm xuất hiện
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.02f;

        // Cho hạt nhỏ dần về 0 trước khi biến mất để nhìn mượt hơn
        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        AnimationCurve curve = new AnimationCurve();
        curve.AddKey(0f, 1f);
        curve.AddKey(1f, 0f);
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, curve);

        // Đặt Sorting Layer lên "Layer 3" (cao nhất trong game) để hạt luôn hiển thị nổi trên nền và nhân vật
        ParticleSystemRenderer renderer = vfxObj.GetComponent<ParticleSystemRenderer>();
        if (renderer != null)
        {
            Material mat = GetParticleMaterial();
            if (mat != null)
            {
                renderer.sharedMaterial = mat;
            }
            renderer.sortingLayerName = "Layer 3";
            renderer.sortingOrder = 50;
        }

        // Bắt đầu chạy hiệu ứng và tự xóa sau khi hạt tắt hết
        ps.Play();
        Object.Destroy(vfxObj, lifetime + 0.2f);
    }
}
