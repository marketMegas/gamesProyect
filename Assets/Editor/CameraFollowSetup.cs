using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class CameraFollowSetup
{
    private const string ScenePath = "Assets/Scenes/SampleScene.unity";

    [MenuItem("Tools/Crear Camara Follow")]
    public static void CreateCameraFollow()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
            scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        Camera cam = Camera.main;
        if (cam == null)
        {
            Debug.LogError("No hay Main Camera en la escena.");
            return;
        }

        GameObject character = FindCharacter();
        if (character == null)
        {
            Debug.LogError("No se encontró el personaje (sprite Idle_1).");
            return;
        }

        CameraFollow follow = cam.GetComponent<CameraFollow>();
        if (follow == null)
            follow = cam.gameObject.AddComponent<CameraFollow>();
        follow.SetTarget(character.transform);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("Camera Follow configurada.");
    }

    private static GameObject FindCharacter()
    {
        foreach (GameObject go in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
        {
            foreach (SpriteRenderer sr in go.GetComponentsInChildren<SpriteRenderer>())
            {
                if (sr.sprite != null && sr.sprite.name.StartsWith("Idle_1"))
                    return go;
            }
        }
        return null;
    }
}
