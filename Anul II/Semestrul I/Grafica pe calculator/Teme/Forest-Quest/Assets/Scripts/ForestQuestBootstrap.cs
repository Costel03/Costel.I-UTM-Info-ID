using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ForestQuestBootstrap : MonoBehaviour
{
    private static ForestQuestBootstrap instance;
    private static Sprite squareSprite;
    private static Sprite circleSprite;
    private static Sprite coinSprite;
    private GameObject menuRoot;
    private GameObject levelRoot;
    private GameObject gameOverRoot;
    private int enemyCount;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Initialize()
    {
        if (FindAnyObjectByType<ForestQuestBootstrap>() != null)
            return;

        GameObject bootstrap = new GameObject("Forest Quest Bootstrap");
        instance = bootstrap.AddComponent<ForestQuestBootstrap>();
        instance.BuildMenu();
    }

    public static void StartGame()
    {
        if (instance != null)
            instance.BuildLevel();
    }

    public static void ShowMenu()
    {
        if (instance != null)
            instance.BuildMenu();
    }

    public static void ShowGameOver(int coins)
    {
        if (instance != null)
            instance.BuildGameOver(coins);
    }

    private void EnsureEventSystem()
    {
        if (FindAnyObjectByType<EventSystem>() == null)
        {
            GameObject events = new GameObject("EventSystem");
            events.AddComponent<EventSystem>();
            events.AddComponent<StandaloneInputModule>();
        }
    }

    private Sprite GetSprite()
    {
        if (squareSprite != null)
            return squareSprite;

        Texture2D texture = new Texture2D(32, 32);
        Color[] pixels = new Color[32 * 32];
        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = Color.white;
        texture.SetPixels(pixels);
        texture.Apply();
        squareSprite = Sprite.Create(texture, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 32);
        return squareSprite;
    }

    private Sprite GetCircleSprite()
    {
        if (circleSprite != null)
            return circleSprite;

        Texture2D texture = new Texture2D(64, 64);
        Color[] pixels = new Color[64 * 64];
        Vector2 center = new Vector2(31.5f, 31.5f);
        for (int y = 0; y < 64; y++)
        {
            for (int x = 0; x < 64; x++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), center);
                pixels[y * 64 + x] = distance <= 29f ? Color.white : new Color(1f, 1f, 1f, 0f);
            }
        }
        texture.SetPixels(pixels);
        texture.Apply();
        circleSprite = Sprite.Create(texture, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f), 64);
        return circleSprite;
    }

    private Sprite GetCoinSprite()
    {
        if (coinSprite != null)
            return coinSprite;

        const int size = 64;
        Texture2D texture = new Texture2D(size, size);
        Color[] pixels = new Color[size * size];
        Vector2 center = new Vector2(31.5f, 31.5f);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), center);
                Color pixel = new Color(0f, 0f, 0f, 0f);
                if (distance <= 30f)
                    pixel = new Color(0.62f, 0.32f, 0.04f, 1f);
                if (distance <= 25f)
                    pixel = new Color(1f, 0.72f, 0.08f, 1f);
                if (distance <= 20f)
                    pixel = new Color(1f, 0.84f, 0.23f, 1f);
                if (Mathf.Abs(x - 24) <= 2 && y >= 20 && y <= 43)
                    pixel = new Color(1f, 0.96f, 0.63f, 1f);
                pixels[y * size + x] = pixel;
            }
        }

        texture.SetPixels(pixels);
        texture.Apply();
        coinSprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        return coinSprite;
    }

    private void ClearDynamicObjects()
    {
        if (menuRoot != null)
            Destroy(menuRoot);
        if (levelRoot != null)
            Destroy(levelRoot);
        if (gameOverRoot != null)
            Destroy(gameOverRoot);
    }

    private Canvas CreateCanvas(string name)
    {
        EnsureEventSystem();
        GameObject canvasObject = new GameObject(name);
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObject.AddComponent<CanvasScaler>();
        canvasObject.AddComponent<GraphicRaycaster>();
        return canvas;
    }

    private Text CreateText(Canvas canvas, string text, Vector2 position, int size, int width = 600)
    {
        GameObject textObject = new GameObject(text);
        textObject.transform.SetParent(canvas.transform, false);
        RectTransform rect = textObject.AddComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(width, 80);
        Text label = textObject.AddComponent<Text>();
        label.text = text;
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.fontSize = size;
        label.color = Color.white;
        label.alignment = TextAnchor.MiddleCenter;
        return label;
    }

    private Button CreateButton(Canvas canvas, string text, Vector2 position)
    {
        GameObject buttonObject = new GameObject(text);
        buttonObject.transform.SetParent(canvas.transform, false);
        RectTransform rect = buttonObject.AddComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(220, 55);
        Image image = buttonObject.AddComponent<Image>();
        image.color = new Color(0.12f, 0.42f, 0.18f);
        Button button = buttonObject.AddComponent<Button>();
        GameObject labelObject = new GameObject("Label");
        labelObject.transform.SetParent(buttonObject.transform, false);
        RectTransform labelRect = labelObject.AddComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;
        Text label = labelObject.AddComponent<Text>();
        label.text = text;
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.fontSize = 24;
        label.color = Color.white;
        label.alignment = TextAnchor.MiddleCenter;
        return button;
    }

    private void BuildMenu()
    {
        ClearDynamicObjects();
        menuRoot = new GameObject("Main Menu");
        Canvas canvas = CreateCanvas("Menu Canvas");
        canvas.transform.SetParent(menuRoot.transform, false);
        Image background = canvas.gameObject.AddComponent<Image>();
        background.raycastTarget = false;
        background.color = new Color(0.055f, 0.15f, 0.12f, 0.96f);
        Text title = CreateText(canvas, "FOREST QUEST", new Vector2(0, 150), 58);
        title.color = new Color(1f, 0.9f, 0.57f);
        Text subtitle = CreateText(canvas, "O aventura printre copaci", new Vector2(0, 95), 24);
        subtitle.color = new Color(0.8f, 0.92f, 0.79f);
        Button start = CreateButton(canvas, "Joaca", new Vector2(0, 0));
        start.onClick.AddListener(StartGame);
        Button quit = CreateButton(canvas, "Iesire", new Vector2(0, -72));
        quit.onClick.AddListener(Application.Quit);
    }

    private void BuildGameOver(int coins)
    {
        ClearDynamicObjects();
        gameOverRoot = new GameObject("Game Over");
        Canvas canvas = CreateCanvas("Game Over Canvas");
        canvas.transform.SetParent(gameOverRoot.transform, false);
        CreateText(canvas, "Nivel incheiat", new Vector2(0, 150), 52);
        CreateText(canvas, "Monede: " + coins, new Vector2(0, 70), 30);
        CreateText(canvas, "Record: " + PlayerPrefs.GetInt("ForestQuestBest", 0), new Vector2(0, 20), 30);
        Button again = CreateButton(canvas, "Joaca din nou", new Vector2(0, -70));
        again.onClick.AddListener(StartGame);
        Button menu = CreateButton(canvas, "Meniu principal", new Vector2(0, -140));
        menu.onClick.AddListener(ShowMenu);
    }

    private GameObject CreateRect(string name, Vector3 position, Vector2 scale, Color color)
    {
        GameObject item = new GameObject(name);
        item.transform.position = position;
        item.transform.localScale = new Vector3(scale.x, scale.y, 1f);
        SpriteRenderer renderer = item.AddComponent<SpriteRenderer>();
        renderer.sprite = GetSprite();
        renderer.color = color;
        renderer.sortingOrder = 2;
        item.transform.SetParent(levelRoot.transform);
        return item;
    }

    private GameObject CreateDecoration(string name, Vector3 position, Vector2 scale, Color color)
    {
        GameObject item = CreateRect(name, position, scale, color);
        foreach (Collider2D collider in item.GetComponents<Collider2D>())
            Destroy(collider);
        return item;
    }

    private GameObject CreateOvalDecoration(string name, Vector3 position, Vector2 scale, Color color, int order = 0)
    {
        GameObject item = CreateDecoration(name, position, scale, color);
        SpriteRenderer renderer = item.GetComponent<SpriteRenderer>();
        renderer.sprite = GetCircleSprite();
        renderer.sortingOrder = order;
        return item;
    }

    private GameObject CreatePlatform(string name, Vector3 position, Vector2 size)
    {
        GameObject platform = CreateRect(name, position, size, new Color(0.42f, 0.27f, 0.14f));
        platform.AddComponent<BoxCollider2D>();
        CreateDecoration(name + " grass top", position + new Vector3(0f, size.y * 0.45f, 0f),
            new Vector2(size.x, 0.12f), new Color(0.35f, 0.68f, 0.25f));

        float rockSpacing = Mathf.Max(0.5f, size.x / 5f);
        for (float x = -size.x * 0.4f; x <= size.x * 0.4f; x += rockSpacing)
        {
            CreateOvalDecoration(name + " stone", position + new Vector3(x, -size.y * 0.12f, -0.02f),
                new Vector2(0.22f, 0.12f), new Color(0.57f, 0.4f, 0.24f), 3);
        }

        return platform;
    }

    private GameObject CreateCharacterPart(Transform character, string name, Vector2 localPosition, Vector2 scale, Color color, bool round = false, int order = 6)
    {
        GameObject part = new GameObject(name);
        part.transform.SetParent(character, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = new Vector3(scale.x, scale.y, 1f);
        SpriteRenderer renderer = part.AddComponent<SpriteRenderer>();
        renderer.sprite = round ? GetCircleSprite() : GetSprite();
        renderer.color = color;
        renderer.sortingOrder = order;
        return part;
    }

    private void CreatePlayerVisual(GameObject player)
    {
        SpriteRenderer placeholder = player.GetComponent<SpriteRenderer>();
        placeholder.enabled = false;

        GameObject visual = new GameObject("Character Art");
        visual.transform.SetParent(player.transform, false);
        PlayerController2D controller = player.GetComponent<PlayerController2D>();
        controller.SetVisual(visual.transform);

        CreateCharacterPart(visual.transform, "Left leg", new Vector2(-0.15f, -0.34f), new Vector2(0.16f, 0.38f), new Color(0.18f, 0.28f, 0.55f));
        CreateCharacterPart(visual.transform, "Right leg", new Vector2(0.15f, -0.34f), new Vector2(0.16f, 0.38f), new Color(0.18f, 0.28f, 0.55f));
        CreateCharacterPart(visual.transform, "Left boot", new Vector2(-0.19f, -0.53f), new Vector2(0.27f, 0.13f), new Color(0.28f, 0.16f, 0.08f));
        CreateCharacterPart(visual.transform, "Right boot", new Vector2(0.19f, -0.53f), new Vector2(0.27f, 0.13f), new Color(0.28f, 0.16f, 0.08f));
        CreateCharacterPart(visual.transform, "Body", new Vector2(0f, -0.02f), new Vector2(0.48f, 0.5f), new Color(0.16f, 0.43f, 0.86f), true);
        CreateCharacterPart(visual.transform, "Scarf", new Vector2(0f, 0.15f), new Vector2(0.44f, 0.12f), new Color(0.9f, 0.2f, 0.16f));
        CreateCharacterPart(visual.transform, "Left arm", new Vector2(-0.31f, 0f), new Vector2(0.15f, 0.36f), new Color(0.95f, 0.68f, 0.43f), true);
        CreateCharacterPart(visual.transform, "Right arm", new Vector2(0.31f, 0f), new Vector2(0.15f, 0.36f), new Color(0.95f, 0.68f, 0.43f), true);
        CreateCharacterPart(visual.transform, "Head", new Vector2(0f, 0.36f), new Vector2(0.43f, 0.43f), new Color(1f, 0.76f, 0.52f), true, 7);
        CreateCharacterPart(visual.transform, "Hair", new Vector2(0f, 0.53f), new Vector2(0.44f, 0.17f), new Color(0.24f, 0.12f, 0.06f), true, 8);
        CreateCharacterPart(visual.transform, "Left eye", new Vector2(-0.09f, 0.38f), new Vector2(0.045f, 0.07f), Color.black, true, 9);
        CreateCharacterPart(visual.transform, "Right eye", new Vector2(0.09f, 0.38f), new Vector2(0.045f, 0.07f), Color.black, true, 9);
    }

    private Transform CreateBeetlePart(Transform parent, string name, Vector2 localPosition, Vector2 scale, Color color, int order = 6, bool oval = true)
    {
        GameObject part = new GameObject(name);
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = new Vector3(scale.x, scale.y, 1f);
        SpriteRenderer renderer = part.AddComponent<SpriteRenderer>();
        renderer.sprite = oval ? GetCircleSprite() : GetSprite();
        renderer.color = color;
        renderer.sortingOrder = order;
        return part.transform;
    }

    private void CreateBeetleVisual(GameObject enemy)
    {
        Color[] shellColors =
        {
            new Color(0.72f, 0.2f, 0.13f),
            new Color(0.2f, 0.38f, 0.72f),
            new Color(0.72f, 0.48f, 0.12f),
            new Color(0.47f, 0.23f, 0.65f),
            new Color(0.18f, 0.52f, 0.35f),
            new Color(0.75f, 0.28f, 0.42f)
        };
        Color shellColor = shellColors[enemyCount % shellColors.Length];
        enemyCount++;

        SpriteRenderer placeholder = enemy.GetComponent<SpriteRenderer>();
        placeholder.enabled = false;
        GameObject artObject = new GameObject("Beetle Art");
        artObject.transform.SetParent(enemy.transform, false);
        Transform art = artObject.transform;

        Color legColor = new Color(0.14f, 0.13f, 0.12f);
        Transform[] legs = new Transform[6];
        for (int i = 0; i < legs.Length; i++)
        {
            float side = i % 2 == 0 ? -1f : 1f;
            float x = side * (0.18f + (i / 2) * 0.15f);
            float y = i < 2 ? -0.15f : (i < 4 ? -0.27f : -0.16f);
            legs[i] = CreateBeetlePart(art, "Leg " + i, new Vector2(x, y), new Vector2(0.36f, 0.065f), legColor, 4, false);
            legs[i].localRotation = Quaternion.Euler(0f, 0f, side * (i < 2 ? 28f : (i < 4 ? 0f : -28f)));
        }

        CreateBeetlePart(art, "Underside", new Vector2(0f, -0.11f), new Vector2(0.88f, 0.4f), new Color(0.19f, 0.15f, 0.12f), 5);
        CreateBeetlePart(art, "Shell", new Vector2(0f, 0.035f), new Vector2(0.95f, 0.57f), shellColor, 7);
        CreateBeetlePart(art, "Shell shine", new Vector2(-0.15f, 0.15f), new Vector2(0.42f, 0.16f), new Color(1f, 1f, 1f, 0.32f), 8);
        CreateBeetlePart(art, "Shell seam", new Vector2(0f, 0.08f), new Vector2(0.035f, 0.34f), new Color(0.18f, 0.14f, 0.12f), 8, false);
        CreateBeetlePart(art, "Shell spot left", new Vector2(-0.22f, -0.01f), new Vector2(0.12f, 0.12f), new Color(1f, 0.82f, 0.46f, 0.85f), 9);
        CreateBeetlePart(art, "Shell spot right", new Vector2(0.2f, 0.08f), new Vector2(0.09f, 0.09f), new Color(1f, 0.82f, 0.46f, 0.85f), 9);
        CreateBeetlePart(art, "Head", new Vector2(0.48f, -0.06f), new Vector2(0.35f, 0.32f), new Color(0.2f, 0.16f, 0.13f), 8);
        CreateBeetlePart(art, "Eye left", new Vector2(0.56f, 0.02f), new Vector2(0.1f, 0.1f), Color.white, 9);
        CreateBeetlePart(art, "Eye right", new Vector2(0.56f, -0.1f), new Vector2(0.1f, 0.1f), Color.white, 9);
        CreateBeetlePart(art, "Pupil left", new Vector2(0.59f, 0.02f), new Vector2(0.045f, 0.06f), Color.black, 10);
        CreateBeetlePart(art, "Pupil right", new Vector2(0.59f, -0.1f), new Vector2(0.045f, 0.06f), Color.black, 10);
        Transform antennaLeft = CreateBeetlePart(art, "Antenna left", new Vector2(0.48f, 0.14f), new Vector2(0.24f, 0.045f), legColor, 7, false);
        antennaLeft.localRotation = Quaternion.Euler(0f, 0f, 35f);
        Transform antennaRight = CreateBeetlePart(art, "Antenna right", new Vector2(0.58f, 0.13f), new Vector2(0.22f, 0.045f), legColor, 7, false);
        antennaRight.localRotation = Quaternion.Euler(0f, 0f, 65f);

        enemy.AddComponent<EnemyVisual>().SetLegs(legs);
    }

    private void CreateCloud(Vector3 position, float scale)
    {
        Color cloud = new Color(1f, 1f, 1f, 0.95f);
        CreateOvalDecoration("Cloud puff", position, new Vector2(1.7f * scale, 0.8f * scale), cloud, -2);
        CreateOvalDecoration("Cloud puff", position + new Vector3(-0.65f * scale, -0.12f * scale, 0),
            new Vector2(1.05f * scale, 1.05f * scale), cloud, -2);
        CreateOvalDecoration("Cloud puff", position + new Vector3(0.65f * scale, -0.12f * scale, 0),
            new Vector2(1.05f * scale, 1.05f * scale), cloud, -2);
    }

    private void CreateTree(Vector3 position, float scale = 1f)
    {
        CreateDecoration("Tree trunk", position, new Vector2(0.55f * scale, 2.2f * scale), new Color(0.38f, 0.25f, 0.12f));
        CreateOvalDecoration("Tree crown", position + new Vector3(0, 1.35f * scale, 0),
            new Vector2(2.1f * scale, 1.7f * scale), new Color(0.13f, 0.39f, 0.19f), 1);
        CreateOvalDecoration("Tree crown highlight", position + new Vector3(-0.35f * scale, 1.65f * scale, -0.02f),
            new Vector2(1f * scale, 0.9f * scale), new Color(0.32f, 0.59f, 0.25f), 2);
        CreateOvalDecoration("Tree crown light", position + new Vector3(0.48f * scale, 1.22f * scale, -0.03f),
            new Vector2(0.85f * scale, 0.78f * scale), new Color(0.2f, 0.49f, 0.22f), 3);
    }

    private void CreateBush(Vector3 position, float scale)
    {
        Color dark = new Color(0.16f, 0.42f, 0.2f);
        Color light = new Color(0.3f, 0.58f, 0.25f);
        CreateOvalDecoration("Bush", position, new Vector2(1.15f * scale, 0.65f * scale), dark, 4);
        CreateOvalDecoration("Bush leaf", position + new Vector3(-0.3f * scale, 0.12f * scale, -0.02f),
            new Vector2(0.65f * scale, 0.55f * scale), light, 5);
        CreateOvalDecoration("Bush leaf", position + new Vector3(0.3f * scale, 0.14f * scale, -0.03f),
            new Vector2(0.62f * scale, 0.52f * scale), light, 5);
    }

    private void BuildLevel()
    {
        ClearDynamicObjects();
        levelRoot = new GameObject("Level 1");

        Camera camera = new GameObject("Main Camera").AddComponent<Camera>();
        camera.transform.SetParent(levelRoot.transform);
        camera.orthographic = true;
        camera.orthographicSize = 6f;
        camera.transform.position = new Vector3(0, 2, -10);
        camera.backgroundColor = new Color(0.55f, 0.82f, 0.95f);
        camera.tag = "MainCamera";
        camera.gameObject.AddComponent<CameraFollow>();

        levelRoot.AddComponent<GameManager>();

        GameObject ground = CreateRect("Ground", new Vector3(14, -4, 0), new Vector2(56, 1), new Color(0.27f, 0.4f, 0.2f));
        ground.AddComponent<BoxCollider2D>();
        CreateDecoration("Grass line", new Vector3(14, -3.48f, 0), new Vector2(56, 0.12f), new Color(0.49f, 0.76f, 0.3f));

        CreateCloud(new Vector3(-8, 4.2f, 0), 1.2f);
        CreateCloud(new Vector3(5, 4.8f, 0), 1.5f);
        CreateCloud(new Vector3(16, 4.1f, 0), 1.1f);
        CreateCloud(new Vector3(27, 4.6f, 0), 1.3f);
        CreateCloud(new Vector3(39, 4.2f, 0), 1.4f);
        CreateOvalDecoration("Distant hill", new Vector3(-8, -2.25f, 0), new Vector2(16, 4.3f), new Color(0.43f, 0.69f, 0.53f), -3);
        CreateOvalDecoration("Distant hill", new Vector3(8, -2.4f, 0), new Vector2(19, 4.8f), new Color(0.36f, 0.63f, 0.48f), -3);
        CreateOvalDecoration("Distant hill", new Vector3(27, -2.35f, 0), new Vector2(19, 4.5f), new Color(0.43f, 0.69f, 0.53f), -3);
        CreateOvalDecoration("Distant hill", new Vector3(42, -2.5f, 0), new Vector2(14, 4.7f), new Color(0.36f, 0.63f, 0.48f), -3);
        CreateTree(new Vector3(-10, -2.5f, 0), 0.75f);
        CreateTree(new Vector3(-5, -2.5f, 0), 0.9f);
        CreateTree(new Vector3(6, -2.5f, 0), 0.85f);
        CreateTree(new Vector3(14, -2.5f, 0), 0.95f);
        CreateTree(new Vector3(21, -2.5f, 0), 0.8f);
        CreateTree(new Vector3(29, -2.5f, 0), 0.9f);
        CreateTree(new Vector3(37, -2.5f, 0), 0.8f);
        CreateBush(new Vector3(-7f, -3.1f, 0f), 0.8f);
        CreateBush(new Vector3(4f, -3.15f, 0f), 0.65f);
        CreateBush(new Vector3(16f, -3.1f, 0f), 0.75f);
        CreateBush(new Vector3(31f, -3.1f, 0f), 0.7f);
        CreateBush(new Vector3(39f, -3.1f, 0f), 0.8f);

        CreatePlatform("Platform 1", new Vector3(-3, -1, 0), new Vector2(4, 0.5f));
        CreatePlatform("Platform 2", new Vector3(3, 0.5f, 0), new Vector2(4, 0.5f));
        CreatePlatform("Platform 3", new Vector3(8, -1.2f, 0), new Vector2(3.5f, 0.5f));
        CreatePlatform("Platform 4", new Vector3(13, 1f, 0), new Vector2(4, 0.5f));
        CreatePlatform("Platform 5", new Vector3(18, -0.5f, 0), new Vector2(3.5f, 0.5f));
        CreatePlatform("Platform 6", new Vector3(22.5f, 1.2f, 0), new Vector2(4, 0.5f));
        CreatePlatform("Platform 7", new Vector3(28, -0.4f, 0), new Vector2(4, 0.5f));
        CreatePlatform("Platform 8", new Vector3(33, 1f, 0), new Vector2(4, 0.5f));
        CreatePlatform("Platform 9", new Vector3(38, -0.3f, 0), new Vector2(4, 0.5f));

        GameObject player = CreateRect("Player", new Vector3(-13, -2.5f, 0), new Vector2(0.8f, 1.1f), new Color(0.18f, 0.48f, 1f));
        player.tag = "Player";
        player.GetComponent<SpriteRenderer>().sprite = GetCircleSprite();
        player.GetComponent<SpriteRenderer>().sortingOrder = 5;
        Rigidbody2D body = player.AddComponent<Rigidbody2D>();
        body.gravityScale = 3f;
        body.freezeRotation = true;
        CapsuleCollider2D playerCollider = player.AddComponent<CapsuleCollider2D>();
        playerCollider.size = new Vector2(0.75f, 1f);
        player.AddComponent<PlayerController2D>();
        CreatePlayerVisual(player);

        CreateCoin(new Vector3(-3, 0, 0));
        CreateCoin(new Vector3(3, 1.5f, 0));
        CreateCoin(new Vector3(8, 0, 0));
        CreateCoin(new Vector3(13, 2f, 0));
        CreateCoin(new Vector3(18, 0.5f, 0));
        CreateCoin(new Vector3(22.5f, 2.2f, 0));
        CreateCoin(new Vector3(28, 0.4f, 0));
        CreateCoin(new Vector3(33, 1.8f, 0));
        CreateCoin(new Vector3(38, 0.1f, 0));
        CreateEnemy(new Vector3(1, -3, 0));
        CreateEnemy(new Vector3(7, -3, 0));
        CreateEnemy(new Vector3(15, -3, 0));
        CreateEnemy(new Vector3(20, -3, 0));
        CreateEnemy(new Vector3(29, -3, 0));
        CreateEnemy(new Vector3(36, -3, 0));

        GameObject checkpoint = CreateRect("Checkpoint", new Vector3(27, -2.5f, 0), new Vector2(0.5f, 1.5f), Color.yellow);
        checkpoint.GetComponent<SpriteRenderer>().sprite = GetCircleSprite();
        checkpoint.GetComponent<SpriteRenderer>().sortingOrder = 3;
        BoxCollider2D checkpointCollider = checkpoint.AddComponent<BoxCollider2D>();
        checkpointCollider.isTrigger = true;
        checkpoint.AddComponent<Checkpoint>();

        GameObject goal = CreateRect("Finish", new Vector3(41, -2.5f, 0), new Vector2(1, 2), new Color(0.2f, 0.9f, 0.35f));
        CreateDecoration("Finish pole", new Vector3(41, -2.5f, 0), new Vector2(0.12f, 2.2f), new Color(0.55f, 0.35f, 0.12f));
        CreateDecoration("Finish flag", new Vector3(41.45f, -1.9f, 0), new Vector2(0.85f, 0.65f), new Color(0.95f, 0.25f, 0.25f));
        BoxCollider2D goalCollider = goal.AddComponent<BoxCollider2D>();
        goalCollider.isTrigger = true;
        goal.AddComponent<Goal>();

        GameObject hazard1 = CreateRect("Hazard 1", new Vector3(10, -3.7f, 0), new Vector2(2.5f, 0.5f), Color.red);
        BoxCollider2D hazard1Collider = hazard1.AddComponent<BoxCollider2D>();
        hazard1Collider.isTrigger = true;
        hazard1.AddComponent<Hazard>();

        GameObject hazard2 = CreateRect("Hazard 2", new Vector3(19.5f, -3.7f, 0), new Vector2(2.5f, 0.5f), Color.red);
        BoxCollider2D hazard2Collider = hazard2.AddComponent<BoxCollider2D>();
        hazard2Collider.isTrigger = true;
        hazard2.AddComponent<Hazard>();

        GameObject hazard3 = CreateRect("Hazard 3", new Vector3(34, -3.7f, 0), new Vector2(2.5f, 0.5f), Color.red);
        BoxCollider2D hazard3Collider = hazard3.AddComponent<BoxCollider2D>();
        hazard3Collider.isTrigger = true;
        hazard3.AddComponent<Hazard>();

        Canvas canvas = CreateCanvas("Game UI");
        canvas.transform.SetParent(levelRoot.transform, false);
        GameObject hudPanel = new GameObject("HUD panel");
        hudPanel.transform.SetParent(canvas.transform, false);
        RectTransform panelRect = hudPanel.AddComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 1f);
        panelRect.anchorMax = new Vector2(0.5f, 1f);
        panelRect.anchoredPosition = new Vector2(0f, -48f);
        panelRect.sizeDelta = new Vector2(900f, 72f);
        Image panelImage = hudPanel.AddComponent<Image>();
        panelImage.color = new Color(0.04f, 0.14f, 0.11f, 0.82f);
        Text coinText = CreateText(canvas, "Monede: 0", new Vector2(-430, 280), 28);
        Text livesText = CreateText(canvas, "Vieti: 3", new Vector2(430, 280), 28);
        coinText.color = new Color(1f, 0.86f, 0.35f);
        livesText.color = new Color(1f, 0.74f, 0.68f);
        CreateText(canvas, "A/D sau sageti: miscare       SPACE: sari", new Vector2(0, -330), 18, 800);
        UIManager ui = levelRoot.AddComponent<UIManager>();
        ui.SetTexts(coinText, livesText);

        levelRoot.AddComponent<MenuController>();
    }

    private void CreateCoin(Vector3 position)
    {
        GameObject coin = new GameObject("Gold Coin");
        coin.transform.position = position;
        coin.transform.SetParent(levelRoot.transform);
        CircleCollider2D collider = coin.AddComponent<CircleCollider2D>();
        collider.radius = 0.28f;
        collider.isTrigger = true;
        coin.AddComponent<Coin>();

        GameObject art = new GameObject("Coin Art");
        art.transform.SetParent(coin.transform, false);
        SpriteRenderer renderer = art.AddComponent<SpriteRenderer>();
        renderer.sprite = GetCoinSprite();
        renderer.sortingOrder = 5;
        art.AddComponent<CoinVisual>();
    }

    private void CreateEnemy(Vector3 position)
    {
        GameObject enemy = CreateRect("Enemy", position, new Vector2(1f, 0.8f), new Color(0.75f, 0.15f, 0.15f));
        Rigidbody2D body = enemy.AddComponent<Rigidbody2D>();
        body.gravityScale = 2f;
        body.freezeRotation = true;
        BoxCollider2D collider = enemy.AddComponent<BoxCollider2D>();
        collider.size = new Vector2(1f, 0.72f);
        CreateBeetleVisual(enemy);
        enemy.AddComponent<EnemyPatrol>();
    }
}
