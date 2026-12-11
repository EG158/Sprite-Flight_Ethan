using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// One-time setup for the 3.1.2.1 and 3.1.2.2 activities.
[InitializeOnLoad]
public static class SpriteFlightAssignmentSetup
{
    private const string ScenePath = "Assets/Scenes/MyGame.unity";
    private const string PrefabPath = "Assets/Prefabs/Obstacle.prefab";
    private const string MaterialPath = "Assets/Materials/PhysMat_Bouncy.physicsMaterial2D";

    static SpriteFlightAssignmentSetup() { EditorApplication.delayCall += TrySetup; }

    [MenuItem("Tools/Sprite Flight/Complete obstacle setup")]
    public static void TrySetup()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) {
            Debug.LogWarning("Sprite Flight setup: exit Play mode, then select Tools > Sprite Flight > Complete obstacle setup.");
            return;
        }
        // Never rerun automatically over a scene already set up by the student.
        if (AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath) != null) return;
        Scene scene = SceneManager.GetSceneByPath(ScenePath);
        bool opened = !scene.IsValid() || !scene.isLoaded;
        if (opened) scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
        if (!scene.IsValid() || !scene.isLoaded) { Debug.LogError("Sprite Flight setup: could not open MyGame scene."); return; }
        bool wasDirty = scene.isDirty;
        GameObject obstacle = null, borders = null;
        foreach (var root in scene.GetRootGameObjects()) {
            if (root.name == "Obstacle") obstacle = root;
            if (root.name == "Borders") borders = root;
        }
        if (!obstacle || !borders || borders.transform.childCount != 4) {
            Debug.LogError("Sprite Flight setup: expected an Obstacle and four children under Borders; no changes made.");
            if (opened) EditorSceneManager.CloseScene(scene, true);
            return;
        }
        EnsureFolder("Materials"); EnsureFolder("Prefabs");
        var mat = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(MaterialPath);
        if (!mat) { mat = new PhysicsMaterial2D("PhysMat_Bouncy"); AssetDatabase.CreateAsset(mat, MaterialPath); }
        mat.bounciness = 1f;
        mat.friction = 0f;
        EditorUtility.SetDirty(mat);
        foreach (Transform border in borders.transform)
            if (!border.GetComponent<BoxCollider2D>()) border.gameObject.AddComponent<BoxCollider2D>();
        var body = obstacle.GetComponent<Rigidbody2D>();
        if (!body) body = obstacle.AddComponent<Rigidbody2D>();
        body.gravityScale = 1f;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        var collider = obstacle.GetComponent<PolygonCollider2D>();
        if (!collider) collider = obstacle.AddComponent<PolygonCollider2D>();
        collider.sharedMaterial = mat;
        if (!obstacle.GetComponent<ObstacleController>()) obstacle.AddComponent<ObstacleController>();
        var prefab = PrefabUtility.SaveAsPrefabAssetAndConnect(obstacle, PrefabPath, InteractionMode.AutomatedAction);
        if (!prefab) { Debug.LogError("Sprite Flight setup: could not create prefab. Scene was not saved."); return; }
        var group = new GameObject("Obstacles");
        SceneManager.MoveGameObjectToScene(group, scene);
        obstacle.transform.SetParent(group.transform, true);
        var positions = new[] { new Vector3(-4f, 2f, 0), new Vector3(4f, 3f, 0) };
        for (int i = 0; i < positions.Length; i++) {
            var copy = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            copy.name = "Obstacle (" + (i + 1) + ")";
            copy.transform.SetParent(group.transform, false);
            copy.transform.position = positions[i];
            copy.transform.rotation = Quaternion.Euler(0, 0, 25f * (i + 1));
        }
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(scene);
        if (!wasDirty && !EditorSceneManager.SaveScene(scene)) { Debug.LogError("Sprite Flight setup: could not save scene."); return; }
        if (wasDirty) Debug.LogWarning("Sprite Flight setup: the scene had unsaved changes, so please save MyGame.");
        Debug.Log("Sprite Flight setup completed: three Obstacle prefab instances, bouncy material, physics, and border colliders.");
        if (opened && !wasDirty) EditorSceneManager.CloseScene(scene, true);
    }
    private static void EnsureFolder(string name)
    {
        if (!AssetDatabase.IsValidFolder("Assets/" + name)) AssetDatabase.CreateFolder("Assets", name);
    }
}
