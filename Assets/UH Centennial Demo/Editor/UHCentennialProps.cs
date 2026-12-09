using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

internal static class UHCentennialProps
{
    private const string Folder = "Assets/UH Centennial Demo";
    private const string RootName = "UH Centennial - Track 3 Props";

    [MenuItem("UH Centennial/Place Track 3 Props")]
    private static void Place()
    {
        Scene scene = SceneManager.GetActiveScene();
        Camera view = null;
        Camera display = null;
        Renderer wall = null;
        GameObject existingGroup = null;
        int wallLayer = LayerMask.NameToLayer("ProjectionSurface");

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.name == RootName)
            {
                existingGroup = root;
                continue;
            }
            foreach (Camera camera in root.GetComponentsInChildren<Camera>(true))
            {
                if (camera.name == "Perspective Camera" && !camera.orthographic) view = camera;
                if (camera.name == "Orthographic Camera" && camera.orthographic) display = camera;
            }
            foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>())
                if (renderer.gameObject.layer == wallLayer) wall = renderer;
        }

        if (view == null || display == null || wall == null || (view.cullingMask & 1) == 0)
        {
            EditorUtility.DisplayDialog("UH Centennial", "Open the projection demo scene with both named cameras, the ProjectionSurface wall, and Default visible to Perspective Camera.", "OK");
            return;
        }

        Vector3 normal = display.transform.forward;
        Bounds bounds = wall.bounds;
        float back = Vector3.Dot(normal, bounds.center) + Vector3.Dot(
            new Vector3(Mathf.Abs(normal.x), Mathf.Abs(normal.y), Mathf.Abs(normal.z)), bounds.extents);
        Vector3 a, b, c;
        if (!TryPosition(view, normal, back, .21f, .52f, 2.8f, out a) ||
            !TryPosition(view, normal, back, .49f, .32f, 7.5f, out b) ||
            !TryPosition(view, normal, back, .69f, .64f, 14f, out c))
        {
            EditorUtility.DisplayDialog("UH Centennial", "The perspective camera needs to face behind the projection wall with room inside its clipping range.", "OK");
            return;
        }

        bool save = !scene.isDirty && !string.IsNullOrEmpty(scene.path);
        if (existingGroup != null)
        {
            UpdateLettering("UH Centennial Monument");
            UpdateLettering("Cullen-Inspired Hall");
            Transform building = existingGroup.transform.Find("Cullen-Inspired Hall");
            if (building != null)
            {
                Undo.RecordObject(building, "Refine UH Prop Framing");
                building.position = c - view.transform.up * (4.16f * building.localScale.y * .5f);
                PrefabUtility.RecordPrefabInstancePropertyModifications(building);
            }
            EditorSceneManager.MarkSceneDirty(scene);
            if (save) EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Selection.activeGameObject = existingGroup;
            return;
        }

        Undo.IncrementCurrentGroup();
        Undo.SetCurrentGroupName("Place UH Centennial Props");
        GameObject group = new GameObject(RootName);
        Undo.RegisterCreatedObjectUndo(group, "Place UH Centennial Props");

        Material scarlet = Paint("Scarlet", 0xC8102E);
        Material maroon = Paint("Deep Red", 0x720B27);
        Material ivory = Paint("Limestone", 0xF1DAB5);
        Material stone = Paint("Stone Shadow", 0xB89475);
        Material glass = Paint("Blue Glass", 0x274966);
        Material water = Paint("Pool Water", 0x187A9B);
        Material foam = Paint("Fountain Jets", 0x9DE6F3);

        var sign = new GameObject("UH Centennial Monument");
        Box(sign, "Footing", new Vector3(0, .12f, 0), new Vector3(3.4f, .24f, 1.1f), stone);
        Box(sign, "Scarlet Panel", new Vector3(0, 1.16f, 0), new Vector3(3.04f, 1.84f, .63f), scarlet);
        Box(sign, "Crown", new Vector3(0, 2.12f, 0), new Vector3(3.18f, .14f, .72f), ivory);
        Box(sign, "Inset", new Vector3(0, .64f, -.33f), new Vector3(2.72f, .45f, .04f), maroon);
        Label(sign, "UH 100", 1.53f, -.34f, .52f);
        Label(sign, "1927 - 2027", .69f, -.36f, .22f);
        Put(sign, group, view, a, 2.2f, .28f, .26f);

        var fountain = new GameObject("Cullen-Inspired Fountain");
        Cylinder(fountain, "Foundation", new Vector3(0, .11f, 0), 4.2f, .22f, stone);
        Cylinder(fountain, "Basin Lip", new Vector3(0, .26f, 0), 4.0f, .19f, ivory);
        Cylinder(fountain, "Water Surface", new Vector3(0, .363f, 0), 3.65f, .028f, water);
        Cylinder(fountain, "Center Plinth", new Vector3(0, .52f, 0), .82f, .34f, ivory);
        Cylinder(fountain, "Central Plume", new Vector3(0, 1.01f, 0), .14f, .88f, foam);
        for (int jet = 0; jet < 8; jet++)
        {
            float angle = Mathf.PI * jet / 4;
            Vector3 radial = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle));
            Vector3 previous = .31f * radial + .64f * Vector3.up;
            for (int segment = 1; segment <= 8; segment++)
            {
                float t = segment / 8f;
                Vector3 next = radial * (.31f + t * 1.25f) + Vector3.up * (.64f + .53f * Mathf.Sin(t * Mathf.PI) - .26f * t);
                Vector3 delta = next - previous;
                GameObject part = Cylinder(fountain, "Water Arc", (previous + next) / 2, .045f, delta.magnitude + .015f, foam);
                part.transform.localRotation = Quaternion.FromToRotation(Vector3.up, delta);
                previous = next;
            }
        }
        Put(fountain, group, view, b, 1.45f, .23f, .32f);

        var hall = new GameObject("Cullen-Inspired Hall");
        Box(hall, "Steps", new Vector3(0, .15f, -.45f), new Vector3(6.9f, .3f, 3.2f), stone);
        Box(hall, "Hall", new Vector3(0, 1.5f, .1f), new Vector3(6.45f, 2.55f, 2.25f), ivory);
        Box(hall, "Center Tower", new Vector3(0, 2.15f, -.45f), new Vector3(2.58f, 3.65f, 1.85f), ivory);
        Box(hall, "Tower Crown", new Vector3(0, 4.03f, -.45f), new Vector3(2.85f, .24f, 2.02f), stone);
        Box(hall, "Entrance", new Vector3(0, 1.03f, -1.39f), new Vector3(1.46f, 1.44f, .09f), glass);
        Box(hall, "Scarlet Lintel", new Vector3(0, 2.11f, -1.40f), new Vector3(2.13f, .45f, .11f), scarlet);
        Label(hall, "CULLEN", 2.11f, -1.47f, .27f);
        for (int i = 0; i < 5; i++)
        {
            float x = (i - 2) * .44f;
            Box(hall, "Tower Window", new Vector3(x, 3.05f, -1.39f), new Vector3(.22f, 1.10f, .06f), glass);
        }
        foreach (float side in new[] {-1f, 1f})
        {
            Box(hall, "Wing Cornice", new Vector3(side * 2.24f, 2.77f, .04f), new Vector3(2.24f, .22f, 2.45f), stone);
            for (int i = 0; i < 3; i++)
                Box(hall, "Wing Window", new Vector3(side * (1.57f + i * .6f), 1.6f, -1.04f), new Vector3(.34f, 1.25f, .07f), glass);
        }
        Put(hall, group, view, c, 4.16f, .42f, .36f);

        EditorSceneManager.MarkSceneDirty(scene);
        if (save) EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Selection.activeGameObject = group;
    }

    private static bool TryPosition(Camera camera, Vector3 normal, float back, float x, float y, float clearance, out Vector3 point)
    {
        Ray ray = camera.ViewportPointToRay(new Vector3(x, y, 0));
        float alignment = Vector3.Dot(normal, ray.direction);
        float distance = alignment > .05f
            ? Mathf.Max(clearance, (back + clearance - Vector3.Dot(normal, ray.origin)) / alignment)
            : -1;
        point = ray.GetPoint(distance);
        return distance > 0 && camera.WorldToViewportPoint(point).z < camera.farClipPlane * .8f;
    }

    private static void Put(GameObject prop, GameObject group, Camera camera, Vector3 center,
        float height, float screenHeight, float maxScreenWidth)
    {
        string path = Folder + "/" + prop.name + ".prefab";
        GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (asset == null) asset = PrefabUtility.SaveAsPrefabAsset(prop, path);
        Object.DestroyImmediate(prop);
        var instance = (GameObject)PrefabUtility.InstantiatePrefab(asset, group.transform);
        float frustumHeight = 2 * camera.WorldToViewportPoint(center).z * Mathf.Tan(camera.fieldOfView * .5f * Mathf.Deg2Rad);
        float width = instance.name.Contains("Monument") ? 3.4f : instance.name.Contains("Fountain") ? 4.2f : 6.9f;
        float scale = frustumHeight * Mathf.Min(screenHeight / height, maxScreenWidth * camera.aspect / width);
        instance.transform.SetPositionAndRotation(center - camera.transform.up * (height * scale * .5f), camera.transform.rotation);
        instance.transform.localScale = Vector3.one * scale;
        PrefabUtility.RecordPrefabInstancePropertyModifications(instance.transform);
    }

    private static Material Paint(string name, int hex)
    {
        string path = Folder + "/" + name + ".mat";
        var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null) return existing;
        var material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        material.SetColor("_BaseColor", new Color32((byte)(hex >> 16), (byte)(hex >> 8), (byte)hex, 255));
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    private static void Box(GameObject parent, string name, Vector3 center, Vector3 size, Material material)
        => Shape(parent, name, PrimitiveType.Cube, center, size, material);

    private static GameObject Cylinder(GameObject parent, string name, Vector3 center, float diameter, float height, Material material)
        => Shape(parent, name, PrimitiveType.Cylinder, center, new Vector3(diameter, height / 2, diameter), material);

    private static GameObject Shape(GameObject parent, string name, PrimitiveType type, Vector3 center, Vector3 size, Material material)
    {
        GameObject piece = GameObject.CreatePrimitive(type);
        piece.name = name;
        piece.transform.SetParent(parent.transform, false);
        piece.transform.localPosition = center;
        piece.transform.localScale = size;
        piece.GetComponent<MeshRenderer>().sharedMaterial = material;
        Object.DestroyImmediate(piece.GetComponent<Collider>());
        return piece;
    }

    private static void UpdateLettering(string propName)
    {
        string path = Folder + "/" + propName + ".prefab";
        using (var scope = new PrefabUtility.EditPrefabContentsScope(path))
        {
            foreach (TextMesh label in scope.prefabContentsRoot.GetComponentsInChildren<TextMesh>())
            {
                Vector3 position = label.transform.localPosition;
                string words = label.text;
                float size = label.characterSize * 8;
                Object.DestroyImmediate(label.gameObject);
                Label(scope.prefabContentsRoot, words, position.y, position.z, size);
            }
        }
    }

    private static readonly System.Collections.Generic.Dictionary<char, string[]> Glyphs =
        new System.Collections.Generic.Dictionary<char, string[]>
    {
        {'U', new[] {"101", "101", "101", "101", "111"}},
        {'H', new[] {"101", "101", "111", "101", "101"}},
        {'1', new[] {"010", "110", "010", "010", "111"}},
        {'0', new[] {"111", "101", "101", "101", "111"}},
        {'9', new[] {"111", "101", "111", "001", "111"}},
        {'2', new[] {"111", "001", "111", "100", "111"}},
        {'7', new[] {"111", "001", "010", "010", "010"}},
        {'-', new[] {"000", "000", "111", "000", "000"}},
        {'C', new[] {"111", "100", "100", "100", "111"}},
        {'L', new[] {"100", "100", "100", "100", "111"}},
        {'E', new[] {"111", "100", "111", "100", "111"}},
        {'N', new[] {"1001", "1101", "1011", "1001", "1001"}}
    };

    private static void Label(GameObject parent, string words, float y, float z, float size)
    {
        var label = new GameObject(words);
        label.transform.SetParent(parent.transform, false);
        label.transform.localPosition = new Vector3(0, y, z);
        Material white = Paint("Lettering", 0xFFFFFF);
        float step = size / 5;
        int columns = -1;
        foreach (char letter in words)
            columns += Glyphs.TryGetValue(letter, out var rows) ? rows[0].Length + 1 : 2;
        int offset = 0;
        foreach (char letter in words)
        {
            if (!Glyphs.TryGetValue(letter, out var rows))
            {
                offset += 2;
                continue;
            }
            for (int row = 0; row < rows.Length; row++)
                for (int col = 0; col < rows[row].Length; col++)
                    if (rows[row][col] == '1')
                        Box(label, "Letter Tile",
                            new Vector3((offset + col + .5f - columns * .5f) * step, (2 - row) * step, 0),
                            new Vector3(step, step, .009f), white);
            offset += rows[0].Length + 1;
        }
    }
}
