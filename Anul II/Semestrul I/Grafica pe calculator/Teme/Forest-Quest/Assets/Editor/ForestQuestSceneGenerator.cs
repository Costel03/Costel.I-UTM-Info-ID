using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public static class ForestQuestSceneGenerator
{
    [MenuItem("Forest Quest/Generate Scenes")]
    public static void Generate()
    {
        EnsureFolders();
        EnsureTag("Player");

        Sprite sprite = CreateSquareSprite();
        GenerateMainMenu();
        GenerateLevel1(sprite);
        GenerateGameOver();

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Level1.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/GameOver.unity", true)
        };

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
        Debug.Log("Forest Quest: scenele au fost generate.");
    }

    private static void EnsureFolders()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            AssetDatabase.CreateFolder("Assets", "Scenes");
    }

    private static Sprite CreateSquareSprite()
    {
        string path = "Assets/SquareSprite.asset";
        Sprite existing = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (existing != null)
            return existing;

        Texture2D texture = new Texture2D(32, 32);
        Color[] pixels = new Color[32 * 32];
        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = Color.white;
        texture.SetPixels(pixels);
        texture.Apply();

        Sprite sprite = Sprite.Create(texture, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 32);
        AssetDatabase.CreateAsset(texture, "Assets/GeneratedWhiteTexture.asset");
        AssetDatabase.CreateAsset(sprite, path);
        return sprite;
    }

    private static void EnsureTag(string tag)
    {
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tags = tagManager.FindProperty("tags");
        for (int i = 0; i < tags.arraySize; i++)
        {
            if (tags.GetArrayElementAtIndex(i).stringValue == tag)
                return;
        }

        tags.InsertArrayElementAtIndex(tags.arraySize);
        tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
        tagManager.ApplyModifiedProperties();
    }

    private static GameObject CreateRect(string name, Sprite sprite, Vector3 position, Vector2 scale, Color color)
    {
        GameObject item = new GameObject(name);
        item.transform.position = position;
        item.transform.localScale = new Vector3(scale.x, scale.y, 1f);

        SpriteRenderer renderer = item.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = color;
        renderer.sortingOrder = 2;
        return item;
    }

    private static void AddBox(GameObject item, bool trigger = false)
    {
        BoxCollider2D collider = item.AddComponent<BoxCollider2D>();
        collider.isTrigger = trigger;
    }

    private static void GenerateMainMenu()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        CreateCanvas("MainMenuCanvas");

        GameObject title = CreateText("Forest Quest", new Vector2(0, 140), 52);
        title.GetComponent<Text>().alignment = TextAnchor.MiddleCenter;

        CreateButton("Start Joc", new Vector2(0, 20), () => { });
        Button startButton = GameObject.Find("Start Joc").GetComponent<Button>();
        MenuController menu = new GameObject("MenuController").AddComponent<MenuController>();
        startButton.onClick.AddListener(menu.StartGame);

        CreateButton("Iesire", new Vector2(0, -60), () => { });
        Button quitButton = GameObject.Find("Iesire").GetComponent<Button>();
        quitButton.onClick.AddListener(menu.QuitGame);

        AddEventSystem();
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/MainMenu.unity");
    }

    private static void GenerateLevel1(Sprite sprite)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Camera camera = new GameObject("Main Camera").AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 6f;
        camera.transform.position = new Vector3(0f, 2f, -10f);
        camera.tag = "MainCamera";

        GameObject gameManagerObject = new GameObject("GameManager");
        gameManagerObject.AddComponent<GameManager>();

        GameObject ground = CreateRect("Ground", sprite, new Vector3(0f, -4f, 0f), new Vector2(22f, 1f), new Color(0.25f, 0.55f, 0.25f));
        AddBox(ground);

        GameObject platform1 = CreateRect("Platform1", sprite, new Vector3(-3f, -1f, 0f), new Vector2(4f, 0.5f), new Color(0.45f, 0.32f, 0.18f));
        AddBox(platform1);

        GameObject platform2 = CreateRect("Platform2", sprite, new Vector3(3f, 0.5f, 0f), new Vector2(4f, 0.5f), new Color(0.45f, 0.32f, 0.18f));
        AddBox(platform2);

        GameObject movingPlatform = CreateRect("MovingPlatform", sprite, new Vector3(8f, -1f, 0f), new Vector2(3f, 0.5f), new Color(0.65f, 0.45f, 0.25f));
        AddBox(movingPlatform);
        MovingPlatform movement = movingPlatform.AddComponent<MovingPlatform>();
        SerializedObject movementObject = new SerializedObject(movement);
        movementObject.FindProperty("movement").vector3Value = new Vector3(-4f, 0f, 0f);
        movementObject.ApplyModifiedProperties();

        GameObject player = CreateRect("Player", sprite, new Vector3(-8f, -2.5f, 0f), new Vector2(0.8f, 1.1f), new Color(0.18f, 0.48f, 1f));
        player.tag = "Player";
        Rigidbody2D playerBody = player.AddComponent<Rigidbody2D>();
        playerBody.gravityScale = 3f;
        playerBody.freezeRotation = true;
        CapsuleCollider2D playerCollider = player.AddComponent<CapsuleCollider2D>();
        playerCollider.size = new Vector2(0.75f, 1f);
        player.AddComponent<PlayerController2D>();

        camera.gameObject.AddComponent<CameraFollow>().GetComponent<CameraFollow>();

        CreateCoin(sprite, new Vector3(-3f, 0f, 0f));
        CreateCoin(sprite, new Vector3(3f, 1.5f, 0f));
        CreateCoin(sprite, new Vector3(8f, 0f, 0f));
        CreateCoin(sprite, new Vector3(11f, -2f, 0f));

        CreateEnemy(sprite, new Vector3(1f, -3f, 0f));
        CreateEnemy(sprite, new Vector3(7f, -3f, 0f));

        GameObject checkpoint = CreateRect("Checkpoint", sprite, new Vector3(5f, -2.5f, 0f), new Vector2(0.5f, 1.5f), Color.yellow);
        BoxCollider2D checkpointCollider = checkpoint.AddComponent<BoxCollider2D>();
        checkpointCollider.isTrigger = true;
        checkpoint.AddComponent<Checkpoint>();

        GameObject goal = CreateRect("Finish", sprite, new Vector3(13f, -2.5f, 0f), new Vector2(1f, 2f), new Color(0.2f, 0.9f, 0.35f));
        goal.AddComponent<Goal>();
        BoxCollider2D goalCollider = goal.GetComponent<BoxCollider2D>();
        goalCollider.isTrigger = true;

        GameObject hazard = CreateRect("Hazard", sprite, new Vector3(12f, -3.7f, 0f), new Vector2(2f, 0.5f), Color.red);
        BoxCollider2D hazardCollider = hazard.AddComponent<BoxCollider2D>();
        hazardCollider.isTrigger = true;
        hazard.AddComponent<Hazard>();

        CreateLevelUI();
        AddEventSystem();
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Level1.unity");
    }

    private static void CreateCoin(Sprite sprite, Vector3 position)
    {
        GameObject coin = CreateRect("Coin", sprite, position, new Vector2(0.55f, 0.55f), new Color(1f, 0.82f, 0.2f));
        CircleCollider2D collider = coin.AddComponent<CircleCollider2D>();
        collider.isTrigger = true;
        coin.AddComponent<Coin>();
    }

    private static void CreateEnemy(Sprite sprite, Vector3 position)
    {
        GameObject enemy = CreateRect("Enemy", sprite, position, new Vector2(1f, 0.8f), new Color(0.75f, 0.15f, 0.15f));
        enemy.tag = "Enemy";
        Rigidbody2D body = enemy.AddComponent<Rigidbody2D>();
        body.gravityScale = 2f;
        body.freezeRotation = true;
        enemy.AddComponent<BoxCollider2D>();
        EnemyPatrol patrol = enemy.AddComponent<EnemyPatrol>();

        SerializedObject patrolObject = new SerializedObject(patrol);
        patrolObject.FindProperty("leftLimit").floatValue = -1.5f;
        patrolObject.FindProperty("rightLimit").floatValue = 1.5f;
        patrolObject.ApplyModifiedProperties();
    }

    private static void CreateCanvas(string name)
    {
        GameObject canvasObject = new GameObject(name);
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObject.AddComponent<CanvasScaler>();
        canvasObject.AddComponent<GraphicRaycaster>();
    }

    private static GameObject CreateText(string text, Vector2 position, int fontSize)
    {
        GameObject textObject = new GameObject(text);
        Canvas canvas = Object.FindAnyObjectByType<Canvas>();
        textObject.transform.SetParent(canvas.transform, false);

        RectTransform rect = textObject.AddComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(600, 90);

        Text uiText = textObject.AddComponent<Text>();
        uiText.text = text;
        uiText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        uiText.fontSize = fontSize;
        uiText.color = Color.white;
        uiText.alignment = TextAnchor.MiddleCenter;
        return textObject;
    }

    private static void CreateButton(string text, Vector2 position, System.Action callback)
    {
        GameObject buttonObject = new GameObject(text);
        Canvas canvas = Object.FindAnyObjectByType<Canvas>();
        buttonObject.transform.SetParent(canvas.transform, false);

        RectTransform rect = buttonObject.AddComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(220, 55);

        Image image = buttonObject.AddComponent<Image>();
        image.color = new Color(0.12f, 0.42f, 0.18f);
        Button button = buttonObject.AddComponent<Button>();

        GameObject label = new GameObject("Label");
        label.transform.SetParent(buttonObject.transform, false);
        RectTransform labelRect = label.AddComponent<RectTransform>();
        labelRect.sizeDelta = new Vector2(220, 55);
        Text uiText = label.AddComponent<Text>();
        uiText.text = text;
        uiText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        uiText.fontSize = 24;
        uiText.color = Color.white;
        uiText.alignment = TextAnchor.MiddleCenter;
    }

    private static void CreateLevelUI()
    {
        CreateCanvas("GameCanvas");
        GameObject coinText = CreateText("Monede: 0", new Vector2(-430, 280), 28);
        GameObject livesText = CreateText("Vieti: 3", new Vector2(430, 280), 28);

        coinText.GetComponent<RectTransform>().anchorMin = new Vector2(0.5f, 0.5f);
        coinText.GetComponent<RectTransform>().anchorMax = new Vector2(0.5f, 0.5f);
        livesText.GetComponent<RectTransform>().anchorMin = new Vector2(0.5f, 0.5f);
        livesText.GetComponent<RectTransform>().anchorMax = new Vector2(0.5f, 0.5f);

        UIManager uiManager = new GameObject("UIManager").AddComponent<UIManager>();
        SerializedObject uiObject = new SerializedObject(uiManager);
        uiObject.FindProperty("coinText").objectReferenceValue = coinText.GetComponent<Text>();
        uiObject.FindProperty("livesText").objectReferenceValue = livesText.GetComponent<Text>();
        uiObject.ApplyModifiedProperties();
    }

    private static void GenerateGameOver()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        CreateCanvas("GameOverCanvas");

        GameObject title = CreateText("Nivel incheiat", new Vector2(0, 150), 52);
        title.GetComponent<Text>().alignment = TextAnchor.MiddleCenter;

        GameObject score = CreateText("Monede: " + PlayerPrefs.GetInt("ForestQuestCoins", 0), new Vector2(0, 70), 30);
        GameObject best = CreateText("Record: " + PlayerPrefs.GetInt("ForestQuestBest", 0), new Vector2(0, 20), 30);

        CreateButton("Meniu principal", new Vector2(0, -70), () => { });
        CreateButton("Joaca din nou", new Vector2(0, -140), () => { });

        Button menuButton = GameObject.Find("Meniu principal").GetComponent<Button>();
        Button retryButton = GameObject.Find("Joaca din nou").GetComponent<Button>();
        MenuController menu = new GameObject("MenuController").AddComponent<MenuController>();
        menuButton.onClick.AddListener(menu.BackToMenu);
        retryButton.onClick.AddListener(menu.StartGame);

        AddEventSystem();
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/GameOver.unity");
    }

    private static void AddEventSystem()
    {
        if (Object.FindAnyObjectByType<EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }
    }
}
