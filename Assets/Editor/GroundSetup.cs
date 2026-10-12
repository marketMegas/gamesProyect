using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class GroundSetup
{
    private const string ScenePath = "Assets/Scenes/SampleScene.unity";

    [MenuItem("Tools/Crear Suelo")]
    public static void CreateGround()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
            scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        GameObject ground = GameObject.Find("Ground");
        if (ground == null)
            ground = new GameObject("Ground");

        ground.transform.position = new Vector3(0f, -3f, 0f);
        ground.transform.localScale = new Vector3(20f, 1f, 1f);

        SpriteRenderer sr = ground.GetComponent<SpriteRenderer>();
        if (sr == null)
            sr = ground.AddComponent<SpriteRenderer>();

        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Ground.png");
        if (sprite == null)
            Debug.LogError("Ground.png no encontrado. Revisa que exista en Assets/Sprites/.");
        else
            sr.sprite = sprite;
        sr.sortingOrder = 0;

        BoxCollider2D col = ground.GetComponent<BoxCollider2D>();
        if (col == null)
            col = ground.AddComponent<BoxCollider2D>();
        col.offset = Vector2.zero;
        col.size = Vector2.one;

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("Ground creado correctamente.");
    }
}
