using System.IO;
using ShihTzuFarm.CameraSystem;
using ShihTzuFarm.Core;
using ShihTzuFarm.Player;
using ShihTzuFarm.Resources;
using ShihTzuFarm.Shop;
using ShihTzuFarm.Upgrades;
using ShihTzuFarm.Zones;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class PrototypeSceneBuilder
{
    private const string PrefabFolder = "Assets/Prefabs";

    [MenuItem("Shih Tzu Farm/Build Prototype Scene")]
    public static void BuildScene()
    {
        ClearScene();
        Directory.CreateDirectory(PrefabFolder);

        Material grass = MakeMaterial("Grass", new Color(0.45f, 0.86f, 0.42f));
        Material path = MakeMaterial("Path", new Color(0.83f, 0.65f, 0.39f));
        Material red = MakeMaterial("Cozy Red", new Color(0.95f, 0.28f, 0.28f));
        Material cream = MakeMaterial("Cream", new Color(1f, 0.88f, 0.72f));
        Material brown = MakeMaterial("Brown", new Color(0.48f, 0.28f, 0.14f));
        Material white = MakeMaterial("Dog White", new Color(0.97f, 0.95f, 0.9f));
        Material black = MakeMaterial("Dog Black", new Color(0.1f, 0.09f, 0.08f));
        Material appleMat = MakeMaterial("Apple Red", new Color(1f, 0.2f, 0.16f));
        Material eggMat = MakeMaterial("Egg Cream", new Color(1f, 0.93f, 0.72f));
        Material milkMat = MakeMaterial("Milk Blue", new Color(0.55f, 0.8f, 1f));
        Material flowerMat = MakeMaterial("Flower Pink", new Color(1f, 0.45f, 0.8f));
        Material woodMat = MakeMaterial("Wood", new Color(0.5f, 0.3f, 0.16f));

        GameObject audio = new GameObject("Audio Source");
        audio.AddComponent<AudioSource>();

        GameObject managers = new GameObject("Game Managers");
        GameManager game = managers.AddComponent<GameManager>();
        InventoryManager inventory = managers.AddComponent<InventoryManager>();
        UpgradeManager upgrades = managers.AddComponent<UpgradeManager>();
        UIManager ui = managers.AddComponent<UIManager>();
        game.inventoryManager = inventory;
        game.upgradeManager = upgrades;
        game.uiManager = ui;
        ui.upgradeManager = upgrades;

        CreateGround(grass, path);
        GameObject dog = CreateDog(white, black, brown);
        upgrades.player = dog.GetComponent<PlayerController>();

        Camera camera = CreateCamera(dog.transform);
        camera.gameObject.AddComponent<AudioListener>();

        GameObject applePrefab = CreateCollectiblePrefab("Apple", PrimitiveType.Sphere, appleMat);
        GameObject eggPrefab = CreateCollectiblePrefab("Egg", PrimitiveType.Sphere, eggMat);
        GameObject milkPrefab = CreateCollectiblePrefab("Milk", PrimitiveType.Cube, milkMat);
        GameObject flowerPrefab = CreateCollectiblePrefab("Flower", PrimitiveType.Sphere, flowerMat);
        GameObject woodPrefab = CreateCollectiblePrefab("Wood", PrimitiveType.Cube, woodMat);

        CreateSpawners("Apple Garden", applePrefab, "Apple", new Vector3(-6f, 0.55f, 4f), 6, 3.5f, 4f);
        CreateSellZone(red, cream);
        ShopManager shop = CreateShop(red, cream);
        shop.upgradeManager = upgrades;

        CreateLockedArea("Chicken Area", 80, new Vector3(10f, 0f, 4f), eggPrefab, "Egg", eggMat);
        CreateLockedArea("Cow Area", 160, new Vector3(10f, 0f, -8f), milkPrefab, "Milk", milkMat);
        CreateLockedArea("Flower Field", 240, new Vector3(-12f, 0f, -8f), flowerPrefab, "Flower", flowerMat);
        CreateLockedArea("Forest Area", 320, new Vector3(-20f, 0f, 5f), woodPrefab, "Wood", woodMat);

        CreateFence(brown);
        CreateUI(ui, shop);

        Selection.activeGameObject = dog;
        EditorUtility.DisplayDialog("Prototype Built", "Shih Tzu Farm prototype scene is ready. Press Play!", "Cute!");
    }

    private static void ClearScene()
    {
        foreach (GameObject obj in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
        {
            Object.DestroyImmediate(obj);
        }
    }

    private static Material MakeMaterial(string name, Color color)
    {
        string folder = "Assets/Materials";
        Directory.CreateDirectory(folder);
        string path = $"{folder}/{name}.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(GetPrototypeShader());
            AssetDatabase.CreateAsset(mat, path);
        }
        else
        {
            mat.shader = GetPrototypeShader();
        }
        mat.color = color;
        return mat;
    }

    private static Shader GetPrototypeShader()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
        {
            shader = Shader.Find("Universal Render Pipeline/Simple Lit");
        }
        if (shader == null)
        {
            shader = Shader.Find("Standard");
        }
        return shader;
    }

    private static void SetMaterial(GameObject obj, Material material)
    {
        Renderer renderer = obj.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.sharedMaterial = material;
        }
    }

    private static void CreateGround(Material grass, Material path)
    {
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "Cozy Farm Ground";
        ground.transform.position = new Vector3(0f, -0.05f, 0f);
        ground.transform.localScale = new Vector3(42f, 0.1f, 30f);
        SetMaterial(ground, grass);

        GameObject road = GameObject.CreatePrimitive(PrimitiveType.Cube);
        road.name = "Soft Dirt Path";
        road.transform.position = new Vector3(0f, 0.01f, 0f);
        road.transform.localScale = new Vector3(4f, 0.06f, 28f);
        SetMaterial(road, path);
    }

    private static GameObject CreateDog(Material white, Material black, Material brown)
    {
        GameObject root = new GameObject("Cute Shih Tzu Player");
        root.tag = "Player";
        root.transform.position = new Vector3(0f, 0.65f, -5f);

        CharacterController controller = root.AddComponent<CharacterController>();
        controller.height = 1.2f;
        controller.radius = 0.45f;
        controller.center = new Vector3(0f, 0.55f, 0f);
        root.AddComponent<PlayerController>();

        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.name = "Fluffy Body";
        body.transform.SetParent(root.transform);
        body.transform.localPosition = new Vector3(0f, 0.55f, 0f);
        body.transform.localScale = new Vector3(0.8f, 0.65f, 0.8f);
        SetMaterial(body, white);
        Object.DestroyImmediate(body.GetComponent<Collider>());

        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        head.name = "Happy Face";
        head.transform.SetParent(root.transform);
        head.transform.localPosition = new Vector3(0f, 1.15f, 0.35f);
        head.transform.localScale = new Vector3(0.72f, 0.6f, 0.65f);
        SetMaterial(head, white);
        Object.DestroyImmediate(head.GetComponent<Collider>());

        CreateDogPart(root.transform, "Left Ear", PrimitiveType.Sphere, new Vector3(-0.42f, 1.08f, 0.32f), new Vector3(0.25f, 0.5f, 0.18f), brown);
        CreateDogPart(root.transform, "Right Ear", PrimitiveType.Sphere, new Vector3(0.42f, 1.08f, 0.32f), new Vector3(0.25f, 0.5f, 0.18f), brown);
        CreateDogPart(root.transform, "Left Eye", PrimitiveType.Sphere, new Vector3(-0.18f, 1.22f, 0.89f), new Vector3(0.08f, 0.08f, 0.08f), black);
        CreateDogPart(root.transform, "Right Eye", PrimitiveType.Sphere, new Vector3(0.18f, 1.22f, 0.89f), new Vector3(0.08f, 0.08f, 0.08f), black);
        CreateDogPart(root.transform, "Nose", PrimitiveType.Sphere, new Vector3(0f, 1.11f, 0.96f), new Vector3(0.1f, 0.07f, 0.06f), black);
        CreateDogPart(root.transform, "Wagging Tail", PrimitiveType.Capsule, new Vector3(0f, 0.78f, -0.55f), new Vector3(0.16f, 0.38f, 0.16f), white).transform.localRotation = Quaternion.Euler(55f, 0f, 0f);

        return root;
    }

    private static GameObject CreateDogPart(Transform parent, string name, PrimitiveType type, Vector3 localPosition, Vector3 scale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = name;
        part.transform.SetParent(parent);
        part.transform.localPosition = localPosition;
        part.transform.localScale = scale;
        SetMaterial(part, material);
        Object.DestroyImmediate(part.GetComponent<Collider>());
        return part;
    }

    private static Camera CreateCamera(Transform target)
    {
        GameObject cameraObject = new GameObject("Isometric Follow Camera");
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.transform.position = new Vector3(0f, 10f, -10f);
        camera.transform.rotation = Quaternion.Euler(50f, 0f, 0f);
        camera.fieldOfView = 45f;
        CameraFollow follow = cameraObject.AddComponent<CameraFollow>();
        follow.target = target;
        follow.offset = new Vector3(0f, 10f, -9f);
        return camera;
    }

    private static GameObject CreateCollectiblePrefab(string name, PrimitiveType type, Material material)
    {
        GameObject obj = GameObject.CreatePrimitive(type);
        obj.name = $"{name} Prefab";
        obj.transform.localScale = Vector3.one * 0.55f;
        SetMaterial(obj, material);
        Collider collider = obj.GetComponent<Collider>();
        collider.isTrigger = true;
        if (collider is SphereCollider sphere)
        {
            sphere.radius = 2.5f;
        }
        obj.AddComponent<CollectibleItem>().itemName = name;
        string path = $"{PrefabFolder}/{name}Collectible.prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(obj, path);
        Object.DestroyImmediate(obj);
        return prefab;
    }

    private static void CreateSpawners(string groupName, GameObject prefab, string itemName, Vector3 start, int count, float spacing, float respawn)
    {
        GameObject group = new GameObject(groupName);
        for (int i = 0; i < count; i++)
        {
            GameObject spawnerObject = new GameObject($"{itemName} Spawner {i + 1}");
            spawnerObject.transform.SetParent(group.transform);
            spawnerObject.transform.position = start + new Vector3((i % 3) * spacing, 0f, (i / 3) * spacing);
            ResourceSpawner spawner = spawnerObject.AddComponent<ResourceSpawner>();
            spawner.collectiblePrefab = prefab;
            spawner.itemName = itemName;
            spawner.amount = 1;
            spawner.respawnSeconds = respawn;
        }
    }

    private static void CreateSellZone(Material red, Material cream)
    {
        GameObject stall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        stall.name = "Market Sell Stall";
        stall.transform.position = new Vector3(0f, 0.55f, 7f);
        stall.transform.localScale = new Vector3(3f, 1f, 1.4f);
        SetMaterial(stall, cream);

        GameObject roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
        roof.name = "Red Market Roof";
        roof.transform.position = new Vector3(0f, 1.35f, 7f);
        roof.transform.localScale = new Vector3(3.4f, 0.25f, 1.7f);
        SetMaterial(roof, red);

        GameObject zone = new GameObject("Sell Zone Trigger");
        zone.transform.position = new Vector3(0f, 0.5f, 5.5f);
        BoxCollider trigger = zone.AddComponent<BoxCollider>();
        trigger.size = new Vector3(4f, 2f, 3f);
        trigger.isTrigger = true;
        zone.AddComponent<SellZone>();
    }

    private static ShopManager CreateShop(Material red, Material cream)
    {
        GameObject shop = GameObject.CreatePrimitive(PrimitiveType.Cube);
        shop.name = "Upgrade Shop";
        shop.transform.position = new Vector3(-6f, 0.6f, -5f);
        shop.transform.localScale = new Vector3(2.2f, 1.2f, 2.2f);
        SetMaterial(shop, cream);
        BoxCollider trigger = shop.GetComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(3.5f, 2f, 3.5f);
        ShopManager manager = shop.AddComponent<ShopManager>();

        GameObject sign = GameObject.CreatePrimitive(PrimitiveType.Cube);
        sign.name = "Shop Sign";
        sign.transform.position = new Vector3(-6f, 1.65f, -5f);
        sign.transform.localScale = new Vector3(2.4f, 0.25f, 0.18f);
        SetMaterial(sign, red);
        return manager;
    }

    private static void CreateLockedArea(string name, int cost, Vector3 position, GameObject prefab, string itemName, Material material)
    {
        GameObject area = new GameObject(name);
        area.transform.position = position;

        GameObject content = new GameObject($"{name} Content");
        content.transform.SetParent(area.transform);

        for (int i = 0; i < 5; i++)
        {
            GameObject spawnerObject = new GameObject($"{itemName} Spawner {i + 1}");
            spawnerObject.transform.SetParent(content.transform);
            spawnerObject.transform.position = position + new Vector3((i % 3) * 2f, 0.55f, (i / 3) * 2f);
            ResourceSpawner spawner = spawnerObject.AddComponent<ResourceSpawner>();
            spawner.collectiblePrefab = prefab;
            spawner.itemName = itemName;
            spawner.respawnSeconds = 4f;
        }

        GameObject gate = GameObject.CreatePrimitive(PrimitiveType.Cube);
        gate.name = $"{name} Locked Gate";
        gate.transform.position = position + new Vector3(-1.5f, 0.7f, -2.5f);
        gate.transform.localScale = new Vector3(4f, 1.4f, 0.3f);
        SetMaterial(gate, material);

        GameObject triggerObject = new GameObject($"{name} Unlock Trigger");
        triggerObject.transform.position = position + new Vector3(-1.5f, 0.5f, -4f);
        BoxCollider trigger = triggerObject.AddComponent<BoxCollider>();
        trigger.size = new Vector3(5f, 2f, 3f);
        trigger.isTrigger = true;
        UnlockArea unlock = triggerObject.AddComponent<UnlockArea>();
        unlock.areaName = name;
        unlock.unlockCost = cost;
        unlock.lockedVisual = gate;
        unlock.areaContent = content;
    }

    private static void CreateFence(Material brown)
    {
        for (int i = -9; i <= 9; i++)
        {
            CreatePost(new Vector3(i * 2f, 0.45f, 14f), brown);
            CreatePost(new Vector3(i * 2f, 0.45f, -14f), brown);
        }
        for (int i = -6; i <= 6; i++)
        {
            CreatePost(new Vector3(20f, 0.45f, i * 2f), brown);
            CreatePost(new Vector3(-20f, 0.45f, i * 2f), brown);
        }
    }

    private static void CreatePost(Vector3 position, Material material)
    {
        GameObject post = GameObject.CreatePrimitive(PrimitiveType.Cube);
        post.name = "Fence Post";
        post.transform.position = position;
        post.transform.localScale = new Vector3(0.2f, 0.9f, 0.2f);
        SetMaterial(post, material);
    }

    private static void CreateUI(UIManager ui, ShopManager shop)
    {
        GameObject canvasObject = new GameObject("Cute Farm HUD");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasObject.AddComponent<GraphicRaycaster>();

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        ui.coinText = CreateText(canvasObject.transform, "Coin Text", "Coins: 0", new Vector2(16f, -16f), font, 24);
        ui.inventoryText = CreateText(canvasObject.transform, "Inventory Text", "Backpack: 0/10", new Vector2(16f, -48f), font, 20);
        ui.goodsText = CreateText(canvasObject.transform, "Goods Text", "Goods: none", new Vector2(16f, -82f), font, 16);
        ui.objectiveText = CreateText(canvasObject.transform, "Objective Text", "Collect goods!", new Vector2(16f, -150f), font, 18);
        ui.messageText = CreateText(canvasObject.transform, "Message Text", "", new Vector2(0f, -24f), font, 22, TextAnchor.UpperCenter);
        ui.floatingText = CreateText(canvasObject.transform, "Floating Text", "", new Vector2(0f, -86f), font, 24, TextAnchor.UpperCenter);

        ui.shopPanel = CreateShopPanel(canvasObject.transform, font, ui, shop);
        ui.pausePanel = CreatePausePanel(canvasObject.transform, font);
        ui.shopPanel.SetActive(false);
        ui.pausePanel.SetActive(false);
    }

    private static Text CreateText(Transform parent, string name, string value, Vector2 anchoredPosition, Font font, int size, TextAnchor anchor = TextAnchor.UpperLeft)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent);
        Text text = obj.AddComponent<Text>();
        text.text = value;
        text.font = font;
        text.fontSize = size;
        text.color = new Color(0.18f, 0.12f, 0.08f);
        text.alignment = anchor;
        RectTransform rect = text.GetComponent<RectTransform>();
        rect.anchorMin = anchor == TextAnchor.UpperCenter ? new Vector2(0.5f, 1f) : new Vector2(0f, 1f);
        rect.anchorMax = rect.anchorMin;
        rect.pivot = anchor == TextAnchor.UpperCenter ? new Vector2(0.5f, 1f) : new Vector2(0f, 1f);
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = new Vector2(520f, 90f);
        return text;
    }

    private static GameObject CreateShopPanel(Transform parent, Font font, UIManager ui, ShopManager shop)
    {
        GameObject panel = CreatePanel(parent, "Shop Panel", new Vector2(0f, 0f), new Vector2(420f, 420f), new Color(1f, 0.92f, 0.82f, 0.96f));
        CreatePanelTitle(panel.transform, "Upgrade Shop", font);

        ui.speedButtonText = CreateButton(panel.transform, "Speed", new Vector2(0f, 120f), font, shop.BuySpeed);
        ui.backpackButtonText = CreateButton(panel.transform, "Backpack", new Vector2(0f, 60f), font, shop.BuyBackpack);
        ui.rangeButtonText = CreateButton(panel.transform, "Range", new Vector2(0f, 0f), font, shop.BuyRange);
        ui.valueButtonText = CreateButton(panel.transform, "Value", new Vector2(0f, -60f), font, shop.BuyValue);
        ui.farmingButtonText = CreateButton(panel.transform, "Farming", new Vector2(0f, -120f), font, shop.BuyFarming);
        return panel;
    }

    private static GameObject CreatePausePanel(Transform parent, Font font)
    {
        GameObject panel = CreatePanel(parent, "Pause Panel", new Vector2(0f, 0f), new Vector2(320f, 150f), new Color(1f, 1f, 1f, 0.92f));
        CreatePanelTitle(panel.transform, "Paused\nPress Esc to resume", font);
        return panel;
    }

    private static GameObject CreatePanel(Transform parent, string name, Vector2 position, Vector2 size, Color color)
    {
        GameObject panel = new GameObject(name);
        panel.transform.SetParent(parent);
        Image image = panel.AddComponent<Image>();
        image.color = color;
        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return panel;
    }

    private static void CreatePanelTitle(Transform parent, string title, Font font)
    {
        Text text = CreateText(parent, "Panel Title", title, new Vector2(0f, 175f), font, 26, TextAnchor.UpperCenter);
        text.color = new Color(0.45f, 0.2f, 0.1f);
    }

    private static Text CreateButton(Transform parent, string label, Vector2 position, Font font, UnityEngine.Events.UnityAction action)
    {
        GameObject obj = new GameObject($"{label} Button");
        obj.transform.SetParent(parent);
        Image image = obj.AddComponent<Image>();
        image.color = new Color(0.35f, 0.85f, 0.55f);
        Button button = obj.AddComponent<Button>();
        button.onClick.AddListener(action);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(300f, 48f);

        Text text = CreateText(obj.transform, "Button Text", label, Vector2.zero, font, 16, TextAnchor.MiddleCenter);
        RectTransform textRect = text.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
        text.color = Color.white;
        return text;
    }
}
