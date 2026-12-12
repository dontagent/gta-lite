using System.IO;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public static class CityBuilder
{
    private const int GridSize = 5;
    private const float BlockSize = 30f;
    private const float RoadWidth = 8f;
    private const float TotalSize = GridSize * BlockSize;
    private const float Half = TotalSize * 0.5f;

    private const string CarPrefabPath = "Assets/Models/Car.prefab";
    private const string BuildingPrefabPath = "Assets/Models/Building.prefab";
    private const string PedestrianPrefabPath = "Assets/Models/Pedestrian.prefab";
    private const string PlayerPrefabPath = "Assets/Models/Player.prefab";

    private static Shader _lit;
    private static GameObject _carPrefab;
    private static GameObject _buildingPrefab;
    private static GameObject _pedestrianPrefab;
    private static GameObject _playerPrefab;

    [MenuItem("GTA Lite/Build City Scene")]
    public static void BuildCity()
    {
        Random.InitState(1234);
        ResolveShader();
        LoadPrefabs();

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var city = new GameObject("City");
        CreateGround(city.transform);
        CreateRoads(city.transform);
        CreateBlocks(city.transform);

        Vector3 playerSpawn = new Vector3(BlockSize - Half + RoadWidth * 0.5f, 0.1f, BlockSize - Half + 2f);
        CreateCars(city.transform, playerSpawn);
        CreatePedestrians(city.transform);

        GameObject player = CreatePlayer(playerSpawn);

        CreateCamera(player.transform, playerSpawn);
        CreateLight();
        CreateHud(player.GetComponent<CarInteraction>());
        new GameObject("Wanted System").AddComponent<WantedSystem>();

        var surface = city.AddComponent<NavMeshSurface>();
        surface.BuildNavMesh();

        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            AssetDatabase.CreateFolder("Assets", "Scenes");
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/GtaLiteCity.unity");

        Debug.Log($"[GTA Lite] Sehir hazir: {GridSize}x{GridSize} blok, 10 arac, 25 yaya. Play ile baslat.");
    }

    private static void ResolveShader()
    {
        _lit = Shader.Find("Universal Render Pipeline/Lit");
        if (_lit == null) _lit = Shader.Find("Standard");
        if (_lit == null) _lit = Shader.Find("Legacy Shaders/Diffuse");
    }

    private static void LoadPrefabs()
    {
        _carPrefab = File.Exists(CarPrefabPath) ? AssetDatabase.LoadAssetAtPath<GameObject>(CarPrefabPath) : null;
        _buildingPrefab = File.Exists(BuildingPrefabPath) ? AssetDatabase.LoadAssetAtPath<GameObject>(BuildingPrefabPath) : null;
        _pedestrianPrefab = File.Exists(PedestrianPrefabPath) ? AssetDatabase.LoadAssetAtPath<GameObject>(PedestrianPrefabPath) : null;
        _playerPrefab = File.Exists(PlayerPrefabPath) ? AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath) : null;
    }

    private static Material MakeMaterial(Color color)
    {
        return new Material(_lit) { color = color };
    }

    private static GameObject CreateBox(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
    {
        var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = name;
        box.transform.SetParent(parent, false);
        box.transform.localPosition = position;
        box.transform.localScale = scale;
        box.GetComponent<Renderer>().sharedMaterial = material;
        return box;
    }

    private static void CreateGround(Transform parent)
    {
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.SetParent(parent, false);
        ground.transform.localPosition = Vector3.zero;
        float extent = (TotalSize + 60f) / 10f;
        ground.transform.localScale = new Vector3(extent, 1f, extent);
        ground.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.32f, 0.5f, 0.28f));
    }

    private static void CreateRoads(Transform parent)
    {
        Material road = MakeMaterial(new Color(0.24f, 0.24f, 0.26f));
        var roads = new GameObject("Roads");
        roads.transform.SetParent(parent, false);

        for (int k = 0; k <= GridSize; k++)
        {
            float coordinate = -Half + k * BlockSize;
            CreateBox(roads.transform, $"Road H {k}", new Vector3(0f, 0.05f, coordinate),
                new Vector3(TotalSize + RoadWidth, 0.1f, RoadWidth), road);
            CreateBox(roads.transform, $"Road V {k}", new Vector3(coordinate, 0.05f, 0f),
                new Vector3(RoadWidth, 0.1f, TotalSize + RoadWidth), road);
        }
    }

    private static void CreateBlocks(Transform parent)
    {
        Material[] palette =
        {
            MakeMaterial(new Color(0.72f, 0.7f, 0.66f)),
            MakeMaterial(new Color(0.6f, 0.62f, 0.68f)),
            MakeMaterial(new Color(0.78f, 0.72f, 0.6f)),
            MakeMaterial(new Color(0.5f, 0.54f, 0.58f))
        };
        Material park = MakeMaterial(new Color(0.4f, 0.62f, 0.35f));

        var blocks = new GameObject("Blocks");
        blocks.transform.SetParent(parent, false);
        float usable = BlockSize - RoadWidth - 2f;

        for (int i = 0; i < GridSize; i++)
        {
            for (int j = 0; j < GridSize; j++)
            {
                float x = -Half + (i + 0.5f) * BlockSize;
                float z = -Half + (j + 0.5f) * BlockSize;

                if (Random.value < 0.25f)
                {
                    CreateBox(blocks.transform, $"Park {i}-{j}", new Vector3(x, 0.06f, z),
                        new Vector3(usable, 0.12f, usable), park);
                    continue;
                }

                float width = Random.Range(12f, usable);
                float depth = Random.Range(12f, usable);
                float height = Random.Range(8f, 24f);
                Vector3 position = new Vector3(x + Random.Range(-3f, 3f), height * 0.5f, z + Random.Range(-3f, 3f));

                if (_buildingPrefab)
                {
                    var building = (GameObject)PrefabUtility.InstantiatePrefab(_buildingPrefab, blocks.transform);
                    building.transform.localPosition = new Vector3(position.x, 0f, position.z);
                    if (building.GetComponentInChildren<Collider>() == null)
                    {
                        var box = building.AddComponent<BoxCollider>();
                        Bounds bounds = GetBounds(building);
                        box.center = building.transform.InverseTransformPoint(bounds.center);
                        box.size = bounds.size;
                    }
                    building.isStatic = true;
                }
                else
                {
                    CreateBox(blocks.transform, $"Building {i}-{j}", position,
                        new Vector3(width, height, depth), palette[Random.Range(0, palette.Length)]);
                }
            }
        }
    }

    private static void CreateCars(Transform parent, Vector3 playerSpawn)
    {
        Color[] colors =
        {
            new Color(0.85f, 0.2f, 0.2f), new Color(0.2f, 0.4f, 0.85f), new Color(0.9f, 0.85f, 0.2f),
            new Color(0.15f, 0.15f, 0.15f), new Color(0.9f, 0.9f, 0.9f), new Color(0.2f, 0.65f, 0.35f)
        };

        var cars = new GameObject("Cars");
        cars.transform.SetParent(parent, false);
        int placed = 0;
        int attempts = 0;

        while (placed < 10 && attempts < 200)
        {
            attempts++;
            bool onVertical = Random.value < 0.5f;
            int line = Random.Range(0, GridSize + 1);
            float along = Random.Range(-Half + 6f, Half - 6f);
            float coordinate = -Half + line * BlockSize + (Random.value < 0.5f ? -1f : 1f) * RoadWidth * 0.25f;
            Vector3 position = onVertical
                ? new Vector3(coordinate, 0.1f, along)
                : new Vector3(along, 0.1f, coordinate);
            float yaw = onVertical ? (Random.value < 0.5f ? 0f : 180f) : 90f;

            if ((position - playerSpawn).magnitude < 8f) continue;

            GameObject car = CreateCar(position, yaw, colors[Random.Range(0, colors.Length)]);
            car.transform.SetParent(cars.transform, true);
            placed++;
        }
    }

    private static GameObject CreateCar(Vector3 position, float yaw, Color color)
    {
        GameObject car;
        if (_carPrefab)
        {
            car = (GameObject)PrefabUtility.InstantiatePrefab(_carPrefab);
            car.transform.position = position;
            car.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            if (car.GetComponentInChildren<Collider>() == null)
            {
                var box = car.AddComponent<BoxCollider>();
                Bounds bounds = GetBounds(car);
                box.center = car.transform.InverseTransformPoint(bounds.center);
                box.size = bounds.size;
            }
        }
        else
        {
            car = new GameObject("Car");
            car.transform.position = position;
            car.transform.rotation = Quaternion.Euler(0f, yaw, 0f);

            var collider = car.AddComponent<BoxCollider>();
            collider.center = new Vector3(0f, 0.55f, 0f);
            collider.size = new Vector3(2f, 1.1f, 4.2f);

            Material paint = MakeMaterial(color);
            Material dark = MakeMaterial(new Color(0.08f, 0.08f, 0.08f));

            CreateVisual(car.transform, "Body", new Vector3(0f, 0.55f, 0f), new Vector3(2f, 0.8f, 4.2f), paint);
            CreateVisual(car.transform, "Cabin", new Vector3(0f, 1.15f, -0.2f), new Vector3(1.7f, 0.55f, 2f), dark);
            foreach (Vector3 wheel in WheelPositions())
                CreateWheel(car.transform, wheel, dark);
        }

        if (!car.GetComponent<Rigidbody>())
        {
            var rb = car.AddComponent<Rigidbody>();
            rb.mass = 1200f;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
            rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        }
        if (!car.GetComponent<CarController>()) car.AddComponent<CarController>();
        if (!car.GetComponent<NavMeshModifier>())
        {
            var modifier = car.AddComponent<NavMeshModifier>();
            modifier.ignoreOverride = true;
        }
        return car;
    }

    private static Vector3[] WheelPositions()
    {
        return new Vector3[]
        {
            new Vector3(0.95f, 0.35f, 1.45f), new Vector3(-0.95f, 0.35f, 1.45f),
            new Vector3(0.95f, 0.35f, -1.45f), new Vector3(-0.95f, 0.35f, -1.45f)
        };
    }

    private static GameObject CreateVisual(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
    {
        var visual = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Object.DestroyImmediate(visual.GetComponent<Collider>());
        visual.name = name;
        visual.transform.SetParent(parent, false);
        visual.transform.localPosition = position;
        visual.transform.localScale = scale;
        visual.GetComponent<Renderer>().sharedMaterial = material;
        return visual;
    }

    private static void CreateWheel(Transform parent, Vector3 position, Material material)
    {
        var wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Object.DestroyImmediate(wheel.GetComponent<Collider>());
        wheel.name = "Wheel";
        wheel.transform.SetParent(parent, false);
        wheel.transform.localPosition = position;
        wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        wheel.transform.localScale = new Vector3(0.7f, 0.125f, 0.7f);
        wheel.GetComponent<Renderer>().sharedMaterial = material;
    }

    private static void CreatePedestrians(Transform parent)
    {
        var peds = new GameObject("Pedestrians");
        peds.transform.SetParent(parent, false);

        for (int i = 0; i < 25; i++)
        {
            float x = Random.Range(-Half + 5f, Half - 5f);
            float z = Random.Range(-Half + 5f, Half - 5f);
            GameObject ped = CreatePedestrian(new Vector3(x, 0.05f, z));
            ped.transform.SetParent(peds.transform, true);
        }
    }

    private static GameObject CreatePedestrian(Vector3 position)
    {
        GameObject ped;
        if (_pedestrianPrefab)
        {
            ped = (GameObject)PrefabUtility.InstantiatePrefab(_pedestrianPrefab);
            ped.transform.position = position;
            if (ped.GetComponentInChildren<Collider>() == null)
            {
                var capsule = ped.AddComponent<CapsuleCollider>();
                capsule.center = new Vector3(0f, 0.9f, 0f);
                capsule.radius = 0.3f;
                capsule.height = 1.8f;
            }
        }
        else
        {
            ped = new GameObject("Pedestrian");
            Color shirt = new Color(Random.value, Random.value, Random.value);
            CreateVisual(ped.transform, "Body", new Vector3(0f, 0.9f, 0f), new Vector3(0.55f, 0.9f, 0.55f), MakeMaterial(shirt));

            var capsule = ped.AddComponent<CapsuleCollider>();
            capsule.center = new Vector3(0f, 0.9f, 0f);
            capsule.radius = 0.3f;
            capsule.height = 1.8f;
        }

        if (!ped.GetComponent<Rigidbody>())
        {
            var rb = ped.AddComponent<Rigidbody>();
            rb.isKinematic = true;
        }
        var agent = ped.GetComponent<NavMeshAgent>();
        if (!agent) agent = ped.AddComponent<NavMeshAgent>();
        agent.speed = Random.Range(1.5f, 2.8f);
        agent.angularSpeed = 200f;
        agent.acceleration = 8f;
        agent.stoppingDistance = 0.3f;
        agent.radius = 0.3f;
        agent.height = 1.8f;
        agent.avoidancePriority = Random.Range(0, 100);
        if (!ped.GetComponent<PedestrianWander>()) ped.AddComponent<PedestrianWander>();
        if (!ped.GetComponent<NavMeshModifier>())
        {
            var modifier = ped.AddComponent<NavMeshModifier>();
            modifier.ignoreOverride = true;
        }
        return ped;
    }

    private static GameObject CreatePlayer(Vector3 spawn)
    {
        GameObject player;
        if (_playerPrefab)
        {
            player = (GameObject)PrefabUtility.InstantiatePrefab(_playerPrefab);
            player.transform.position = spawn;
            if (!player.GetComponent<CharacterController>()) player.AddComponent<CharacterController>();
            if (!player.GetComponent<ThirdPersonController>()) player.AddComponent<ThirdPersonController>();
            if (!player.GetComponent<CarInteraction>()) player.AddComponent<CarInteraction>();
        }
        else
        {
            player = new GameObject("Player");
            player.transform.position = spawn;
            CreateVisual(player.transform, "Body", new Vector3(0f, 0.9f, 0f), new Vector3(0.7f, 0.9f, 0.7f),
                MakeMaterial(new Color(0.25f, 0.45f, 0.9f)));

            var controller = player.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.35f;
            controller.center = new Vector3(0f, 0.9f, 0f);
            player.AddComponent<ThirdPersonController>();
            player.AddComponent<CarInteraction>();
        }

        player.tag = "Player";
        if (!player.GetComponent<NavMeshModifier>())
        {
            var modifier = player.AddComponent<NavMeshModifier>();
            modifier.ignoreOverride = true;
        }
        return player;
    }

    private static void CreateCamera(Transform target, Vector3 spawn)
    {
        var cameraGo = new GameObject("Main Camera");
        cameraGo.tag = "MainCamera";
        cameraGo.transform.position = spawn + new Vector3(0f, 4f, -6f);

        var camera = cameraGo.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.55f, 0.78f, 0.92f);
        cameraGo.AddComponent<AudioListener>();

        FollowCamera follow = cameraGo.AddComponent<FollowCamera>();
        SetField(follow, "target", target);
    }

    private static void CreateLight()
    {
        var lightGo = new GameObject("Directional Light");
        lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        var light = lightGo.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.1f;
        light.shadows = LightShadows.Soft;
    }

    private static void CreateHud(CarInteraction player)
    {
        var canvasGo = new GameObject("HUD");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGo.AddComponent<CanvasScaler>();

        Text speed = CreateText(canvasGo.transform, "Speed", new Vector2(0f, 0f), new Vector2(0f, 0f),
            new Vector2(20f, 20f), 28, TextAnchor.LowerLeft, Color.white);
        Text prompt = CreateText(canvasGo.transform, "Prompt", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
            new Vector2(0f, 30f), 24, TextAnchor.LowerCenter, Color.white);
        Text wanted = CreateText(canvasGo.transform, "Wanted", new Vector2(1f, 1f), new Vector2(1f, 1f),
            new Vector2(-20f, -20f), 32, TextAnchor.UpperRight, new Color(1f, 0.8f, 0.2f));

        HudController hud = canvasGo.AddComponent<HudController>();
        SetField(hud, "speedText", speed);
        SetField(hud, "promptText", prompt);
        SetField(hud, "wantedText", wanted);
        SetField(hud, "player", player);

        SetField(player, "followCamera", FindAnyObjectByType<FollowCamera>());
    }

    private static Text CreateText(Transform parent, string name, Vector2 anchor, Vector2 pivot, Vector2 position,
        int size, TextAnchor alignment, Color color)
    {
        var go = new GameObject(name, typeof(Text));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = pivot;
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(400f, 50f);

        var text = go.GetComponent<Text>();
        text.font = LoadBuiltinFont();
        text.fontSize = size;
        text.alignment = alignment;
        text.color = color;
        text.text = "";
        return text;
    }

    private static Font LoadBuiltinFont()
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        return font;
    }

    private static void SetField(Object target, string field, Object value)
    {
        var serialized = new SerializedObject(target);
        serialized.FindProperty(field).objectReferenceValue = value;
        serialized.ApplyModifiedProperties();
    }

    private static Bounds GetBounds(GameObject go)
    {
        Bounds bounds = new Bounds(go.transform.position, Vector3.zero);
        foreach (Renderer renderer in go.GetComponentsInChildren<Renderer>())
            bounds.Encapsulate(renderer.bounds);
        return bounds;
    }
}
