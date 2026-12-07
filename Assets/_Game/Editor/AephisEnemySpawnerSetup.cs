#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public static class AephisEnemySpawnerSetup
{
    private const string EnemyPrefabPath = "Assets/_Game/Prefabs/Enemy.prefab";

    [MenuItem("Aephis/Enemy Spawning/Install or Update Spawner in Open Scene")]
    public static void Install()
    {
        Enemy prefab = PrepareEnemyPrefab();
        if (prefab == null)
        {
            Debug.LogError("Could not prepare Assets/_Game/Prefabs/Enemy.prefab. Check that the prefab exists.");
            return;
        }

        PlayerMovement playerMovement = Object.FindFirstObjectByType<PlayerMovement>();
        if (playerMovement == null)
        {
            Debug.LogError("No PlayerMovement was found in the open scene. Open Aephis and ensure the player instance is present, then run the installer again.");
            return;
        }

        GameObject spawnerObject = GameObject.Find("Enemy Spawner");
        if (spawnerObject == null)
            spawnerObject = new GameObject("Enemy Spawner");

        EnemySpawner spawner = spawnerObject.GetComponent<EnemySpawner>();
        if (spawner == null)
            spawner = Undo.AddComponent<EnemySpawner>(spawnerObject);

        SerializedObject serializedSpawner = new SerializedObject(spawner);
        serializedSpawner.FindProperty("_player").objectReferenceValue = playerMovement.transform;
        SerializedProperty prefabs = serializedSpawner.FindProperty("_enemyPrefabs");
        prefabs.arraySize = 1;
        prefabs.GetArrayElementAtIndex(0).objectReferenceValue = prefab;
        serializedSpawner.FindProperty("_initialSpawnInterval").floatValue = 4f;
        serializedSpawner.FindProperty("_minimumSpawnDistance").floatValue = 8f;
        serializedSpawner.FindProperty("_maximumSpawnDistance").floatValue = 13f;
        serializedSpawner.FindProperty("_maxActiveEnemies").intValue = 8;
        serializedSpawner.FindProperty("_blockingLayers").intValue = 0;
        serializedSpawner.ApplyModifiedProperties();

        Undo.RegisterCreatedObjectUndo(spawnerObject, "Install Aephis Enemy Spawner");
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Selection.activeGameObject = spawnerObject;
        Debug.Log("Aephis enemy spawning installed. Save the scene. Confirm the NavMesh is baked and assign an obstacle layer mask if you use one.");
    }

    private static Enemy PrepareEnemyPrefab()
    {
        GameObject root = PrefabUtility.LoadPrefabContents(EnemyPrefabPath);
        if (root == null)
            return null;

        try
        {
            if (root.GetComponent<NavMeshAgent>() == null)
                root.AddComponent<NavMeshAgent>();

            NavMeshAgent agent = root.GetComponent<NavMeshAgent>();
            agent.speed = 3f;
            agent.angularSpeed = 720f;
            agent.acceleration = 12f;
            agent.stoppingDistance = 1.2f;
            agent.radius = 0.4f;
            agent.height = 1.8f;
            agent.baseOffset = 0f;

            CapsuleCollider capsule = root.GetComponent<CapsuleCollider>();
            if (capsule == null)
                capsule = root.AddComponent<CapsuleCollider>();
            capsule.center = new Vector3(0f, 0.9f, 0f);
            capsule.radius = 0.4f;
            capsule.height = 1.8f;

            if (root.GetComponent<Health>() == null)
                root.AddComponent<Health>();
            if (root.GetComponent<Enemy>() == null)
                root.AddComponent<Enemy>();

            // The supplied Enemy prefab is an empty Transform. Add a simple visible placeholder
            // so the first play test has a visible enemy; replace this child with your enemy art later.
            bool hasRenderer = root.GetComponentInChildren<Renderer>() != null;
            if (!hasRenderer)
            {
                GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                visual.name = "Enemy Visual (replace with enemy model)";
                visual.transform.SetParent(root.transform, false);
                visual.transform.localPosition = new Vector3(0f, 0.9f, 0f);
                visual.transform.localScale = new Vector3(0.8f, 0.9f, 0.8f);
                Object.DestroyImmediate(visual.GetComponent<Collider>());
            }

            PrefabUtility.SaveAsPrefabAsset(root, EnemyPrefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }

        return AssetDatabase.LoadAssetAtPath<Enemy>(EnemyPrefabPath);
    }
}
#endif
