using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class ParallaxBackgroundSetup
{
    private const string ScenePath = "Assets/Scenes/SampleScene.unity";
    private const string Folder = "Assets/Sprites/";

    private struct LayerDef
    {
        public string file;
        public int order;
        public float factor;

        public LayerDef(string file, int order, float factor)
        {
            this.file = file;
            this.order = order;
            this.factor = factor;
        }
    }

    [MenuItem("Tools/Crear Fondo Parallax")]
    public static void CreateParallax()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
            scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        GameObject old = GameObject.Find("Background");
        if (old != null)
            Object.DestroyImmediate(old);

        Camera cam = Camera.main;
        if (cam == null)
        {
            Debug.LogError("No hay Main Camera en la escena.");
            return;
        }

        LayerDef[] layers =
        {
            new LayerDef("Background_Sky.png", -100, 0.1f),
            new LayerDef("Background_HillsFar.png", -99, 0.3f),
            new LayerDef("Background_HillsNear.png", -98, 0.6f),
        };

        GameObject root = new GameObject("Background");

        foreach (LayerDef def in layers)
        {
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Folder + def.file);
            if (sprite == null)
            {
                Debug.LogError("No se encontró " + def.file);
                continue;
            }

            GameObject go = new GameObject(def.file.Replace(".png", ""));
            go.transform.SetParent(root.transform);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = def.order;

            float halfH = cam.orthographicSize;
            float halfW = halfH * cam.aspect;
            Vector2 size = sprite.bounds.size;
            float scale = Mathf.Max((2f * halfW) / size.x, (2f * halfH) / size.y) * 1.1f;

            go.transform.position = new Vector3(cam.transform.position.x, cam.transform.position.y, 0f);
            go.transform.localScale = new Vector3(scale, scale, 1f);

            ParallaxLayer pl = go.AddComponent<ParallaxLayer>();
            pl.SetTarget(cam.transform);
            pl.SetFactor(def.factor);
            pl.CacheStart();
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("Fondo con parallax creado.");
    }
}
