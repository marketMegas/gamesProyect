using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public static class CharacterSetup
{
    private const string ScenePath = "Assets/Scenes/SampleScene.unity";
    private const string InputActionsPath = "Assets/Settings/InputSystem_Actions.inputactions";
    private const string IdleSpriteSheetPath = "Assets/Sprites/Idle.png";
    private const string DefaultActionMap = "Player";

    [MenuItem("Tools/Configurar Movimiento")]
    public static void ConfigureMovement()
    {
        Run(true);
    }

    [MenuItem("Tools/Limpiar Personaje")]
    public static void CleanCharacter()
    {
        Run(false);
    }

    private static void Run(bool configureInput)
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
            scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        RemoveFakeGround();
        FixGroundCollider();

        GameObject knight = FindCharacter();
        if (knight == null)
        {
            Debug.LogError("No se encontró el personaje (sprite Idle_1).");
            return;
        }

        SetupCharacter(knight, configureInput);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("Personaje listo con movimiento (correr + salto).");
    }

    private static GameObject[] AllObjects()
    {
        return Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
    }

    private static void RemoveFakeGround()
    {
        foreach (GameObject go in AllObjects())
        {
            if (go.name.ToLower() == "ground"
                && go.GetComponent<BoxCollider>() != null
                && go.GetComponent<BoxCollider2D>() == null)
            {
                Object.DestroyImmediate(go);
                Debug.Log("Eliminado suelo con BoxCollider 3D: " + go.name);
            }
        }
    }

    private static void FixGroundCollider()
    {
        foreach (GameObject go in AllObjects())
        {
            if (go.name != "Ground")
                continue;

            SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
            BoxCollider2D bc = go.GetComponent<BoxCollider2D>();
            if (sr != null && sr.sprite != null && bc != null)
            {
                bc.offset = Vector2.zero;
                bc.size = sr.sprite.bounds.size;
            }
        }
    }

    private static GameObject FindCharacter()
    {
        foreach (GameObject go in AllObjects())
        {
            foreach (SpriteRenderer sr in go.GetComponentsInChildren<SpriteRenderer>())
            {
                if (sr.sprite != null && sr.sprite.name.StartsWith("Idle_1"))
                    return go;
            }
        }

        foreach (GameObject go in AllObjects())
        {
            if (go.name == "knight" && go.GetComponent<JumpAndReturn>() == null)
                return go;
        }
        return null;
    }

    private static void SetupCharacter(GameObject knight, bool configureInput)
    {
        foreach (Collider2D c in knight.GetComponentsInChildren<Collider2D>())
        {
            if (c.gameObject != knight)
                Object.DestroyImmediate(c);
        }

        foreach (Transform child in knight.transform)
        {
            child.localPosition = Vector3.zero;
            child.localRotation = Quaternion.identity;
            child.localScale = Vector3.one;
        }

        knight.transform.localScale = Vector3.one;

        SpriteRenderer sr = knight.GetComponentInChildren<SpriteRenderer>();
        if (sr != null)
            sr.sortingOrder = 1;

        CapsuleCollider2D capsule = knight.GetComponent<CapsuleCollider2D>();
        if (capsule == null)
            capsule = knight.AddComponent<CapsuleCollider2D>();

        Vector2 size = new Vector2(0.43f, 0.59f);
        if (sr != null && sr.sprite != null)
        {
            float scale = 1f;
            Transform rendererParent = sr.transform.parent;
            if (rendererParent != null && rendererParent == knight.transform)
                scale = Mathf.Max(Mathf.Abs(sr.transform.localScale.x), Mathf.Abs(sr.transform.localScale.y), 0.01f);

            size = new Vector2(sr.sprite.bounds.size.x * scale, sr.sprite.bounds.size.y * scale);
        }

        capsule.direction = CapsuleDirection2D.Vertical;
        capsule.offset = Vector2.zero;
        capsule.size = size;

        JumpAndReturn jr = knight.GetComponent<JumpAndReturn>();
        if (jr != null)
            Object.DestroyImmediate(jr);

        PlayerJump pj = knight.GetComponent<PlayerJump>();
        if (pj != null)
            Object.DestroyImmediate(pj);

        Rigidbody2D rb = knight.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.gravityScale = 2f;
            rb.freezeRotation = true;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        }

        PlayerController2D controller = knight.GetComponent<PlayerController2D>();
        if (controller == null)
            controller = knight.AddComponent<PlayerController2D>();

        ConfigureAnimation(controller, sr);

        if (configureInput)
            ConfigurePlayerInput(knight);

        float groundTop = FindGroundTopY();
        knight.transform.position = new Vector3(0f, groundTop + size.y * 0.5f, 0f);
    }

    private static void ConfigureAnimation(PlayerController2D controller, SpriteRenderer sr)
    {
        SerializedObject so = new SerializedObject(controller);

        SerializedProperty spriteRootProp = so.FindProperty("spriteRoot");
        if (spriteRootProp != null && sr != null)
            spriteRootProp.objectReferenceValue = sr.transform;

        SerializedProperty rendererProp = so.FindProperty("spriteRenderer");
        if (rendererProp != null && sr != null)
            rendererProp.objectReferenceValue = sr;

        Sprite[] frames = LoadSprites(IdleSpriteSheetPath);
        SerializedProperty framesProp = so.FindProperty("moveFrames");
        if (framesProp != null && frames.Length > 0)
        {
            framesProp.arraySize = frames.Length;
            for (int i = 0; i < frames.Length; i++)
                framesProp.GetArrayElementAtIndex(i).objectReferenceValue = frames[i];
        }

        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static Sprite[] LoadSprites(string path)
    {
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(path);
        System.Collections.Generic.List<Sprite> sprites = new System.Collections.Generic.List<Sprite>();
        foreach (Object asset in assets)
        {
            if (asset is Sprite sprite)
                sprites.Add(sprite);
        }
        sprites.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
        return sprites.ToArray();
    }

    private static void ConfigurePlayerInput(GameObject knight)
    {
        PlayerInput playerInput = knight.GetComponent<PlayerInput>();
        if (playerInput == null)
            playerInput = knight.AddComponent<PlayerInput>();

        InputActionAsset actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputActionsPath);
        if (actions == null)
        {
            Debug.LogError("No se encontró el asset de input en " + InputActionsPath);
            return;
        }

        SerializedObject so = new SerializedObject(playerInput);
        SerializedProperty actionsProp = so.FindProperty("m_Actions");
        if (actionsProp != null)
            actionsProp.objectReferenceValue = actions;

        SerializedProperty behaviorProp = so.FindProperty("m_NotificationBehavior");
        if (behaviorProp != null)
            behaviorProp.intValue = (int)PlayerNotifications.SendMessages;

        SerializedProperty mapProp = so.FindProperty("m_DefaultActionMap");
        if (mapProp != null)
            mapProp.stringValue = DefaultActionMap;

        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static float FindGroundTopY()
    {
        foreach (GameObject go in AllObjects())
        {
            if (go.name != "Ground")
                continue;

            BoxCollider2D bc = go.GetComponent<BoxCollider2D>();
            if (bc != null)
                return bc.bounds.max.y;
        }
        return -2.5f;
    }
}
