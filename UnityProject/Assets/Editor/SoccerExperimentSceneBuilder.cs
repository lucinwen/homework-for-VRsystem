#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 一键生成可运行的足球传球与 AI 追球演示场景。
/// 菜单：Tools / Soccer Experiment / Build Demo Scene
/// 生成的是可运行的基础几何体版本；导入素材后可替换球员与球模型。
/// </summary>
public static class SoccerExperimentSceneBuilder
{
    private static Material MakeMaterial(string name, Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material m = new Material(shader);
        m.name = name;
        m.color = color;
        return m;
    }

    [MenuItem("Tools/Soccer Experiment/Build Demo Scene")]
    public static void Build()
    {
        if (!EditorUtility.DisplayDialog("Build Soccer Demo",
            "将创建新场景并生成足球场、球员 A/B、足球、球门、摄像机和灯光。继续？",
            "Build", "Cancel")) return;

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Material grass = MakeMaterial("Pitch Green", new Color(0.12f, 0.38f, 0.19f));
        Material white = MakeMaterial("Line White", Color.white);
        Material blue = MakeMaterial("Player A Blue", new Color(0.08f, 0.25f, 0.85f));
        Material red = MakeMaterial("Player B Red", new Color(0.85f, 0.12f, 0.10f));
        Material ballMat = MakeMaterial("Ball White", new Color(0.95f, 0.95f, 0.92f));
        Material goalMat = MakeMaterial("Goal", new Color(0.88f, 0.88f, 0.88f));

        GameObject pitch = GameObject.CreatePrimitive(PrimitiveType.Cube);
        pitch.name = "SoccerPitch";
        pitch.transform.position = new Vector3(0, -0.25f, 0);
        pitch.transform.localScale = new Vector3(36f, 0.5f, 22f);
        pitch.GetComponent<Renderer>().sharedMaterial = grass;

        // 场地边线、中线与中圈
        CreateLine("Touchline_North", new Vector3(0, 0.012f, 10.7f), new Vector3(36f, 0.025f, 0.12f), white);
        CreateLine("Touchline_South", new Vector3(0, 0.012f, -10.7f), new Vector3(36f, 0.025f, 0.12f), white);
        CreateLine("GoalLine_Left", new Vector3(-17.9f, 0.012f, 0), new Vector3(0.12f, 0.025f, 21.4f), white);
        CreateLine("GoalLine_Right", new Vector3(17.9f, 0.012f, 0), new Vector3(0.12f, 0.025f, 21.4f), white);
        CreateLine("HalfwayLine", new Vector3(0, 0.014f, 0), new Vector3(0.10f, 0.028f, 21.4f), white);
        CreateLine("CenterCircle_Top", new Vector3(0, 0.02f, 3f), new Vector3(6f, 0.03f, 0.08f), white);
        CreateLine("CenterCircle_Bottom", new Vector3(0, 0.02f, -3f), new Vector3(6f, 0.03f, 0.08f), white);
        CreateLine("CenterCircle_Left", new Vector3(-3f, 0.02f, 0), new Vector3(0.08f, 0.03f, 6f), white);
        CreateLine("CenterCircle_Right", new Vector3(3f, 0.02f, 0), new Vector3(0.08f, 0.03f, 6f), white);

        CreateGoal("Goal_Left", -17.2f, goalMat);
        CreateGoal("Goal_Right", 17.2f, goalMat);

        GameObject playerA = CreatePlayer("Player_A_Kicker", new Vector3(-8f, 0.9f, -1.5f), blue);
        playerA.transform.rotation = Quaternion.LookRotation(Vector3.right);
        CharacterController ccA = playerA.AddComponent<CharacterController>();
        ccA.height = 1.8f; ccA.radius = 0.38f; ccA.center = new Vector3(0, 0, 0);
        AILocomotion moveA = playerA.AddComponent<AILocomotion>();
        moveA.maxSpeed = 5f; moveA.isPlanar = true;

        GameObject foot = new GameObject("FootCollider");
        foot.transform.SetParent(playerA.transform, false);
        foot.transform.localPosition = new Vector3(0.35f, -0.55f, 0.05f);
        SphereCollider footTrigger = foot.AddComponent<SphereCollider>();
        footTrigger.isTrigger = true; footTrigger.radius = 0.28f;
        FootTriggerShoot shoot = foot.AddComponent<FootTriggerShoot>();
        shoot.kickSpeed = 15f; shoot.kickRange = 1.45f; shoot.allowKeyboardInput = true;

        GameObject playerB = CreatePlayer("Player_B_Receiver", new Vector3(4.5f, 0.9f, 3.8f), red);
        playerB.transform.rotation = Quaternion.LookRotation(Vector3.left);
        CharacterController ccB = playerB.AddComponent<CharacterController>();
        ccB.height = 1.8f; ccB.radius = 0.38f; ccB.center = Vector3.zero;
        AILocomotion moveB = playerB.AddComponent<AILocomotion>();
        moveB.maxSpeed = 9f; moveB.maxForce = 36f; moveB.mass = 1f; moveB.isPlanar = true;
        moveB.computeInterval = 0.04f;

        GameObject hold = new GameObject("BallHoldPoint");
        hold.transform.SetParent(playerB.transform, false);
        hold.transform.localPosition = new Vector3(0.65f, -0.35f, 0.15f);

        EnsureTagExists("Ball");
        GameObject ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ball.name = "SoccerBall";
        ball.tag = "Ball";
        ball.transform.position = new Vector3(-6.4f, 0.35f, -1.5f);
        ball.transform.localScale = Vector3.one * 0.7f;
        ball.GetComponent<Renderer>().sharedMaterial = ballMat;
        SphereCollider ballCollider = ball.GetComponent<SphereCollider>();
        ballCollider.material = new PhysicMaterial("SoccerBallPhysic")
        {
            dynamicFriction = 0.35f,
            staticFriction = 0.4f,
            bounciness = 0.25f
        };
        Rigidbody rb = ball.AddComponent<Rigidbody>();
        rb.mass = 0.45f;
        rb.drag = 0.4f;
        rb.angularDrag = 0.05f;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        ball.AddComponent<BallVehicle>();

        SteeringForPursuit pursuit = playerB.AddComponent<SteeringForPursuit>();
        pursuit.target = ball;
        pursuit.isPlanar = true;
        SoccerReceiveController receiver = playerB.AddComponent<SoccerReceiveController>();
        receiver.ball = ball;
        receiver.holdPoint = hold.transform;
        receiver.catchRadius = 1.15f;

        GameObject managerObject = new GameObject("SoccerExperimentManager");
        SoccerExperimentManager manager = managerObject.AddComponent<SoccerExperimentManager>();
        manager.playerA = playerA.transform; manager.playerB = playerB.transform; manager.ball = ball.transform;
        manager.kicker = shoot; manager.receiver = receiver;

        GameObject cameraObject = new GameObject("Main Camera");
        Camera cam = cameraObject.AddComponent<Camera>();
        cam.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0, 23f, -27f);
        cameraObject.transform.rotation = Quaternion.LookRotation(new Vector3(0, -0.62f, 0.78f));
        cam.orthographic = true;
        cam.orthographicSize = 13f;
        cameraObject.AddComponent<AudioListener>();

        GameObject lightObject = new GameObject("Directional Light");
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.15f;
        lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        GameObject instructions = new GameObject("DemoInstructions");
        instructions.AddComponent<SoccerDemoReadmeMarker>();

        EditorSceneManager.SaveScene(scene, "Assets/SoccerExperiment.unity");
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Scene Created",
            "已生成 Assets/SoccerExperiment.unity。Play 后选中 FootCollider，或直接按 Space 踢球；球员 B 将预测追球并接球停球；按 R 复位重演。", "OK");
    }

    private static void CreateLine(string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject line = GameObject.CreatePrimitive(PrimitiveType.Cube);
        line.name = name;
        line.transform.position = position;
        line.transform.localScale = scale;
        line.GetComponent<Renderer>().sharedMaterial = material;
        Collider lineCollider = line.GetComponent<Collider>();
        if (lineCollider != null) Object.DestroyImmediate(lineCollider);
    }

    private static void CreateGoal(string name, float x, Material material)
    {
        GameObject goal = new GameObject(name);
        CreateGoalPart(goal.transform, "Crossbar", new Vector3(x, 2.1f, 0), new Vector3(0.18f, 0.16f, 5.5f), material);
        CreateGoalPart(goal.transform, "Post_N", new Vector3(x, 1.05f, 2.7f), new Vector3(0.18f, 2.1f, 0.18f), material);
        CreateGoalPart(goal.transform, "Post_S", new Vector3(x, 1.05f, -2.7f), new Vector3(0.18f, 2.1f, 0.18f), material);
    }

    private static void CreateGoalPart(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = name; part.transform.SetParent(parent);
        part.transform.position = pos; part.transform.localScale = scale;
        part.GetComponent<Renderer>().sharedMaterial = mat;
    }

    private static GameObject CreatePlayer(string name, Vector3 position, Material material)
    {
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = name;
        player.transform.position = position;
        player.GetComponent<Renderer>().sharedMaterial = material;
        Collider primitiveCollider = player.GetComponent<Collider>();
        if (primitiveCollider != null) primitiveCollider.enabled = false;
        return player;
    }

    private static void EnsureTagExists(string tagName)
    {
        SerializedObject tagManager = new SerializedObject(
            AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tags = tagManager.FindProperty("tags");
        for (int i = 0; i < tags.arraySize; i++)
            if (tags.GetArrayElementAtIndex(i).stringValue == tagName) return;
        tags.InsertArrayElementAtIndex(tags.arraySize);
        tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tagName;
        tagManager.ApplyModifiedProperties();
    }
}
#endif
