using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class CharacterSetup
{
    private const string ScenePath = "Assets/Scenes/SampleScene.unity";

    [MenuItem("Tools/Limpiar Personaje")]
    public static void CleanCharacter()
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

        CleanCharacterObject(knight);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("Personaje limpio y listo.");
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
        return null;
    }

    private static void CleanCharacterObject(GameObject knight)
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
            size = sr.sprite.bounds.size;

        capsule.direction = CapsuleDirection2D.Vertical;
        capsule.offset = Vector2.zero;
        capsule.size = size;

        PlayerJump pj = knight.GetComponent<PlayerJump>();
        if (pj != null)
            Object.DestroyImmediate(pj);

        JumpAndReturn jr = knight.GetComponent<JumpAndReturn>();
        if (jr == null)
            jr = knight.AddComponent<JumpAndReturn>();

        float groundTop = FindGroundTopY();
        knight.transform.position = new Vector3(0f, groundTop + size.y * 0.5f, 0f);
        jr.SetGround(knight.transform.position);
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
