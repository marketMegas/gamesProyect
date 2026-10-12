using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class BackgroundSetup
{
    private const string ScenePath = "Assets/Scenes/SampleScene.unity";
    private const string SpritePath = "Assets/Sprites/Background.png";

    [MenuItem("Tools/Crear Fondo")]
    public static void CreateBackground()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
            scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpritePath);
        if (sprite == null)
        {
            Debug.LogError("No se encontró Background.png en Assets/Sprites/.");
            return;
        }

        GameObject bg = GameObject.Find("Background");
        if (bg == null)
            bg = new GameObject("Background");

        SpriteRenderer sr = bg.GetComponent<SpriteRenderer>();
        if (sr == null)
            sr = bg.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = -100;
        sr.color = Color.white;

        Camera cam = Camera.main;
        if (cam != null)
        {
            float halfH = cam.orthographicSize;
            float halfW = halfH * cam.aspect;
            Vector2 spriteSize = sprite.bounds.size;
            float scale = Mathf.Max((2f * halfW) / spriteSize.x, (2f * halfH) / spriteSize.y);
            bg.transform.position = new Vector3(cam.transform.position.x, cam.transform.position.y, 0f);
            bg.transform.localScale = new Vector3(scale, scale, 1f);
        }
        else
        {
            bg.transform.position = Vector3.zero;
            bg.transform.localScale = Vector3.one;
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("Fondo creado.");
    }
}
