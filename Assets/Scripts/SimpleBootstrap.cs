using UnityEngine;

public static class SimpleBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Build()
    {
        if (Object.FindObjectOfType<ChronoPlayerController>() != null) return;

        GameObject root = new GameObject("ChronoDemo");
        Object.DontDestroyOnLoad(root);

        GameObject lightGo = new GameObject("Directional Light");
        lightGo.transform.SetParent(root.transform);
        lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        Light light = lightGo.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.15f;
        light.color = new Color(1f, 0.98f, 0.92f);

        Camera cam = Camera.main;
        GameObject camGo = cam ? cam.gameObject : new GameObject("Main Camera");
        camGo.transform.SetParent(root.transform);
        if (!cam) cam = camGo.AddComponent<Camera>();
        cam.tag = "MainCamera";
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.11f, 0.12f, 0.14f);
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane = 250f;

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.24f, 0.26f, 0.30f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogColor = new Color(0.13f, 0.14f, 0.16f);
        RenderSettings.fogDensity = 0.0125f;

        GameObject arena = new GameObject("Arena");
        arena.transform.SetParent(root.transform);
        BuildArena(arena.transform);

        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "Floor";
        floor.transform.SetParent(arena.transform);
        floor.transform.localScale = new Vector3(6.0f, 1f, 6.0f);
        floor.transform.position = Vector3.zero;
        ApplyColor(floor, new Color(0.18f, 0.42f, 0.22f), 0.0f, 0.1f);

        GameObject path = GameObject.CreatePrimitive(PrimitiveType.Cube);
        path.name = "Path";
        path.transform.SetParent(arena.transform);
        path.transform.position = new Vector3(0f, 0.05f, 0f);
        path.transform.localScale = new Vector3(6.5f, 0.1f, 2.6f);
        ApplyColor(path, new Color(0.38f, 0.34f, 0.30f), 0.0f, 0.05f);

        GameObject player = CreateCuteCat(arena.transform, new Vector3(0f, 1.0f, -3.5f));
        player.AddComponent<ChronoTimeDebt>();
        player.AddComponent<ChronoRewindRecorder>();
        player.AddComponent<SimpleHealth>();
        player.AddComponent<ChronoPlayerController>();

        GameObject enemy = CreateCuteDog(arena.transform, new Vector3(0f, 1.0f, 3.5f));
        enemy.AddComponent<SimpleHealth>();
        CollectorChaserAI ai = enemy.AddComponent<CollectorChaserAI>();
        ai.SetTarget(player.transform);

        SimpleCameraRig rig = camGo.GetComponent<SimpleCameraRig>();
        if (!rig) rig = camGo.AddComponent<SimpleCameraRig>();
        rig.SetTarget(player.transform);

        ChronoHud hud = camGo.GetComponent<ChronoHud>();
        if (!hud) hud = camGo.AddComponent<ChronoHud>();
        hud.Bind(player.GetComponent<ChronoTimeDebt>(), player.GetComponent<SimpleHealth>(), ai);
    }

    private static void BuildArena(Transform parent)
    {
        CreateFenceRing(parent, 8.3f, 40);

        for (int i = 0; i < 10; i++)
        {
            float angle = (i + 0.25f) * Mathf.PI * 2f / 10f;
            Vector3 pos = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * 7.0f;
            float s = Mathf.Lerp(0.9f, 1.25f, Mathf.Abs(Mathf.Sin(i * 12.31f)));
            CreateTree(parent, pos, s);
        }

        for (int i = 0; i < 14; i++)
        {
            float angle = (i + 0.5f) * Mathf.PI * 2f / 14f;
            Vector3 pos = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * 4.6f;
            if (Mathf.Abs(pos.z) < 1.35f) continue;
            CreateFlower(parent, pos + new Vector3(0.2f * Mathf.Sin(i * 4.2f), 0f, 0.2f * Mathf.Cos(i * 3.7f)));
        }

        CreateCloud(parent, new Vector3(-6.0f, 7.5f, -3.0f), 1.25f);
        CreateCloud(parent, new Vector3(5.5f, 8.1f, 1.5f), 1.45f);
        CreateCloud(parent, new Vector3(0.0f, 7.8f, 6.0f), 1.1f);
    }

    private static void ApplyColor(GameObject go, Color color, float metallic, float smoothness)
    {
        Renderer r = go ? go.GetComponent<Renderer>() : null;
        if (!r) return;

        Material m = r.material;
        if (!m) return;

        m.color = color;
        if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", Mathf.Clamp01(metallic));
        if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", Mathf.Clamp01(smoothness));
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", Mathf.Clamp01(smoothness));
    }

    private static GameObject CreateCuteCat(Transform parent, Vector3 position)
    {
        GameObject root = new GameObject("Player_Cat");
        root.transform.SetParent(parent);
        root.transform.position = position;
        root.transform.rotation = Quaternion.identity;

        Color fur = new Color(0.92f, 0.84f, 0.74f);
        Color accent = new Color(0.20f, 0.65f, 1.00f);

        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        body.name = "Body";
        body.transform.SetParent(root.transform);
        body.transform.localPosition = new Vector3(0f, 0.35f, 0.05f);
        body.transform.localScale = new Vector3(1.05f, 0.90f, 1.10f);
        ApplyColor(body, fur, 0f, 0.25f);

        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        head.name = "Head";
        head.transform.SetParent(root.transform);
        head.transform.localPosition = new Vector3(0f, 1.00f, 0.55f);
        head.transform.localScale = new Vector3(0.82f, 0.80f, 0.82f);
        ApplyColor(head, fur, 0f, 0.3f);

        GameObject earL = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        earL.name = "EarL";
        earL.transform.SetParent(head.transform);
        earL.transform.localPosition = new Vector3(-0.32f, 0.45f, 0.02f);
        earL.transform.localScale = new Vector3(0.28f, 0.38f, 0.18f);
        ApplyColor(earL, fur * 0.92f, 0f, 0.25f);

        GameObject earR = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        earR.name = "EarR";
        earR.transform.SetParent(head.transform);
        earR.transform.localPosition = new Vector3(0.32f, 0.45f, 0.02f);
        earR.transform.localScale = new Vector3(0.28f, 0.38f, 0.18f);
        ApplyColor(earR, fur * 0.92f, 0f, 0.25f);

        GameObject eyeL = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        eyeL.name = "EyeL";
        eyeL.transform.SetParent(head.transform);
        eyeL.transform.localPosition = new Vector3(-0.16f, 0.10f, 0.44f);
        eyeL.transform.localScale = new Vector3(0.11f, 0.11f, 0.11f);
        ApplyColor(eyeL, new Color(0.05f, 0.05f, 0.06f), 0f, 0.1f);

        GameObject eyeR = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        eyeR.name = "EyeR";
        eyeR.transform.SetParent(head.transform);
        eyeR.transform.localPosition = new Vector3(0.16f, 0.10f, 0.44f);
        eyeR.transform.localScale = new Vector3(0.11f, 0.11f, 0.11f);
        ApplyColor(eyeR, new Color(0.05f, 0.05f, 0.06f), 0f, 0.1f);

        GameObject nose = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        nose.name = "Nose";
        nose.transform.SetParent(head.transform);
        nose.transform.localPosition = new Vector3(0f, -0.06f, 0.52f);
        nose.transform.localScale = new Vector3(0.10f, 0.08f, 0.08f);
        ApplyColor(nose, new Color(0.95f, 0.55f, 0.62f), 0f, 0.15f);

        GameObject scarf = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        scarf.name = "Scarf";
        scarf.transform.SetParent(root.transform);
        scarf.transform.localPosition = new Vector3(0f, 0.70f, 0.32f);
        scarf.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        scarf.transform.localScale = new Vector3(0.55f, 0.10f, 0.55f);
        ApplyColor(scarf, accent, 0f, 0.35f);

        GameObject tail = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        tail.name = "Tail";
        tail.transform.SetParent(root.transform);
        tail.transform.localPosition = new Vector3(0f, 0.70f, -0.70f);
        tail.transform.localRotation = Quaternion.Euler(0f, 0f, 30f);
        tail.transform.localScale = new Vector3(0.20f, 0.58f, 0.20f);
        ApplyColor(tail, fur * 0.9f, 0f, 0.25f);
        TailWag wag = tail.AddComponent<TailWag>();
        wag.SetParams(22f, 28f);

        root.AddComponent<CuteBounce>();
        return root;
    }

    private static GameObject CreateCuteDog(Transform parent, Vector3 position)
    {
        GameObject root = new GameObject("Collector_Dog");
        root.transform.SetParent(parent);
        root.transform.position = position;
        root.transform.rotation = Quaternion.Euler(0f, 180f, 0f);

        Color fur = new Color(0.70f, 0.54f, 0.38f);
        Color belly = new Color(0.84f, 0.76f, 0.62f);

        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        body.name = "Body";
        body.transform.SetParent(root.transform);
        body.transform.localPosition = new Vector3(0f, 0.34f, 0.02f);
        body.transform.localScale = new Vector3(1.18f, 0.92f, 1.25f);
        ApplyColor(body, fur, 0f, 0.25f);

        GameObject chest = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        chest.name = "Chest";
        chest.transform.SetParent(root.transform);
        chest.transform.localPosition = new Vector3(0f, 0.35f, 0.25f);
        chest.transform.localScale = new Vector3(0.80f, 0.55f, 0.65f);
        ApplyColor(chest, belly, 0f, 0.25f);

        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        head.name = "Head";
        head.transform.SetParent(root.transform);
        head.transform.localPosition = new Vector3(0f, 1.02f, 0.62f);
        head.transform.localScale = new Vector3(0.88f, 0.84f, 0.88f);
        ApplyColor(head, fur, 0f, 0.3f);

        GameObject earL = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        earL.name = "EarL";
        earL.transform.SetParent(head.transform);
        earL.transform.localPosition = new Vector3(-0.42f, 0.14f, 0.05f);
        earL.transform.localRotation = Quaternion.Euler(0f, 0f, 55f);
        earL.transform.localScale = new Vector3(0.18f, 0.35f, 0.18f);
        ApplyColor(earL, fur * 0.85f, 0f, 0.25f);

        GameObject earR = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        earR.name = "EarR";
        earR.transform.SetParent(head.transform);
        earR.transform.localPosition = new Vector3(0.42f, 0.14f, 0.05f);
        earR.transform.localRotation = Quaternion.Euler(0f, 0f, -55f);
        earR.transform.localScale = new Vector3(0.18f, 0.35f, 0.18f);
        ApplyColor(earR, fur * 0.85f, 0f, 0.25f);

        GameObject snout = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        snout.name = "Snout";
        snout.transform.SetParent(head.transform);
        snout.transform.localPosition = new Vector3(0f, -0.10f, 0.56f);
        snout.transform.localScale = new Vector3(0.42f, 0.30f, 0.35f);
        ApplyColor(snout, belly, 0f, 0.2f);

        GameObject nose = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        nose.name = "Nose";
        nose.transform.SetParent(snout.transform);
        nose.transform.localPosition = new Vector3(0f, 0.05f, 0.40f);
        nose.transform.localScale = new Vector3(0.12f, 0.10f, 0.10f);
        ApplyColor(nose, new Color(0.08f, 0.08f, 0.09f), 0f, 0.1f);

        GameObject eyeL = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        eyeL.name = "EyeL";
        eyeL.transform.SetParent(head.transform);
        eyeL.transform.localPosition = new Vector3(-0.18f, 0.10f, 0.44f);
        eyeL.transform.localScale = new Vector3(0.11f, 0.11f, 0.11f);
        ApplyColor(eyeL, new Color(0.05f, 0.05f, 0.06f), 0f, 0.1f);

        GameObject eyeR = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        eyeR.name = "EyeR";
        eyeR.transform.SetParent(head.transform);
        eyeR.transform.localPosition = new Vector3(0.18f, 0.10f, 0.44f);
        eyeR.transform.localScale = new Vector3(0.11f, 0.11f, 0.11f);
        ApplyColor(eyeR, new Color(0.05f, 0.05f, 0.06f), 0f, 0.1f);

        GameObject collar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        collar.name = "Collar";
        collar.transform.SetParent(root.transform);
        collar.transform.localPosition = new Vector3(0f, 0.68f, 0.36f);
        collar.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        collar.transform.localScale = new Vector3(0.60f, 0.10f, 0.60f);
        ApplyColor(collar, new Color(1.00f, 0.35f, 0.20f), 0f, 0.35f);

        GameObject tail = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        tail.name = "Tail";
        tail.transform.SetParent(root.transform);
        tail.transform.localPosition = new Vector3(0f, 0.60f, -0.75f);
        tail.transform.localRotation = Quaternion.Euler(0f, 0f, 15f);
        tail.transform.localScale = new Vector3(0.20f, 0.55f, 0.20f);
        ApplyColor(tail, fur * 0.85f, 0f, 0.25f);
        TailWag wag = tail.AddComponent<TailWag>();
        wag.SetParams(18f, 22f);

        root.AddComponent<CuteBounce>();
        return root;
    }

    private static void CreateTree(Transform parent, Vector3 position, float scale)
    {
        GameObject root = new GameObject("Tree");
        root.transform.SetParent(parent);
        root.transform.position = position;
        root.transform.rotation = Quaternion.Euler(0f, Mathf.Repeat((position.x + position.z) * 40f, 360f), 0f);

        GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.name = "Trunk";
        trunk.transform.SetParent(root.transform);
        trunk.transform.localPosition = new Vector3(0f, 0.9f * scale, 0f);
        trunk.transform.localScale = new Vector3(0.28f * scale, 0.9f * scale, 0.28f * scale);
        ApplyColor(trunk, new Color(0.38f, 0.27f, 0.18f), 0f, 0.05f);

        GameObject crownA = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        crownA.name = "CrownA";
        crownA.transform.SetParent(root.transform);
        crownA.transform.localPosition = new Vector3(0f, 2.0f * scale, 0f);
        crownA.transform.localScale = new Vector3(1.25f * scale, 1.05f * scale, 1.25f * scale);
        ApplyColor(crownA, new Color(0.16f, 0.52f, 0.22f), 0f, 0.15f);

        GameObject crownB = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        crownB.name = "CrownB";
        crownB.transform.SetParent(root.transform);
        crownB.transform.localPosition = new Vector3(-0.45f * scale, 1.75f * scale, 0.15f * scale);
        crownB.transform.localScale = new Vector3(0.95f * scale, 0.85f * scale, 0.95f * scale);
        ApplyColor(crownB, new Color(0.14f, 0.46f, 0.20f), 0f, 0.15f);

        GameObject crownC = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        crownC.name = "CrownC";
        crownC.transform.SetParent(root.transform);
        crownC.transform.localPosition = new Vector3(0.40f * scale, 1.70f * scale, -0.10f * scale);
        crownC.transform.localScale = new Vector3(0.90f * scale, 0.80f * scale, 0.90f * scale);
        ApplyColor(crownC, new Color(0.18f, 0.56f, 0.24f), 0f, 0.15f);
    }

    private static void CreateCloud(Transform parent, Vector3 position, float scale)
    {
        GameObject root = new GameObject("Cloud");
        root.transform.SetParent(parent);
        root.transform.position = position;
        root.transform.rotation = Quaternion.Euler(0f, Mathf.Repeat((position.x - position.z) * 25f, 360f), 0f);

        Color c = new Color(0.90f, 0.92f, 0.97f);
        for (int i = 0; i < 4; i++)
        {
            GameObject puff = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            puff.name = $"Puff_{i:00}";
            puff.transform.SetParent(root.transform);
            float ox = (-0.75f + i * 0.5f) * scale;
            float oy = (0.15f + Mathf.Abs(Mathf.Sin(i * 1.8f)) * 0.18f) * scale;
            float oz = (Mathf.Cos(i * 2.1f) * 0.22f) * scale;
            puff.transform.localPosition = new Vector3(ox, oy, oz);
            float s = Mathf.Lerp(0.9f, 1.25f, Mathf.Abs(Mathf.Sin(i * 2.7f))) * scale;
            puff.transform.localScale = new Vector3(s, s, s);
            ApplyColor(puff, c, 0f, 0.05f);
        }
    }

    private static void CreateFenceRing(Transform parent, float radius, int count)
    {
        GameObject root = new GameObject("Fence");
        root.transform.SetParent(parent);
        root.transform.position = Vector3.zero;

        Color wood = new Color(0.33f, 0.25f, 0.18f);
        for (int i = 0; i < count; i++)
        {
            float angle = i * Mathf.PI * 2f / count;
            Vector3 pos = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius;
            GameObject post = GameObject.CreatePrimitive(PrimitiveType.Cube);
            post.name = $"Post_{i:00}";
            post.transform.SetParent(root.transform);
            post.transform.position = pos + Vector3.up * 0.45f;
            post.transform.localScale = new Vector3(0.18f, 0.9f, 0.18f);
            post.transform.rotation = Quaternion.Euler(0f, -angle * Mathf.Rad2Deg, 0f);
            ApplyColor(post, wood, 0f, 0.05f);
        }

        GameObject railA = GameObject.CreatePrimitive(PrimitiveType.Cube);
        railA.name = "RailA";
        railA.transform.SetParent(root.transform);
        railA.transform.position = new Vector3(0f, 0.80f, 0f);
        railA.transform.localScale = new Vector3(radius * 2.0f, 0.10f, 0.12f);
        ApplyColor(railA, wood * 1.05f, 0f, 0.05f);

        GameObject railB = GameObject.CreatePrimitive(PrimitiveType.Cube);
        railB.name = "RailB";
        railB.transform.SetParent(root.transform);
        railB.transform.position = new Vector3(0f, 0.55f, 0f);
        railB.transform.localScale = new Vector3(radius * 2.0f, 0.10f, 0.12f);
        ApplyColor(railB, wood * 0.95f, 0f, 0.05f);
    }

    private static void CreateFlower(Transform parent, Vector3 position)
    {
        GameObject root = new GameObject("Flower");
        root.transform.SetParent(parent);
        root.transform.position = position;

        GameObject stem = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        stem.name = "Stem";
        stem.transform.SetParent(root.transform);
        stem.transform.localPosition = new Vector3(0f, 0.10f, 0f);
        stem.transform.localScale = new Vector3(0.06f, 0.10f, 0.06f);
        ApplyColor(stem, new Color(0.12f, 0.55f, 0.18f), 0f, 0.05f);

        GameObject bud = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        bud.name = "Bud";
        bud.transform.SetParent(root.transform);
        bud.transform.localPosition = new Vector3(0f, 0.25f, 0f);
        bud.transform.localScale = new Vector3(0.16f, 0.12f, 0.16f);
        float t = Mathf.Abs(Mathf.Sin((position.x + position.z) * 1.9f));
        Color petal = Color.Lerp(new Color(1.0f, 0.55f, 0.80f), new Color(1.0f, 0.90f, 0.35f), t);
        ApplyColor(bud, petal, 0f, 0.2f);
    }
}

public sealed class TailWag : MonoBehaviour
{
    [SerializeField] private float speed = 18f;
    [SerializeField] private float angle = 22f;
    private Quaternion baseRot;

    public void SetParams(float s, float a)
    {
        speed = s;
        angle = a;
    }

    private void Awake()
    {
        baseRot = transform.localRotation;
    }

    private void Update()
    {
        float t = Mathf.Sin(Time.time * speed);
        transform.localRotation = baseRot * Quaternion.Euler(0f, angle * t, 0f);
    }
}

public sealed class CuteBounce : MonoBehaviour
{
    [SerializeField] private float speed = 2.2f;
    [SerializeField] private float amplitude = 0.025f;
    private float baseY;

    private void Awake()
    {
        baseY = transform.localPosition.y;
    }

    private void Update()
    {
        float y = Mathf.Sin(Time.time * speed) * amplitude;
        Vector3 p = transform.localPosition;
        p.y = baseY + y;
        transform.localPosition = p;
    }
}

public sealed class SimpleHealth : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;

    public float MaxHealth => maxHealth;
    public float CurrentHealth { get; private set; }
    public bool IsAlive => CurrentHealth > 0.01f;

    public event System.Action<float, float> Changed;
    public event System.Action Died;

    private void Awake()
    {
        CurrentHealth = Mathf.Max(1f, maxHealth);
        Changed?.Invoke(CurrentHealth, maxHealth);
    }

    public void RestoreFull()
    {
        CurrentHealth = Mathf.Max(1f, maxHealth);
        Changed?.Invoke(CurrentHealth, maxHealth);
    }

    public void ApplyDamage(float amount)
    {
        if (!IsAlive) return;
        if (amount <= 0f) return;

        CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
        Changed?.Invoke(CurrentHealth, maxHealth);

        if (!IsAlive)
        {
            Died?.Invoke();
        }
    }
}

public sealed class ChronoTimeDebt : MonoBehaviour
{
    [SerializeField] private float maxDebtSeconds = 4f;
    [SerializeField] private float collectionStartSeconds = 3.25f;

    public float MaxDebtSeconds => maxDebtSeconds;
    public float CollectionStartSeconds => collectionStartSeconds;
    public float DebtSeconds { get; private set; }
    public bool IsCollecting { get; private set; }
    public float NormalizedDebt => maxDebtSeconds <= 0.0001f ? 0f : Mathf.Clamp01(DebtSeconds / maxDebtSeconds);

    public event System.Action<float, float> Changed;
    public event System.Action CollectionStarted;
    public event System.Action CollectionEnded;

    private void Awake()
    {
        DebtSeconds = 0f;
        IsCollecting = false;
        Changed?.Invoke(DebtSeconds, maxDebtSeconds);
    }

    public void AddDebtSeconds(float seconds)
    {
        if (IsCollecting) return;
        if (seconds <= 0f) return;

        DebtSeconds = Mathf.Clamp(DebtSeconds + seconds, 0f, maxDebtSeconds);
        Changed?.Invoke(DebtSeconds, maxDebtSeconds);

        if (DebtSeconds >= collectionStartSeconds)
        {
            BeginCollection();
        }
    }

    public void ForceClear()
    {
        DebtSeconds = 0f;
        Changed?.Invoke(DebtSeconds, maxDebtSeconds);
    }

    public void BeginCollection()
    {
        if (IsCollecting) return;
        IsCollecting = true;
        CollectionStarted?.Invoke();
    }

    public void EndCollection()
    {
        if (!IsCollecting) return;
        IsCollecting = false;
        ForceClear();
        CollectionEnded?.Invoke();
    }
}

public sealed class ChronoRewindRecorder : MonoBehaviour
{
    private struct Snapshot
    {
        public float time;
        public Vector3 position;
        public Quaternion rotation;
    }

    [SerializeField] private float recordSeconds = 6f;
    [SerializeField] private int recordHz = 50;

    private Snapshot[] buffer;
    private int headIndex;
    private int count;
    private float nextRecordTime;

    public float OldestSnapshotTime
    {
        get
        {
            if (count <= 0) return 0f;
            int oldestIndex = (headIndex - count + buffer.Length) % buffer.Length;
            return buffer[oldestIndex].time;
        }
    }

    public void InitializeIfNeeded()
    {
        if (buffer != null && buffer.Length > 0) return;
        int capacity = Mathf.Max(16, Mathf.CeilToInt(recordSeconds * Mathf.Max(1, recordHz)));
        buffer = new Snapshot[capacity];
        headIndex = 0;
        count = 0;
        nextRecordTime = 0f;
    }

    private void Awake()
    {
        InitializeIfNeeded();
    }

    public void Clear()
    {
        headIndex = 0;
        count = 0;
        nextRecordTime = 0f;
    }

    public void Record(float time)
    {
        InitializeIfNeeded();

        float interval = 1f / Mathf.Max(1, recordHz);
        if (time < nextRecordTime) return;
        nextRecordTime = time + interval;

        headIndex = (headIndex + 1) % buffer.Length;
        buffer[headIndex] = new Snapshot
        {
            time = time,
            position = transform.position,
            rotation = transform.rotation
        };

        if (count < buffer.Length) count++;
    }

    public bool TryGetSnapshotAtOrBefore(float targetTime, out Vector3 position, out Quaternion rotation)
    {
        position = default;
        rotation = default;
        if (count <= 0) return false;

        int idx = headIndex;
        for (int i = 0; i < count; i++)
        {
            Snapshot s = buffer[idx];
            if (s.time <= targetTime)
            {
                position = s.position;
                rotation = s.rotation;
                return true;
            }
            idx = (idx - 1 + buffer.Length) % buffer.Length;
        }

        Snapshot oldest = buffer[(headIndex - count + buffer.Length) % buffer.Length];
        position = oldest.position;
        rotation = oldest.rotation;
        return true;
    }
}

public sealed class ChronoPlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6.0f;
    [SerializeField] private float turnSharpness = 14f;

    [Header("Overdrive")]
    [SerializeField] private float overdriveMultiplier = 2.25f;
    [SerializeField] private float overdriveDebtPerSecond = 0.85f;

    [Header("Dash")]
    [SerializeField] private float dashDistance = 3.75f;
    [SerializeField] private float dashDebtSeconds = 0.75f;

    [Header("Attack")]
    [SerializeField] private float attackCooldownSeconds = 0.25f;
    [SerializeField] private float attackRange = 2.0f;
    [SerializeField] private float attackAngle = 55f;
    [SerializeField] private float attackDamage = 12f;

    [Header("Collection")]
    [SerializeField] private float collectionRewindSeconds = 1.35f;
    [SerializeField] private float collectionDurationSeconds = 0.75f;

    private ChronoTimeDebt debt;
    private ChronoRewindRecorder recorder;
    private SimpleHealth health;

    private float nextAttackTime;
    private bool isRewinding;
    private float rewindStartTime;
    private float rewindFromTime;

    public bool IsRewinding => isRewinding;

    private void Awake()
    {
        debt = GetComponent<ChronoTimeDebt>();
        recorder = GetComponent<ChronoRewindRecorder>();
        health = GetComponent<SimpleHealth>();

        if (debt)
        {
            debt.CollectionStarted += OnCollectionStarted;
            debt.CollectionEnded += OnCollectionEnded;
        }
    }

    private void OnDestroy()
    {
        if (debt)
        {
            debt.CollectionStarted -= OnCollectionStarted;
            debt.CollectionEnded -= OnCollectionEnded;
        }
    }

    private void Update()
    {
        if (recorder) recorder.Record(Time.time);
        if (!health || !health.IsAlive) return;

        if (isRewinding)
        {
            StepRewind();
            return;
        }

        Vector3 input = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"));
        input = Vector3.ClampMagnitude(input, 1f);

        Vector3 camForward = Vector3.forward;
        Vector3 camRight = Vector3.right;
        if (Camera.main)
        {
            camForward = Camera.main.transform.forward;
            camRight = Camera.main.transform.right;
            camForward.y = 0f;
            camRight.y = 0f;
            camForward = camForward.sqrMagnitude < 0.0001f ? Vector3.forward : camForward.normalized;
            camRight = camRight.sqrMagnitude < 0.0001f ? Vector3.right : camRight.normalized;
        }

        Vector3 moveDir = (camRight * input.x + camForward * input.z);
        moveDir = moveDir.sqrMagnitude > 0.0001f ? moveDir.normalized : Vector3.zero;

        bool overdrive = Input.GetKey(KeyCode.LeftShift);
        float speed = moveSpeed * (overdrive ? overdriveMultiplier : 1f);
        if (overdrive && debt) debt.AddDebtSeconds(overdriveDebtPerSecond * Time.deltaTime);

        transform.position += moveDir * (speed * Time.deltaTime);

        if (moveDir.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(moveDir, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 1f - Mathf.Exp(-turnSharpness * Time.deltaTime));
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Vector3 dashDir = moveDir.sqrMagnitude > 0.0001f ? moveDir : transform.forward;
            transform.position += dashDir.normalized * dashDistance;
            if (debt) debt.AddDebtSeconds(dashDebtSeconds);
        }

        if (Input.GetMouseButtonDown(0) && Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + attackCooldownSeconds;
            TryAttack();
        }
    }

    private void TryAttack()
    {
        CollectorChaserAI[] enemies = Object.FindObjectsOfType<CollectorChaserAI>();
        if (enemies == null || enemies.Length == 0) return;

        Vector3 origin = transform.position + Vector3.up * 0.9f;
        Vector3 forward = transform.forward;

        for (int i = 0; i < enemies.Length; i++)
        {
            CollectorChaserAI e = enemies[i];
            if (!e) continue;
            SimpleHealth eh = e.GetComponent<SimpleHealth>();
            if (!eh || !eh.IsAlive) continue;

            Vector3 to = e.transform.position - transform.position;
            to.y = 0f;
            float dist = to.magnitude;
            if (dist > attackRange) continue;
            if (dist > 0.0001f) to /= dist;

            float angle = Vector3.Angle(forward, to);
            if (angle > attackAngle) continue;

            eh.ApplyDamage(attackDamage);
            e.OnHitByPlayer(origin);
        }
    }

    private void OnCollectionStarted()
    {
        if (isRewinding) return;
        if (!recorder) return;

        isRewinding = true;
        rewindStartTime = Time.time;
        rewindFromTime = Mathf.Max(recorder.OldestSnapshotTime, Time.time - collectionRewindSeconds);
    }

    private void OnCollectionEnded()
    {
    }

    private void StepRewind()
    {
        if (!recorder || !debt)
        {
            isRewinding = false;
            return;
        }

        float t = Mathf.InverseLerp(rewindStartTime, rewindStartTime + collectionDurationSeconds, Time.time);
        float targetTime = Mathf.Lerp(Time.time, rewindFromTime, t);

        if (recorder.TryGetSnapshotAtOrBefore(targetTime, out Vector3 pos, out Quaternion rot))
        {
            transform.SetPositionAndRotation(pos, rot);
        }

        if (Time.time >= rewindStartTime + collectionDurationSeconds)
        {
            isRewinding = false;
            debt.EndCollection();
        }
    }
}

public sealed class CollectorChaserAI : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 4.8f;
    [SerializeField] private float preferredRange = 1.9f;
    [SerializeField] private float turnSharpness = 10f;

    [Header("Attack")]
    [SerializeField] private float attackCooldown = 0.9f;
    [SerializeField] private float attackDamage = 10f;
    [SerializeField] private float hitDebtSeconds = 0.4f;

    private Transform target;
    private float nextAttackTime;
    private SimpleHealth selfHealth;

    public void SetTarget(Transform t) => target = t;

    private void Awake()
    {
        selfHealth = GetComponent<SimpleHealth>();
    }

    private void Update()
    {
        if (!selfHealth || !selfHealth.IsAlive) return;
        if (!target) return;

        SimpleHealth targetHealth = target.GetComponent<SimpleHealth>();
        if (!targetHealth || !targetHealth.IsAlive) return;

        Vector3 to = target.position - transform.position;
        to.y = 0f;
        float dist = to.magnitude;
        Vector3 dir = dist <= 0.0001f ? transform.forward : (to / dist);

        if (dist > preferredRange)
        {
            transform.position += dir * (moveSpeed * Time.deltaTime);
        }

        if (dir.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(dir, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 1f - Mathf.Exp(-turnSharpness * Time.deltaTime));
        }

        if (Time.time >= nextAttackTime && dist <= preferredRange + 0.35f)
        {
            nextAttackTime = Time.time + attackCooldown;
            targetHealth.ApplyDamage(attackDamage);
            ChronoTimeDebt debt = target.GetComponent<ChronoTimeDebt>();
            if (debt) debt.AddDebtSeconds(hitDebtSeconds);
        }
    }

    public void OnHitByPlayer(Vector3 hitPoint)
    {
    }
}

public sealed class SimpleCameraRig : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 7.5f, -8.5f);
    [SerializeField] private float followSharpness = 12f;
    [SerializeField] private float lookSharpness = 10f;

    public void SetTarget(Transform t) => target = t;

    private void LateUpdate()
    {
        if (!target) return;

        Vector3 desiredPos = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desiredPos, 1f - Mathf.Exp(-followSharpness * Time.deltaTime));

        Vector3 lookDir = (target.position + Vector3.up * 1.25f) - transform.position;
        if (lookDir.sqrMagnitude > 0.001f)
        {
            Quaternion desiredRot = Quaternion.LookRotation(lookDir.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, 1f - Mathf.Exp(-lookSharpness * Time.deltaTime));
        }
    }
}

public sealed class ChronoHud : MonoBehaviour
{
    private ChronoTimeDebt debt;
    private SimpleHealth playerHealth;
    private CollectorChaserAI enemy;

    private GUIStyle header;
    private GUIStyle body;

    public void Bind(ChronoTimeDebt d, SimpleHealth h, CollectorChaserAI e)
    {
        debt = d;
        playerHealth = h;
        enemy = e;
    }

    private void OnGUI()
    {
        if (header == null)
        {
            header = new GUIStyle(GUI.skin.label) { fontSize = 18 };
            body = new GUIStyle(GUI.skin.label) { fontSize = 14 };
        }

        float hp = playerHealth ? playerHealth.CurrentHealth : 0f;
        float maxHp = playerHealth ? playerHealth.MaxHealth : 0f;
        string hpText = playerHealth ? $"{hp:0}/{maxHp:0}" : "--";

        string debtText = debt ? $"{debt.DebtSeconds:0.00}s / {debt.MaxDebtSeconds:0.00}s" : "--";
        string state = debt ? (debt.IsCollecting ? "追债中(自动倒放)" : "可控") : "--";

        Rect box = new Rect(12, 12, 520, 110);
        GUI.Box(box, "");
        GUI.Label(new Rect(24, 18, 500, 26), "Chrono Demo (最小可玩版本)", header);
        GUI.Label(new Rect(24, 46, 500, 22), $"生命：{hpText}    时间债：{debtText}    状态：{state}", body);
        GUI.Label(new Rect(24, 70, 500, 22), "WASD 移动 | Shift 超速(借时间) | Space 冲刺(借时间) | 鼠标左键 攻击", body);
        GUI.Label(new Rect(24, 92, 500, 22), "诀窍：把债借到阈值会触发“追债”，角色会倒放回更安全的位置", body);
    }
}
