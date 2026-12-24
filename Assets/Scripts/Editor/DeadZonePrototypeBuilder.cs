#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.IO;

public static class DeadZonePrototypeBuilder
{
    [MenuItem("Tools/DEAD ZONE/Build Prototype Scene")]
    public static void Build()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "Prototype_Ground";
        floor.transform.localScale = new Vector3(8, 1, 8);

        for (int i = 0; i < 12; i++)
        {
            GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = "Ruined_Wall_" + i;
            block.transform.position = new Vector3((i % 4) * 5 - 7.5f, 1, (i / 4) * 6 - 7);
            block.transform.localScale = new Vector3(2.5f, 2, 0.6f);
        }

        GameObject player = new GameObject("Player");
        player.transform.position = new Vector3(0, 1, -8);
        CharacterController cc = player.AddComponent<CharacterController>();
        cc.height = 2f;
        GameObject cam = new GameObject("PlayerCamera");
        cam.transform.SetParent(player.transform);
        cam.transform.localPosition = new Vector3(0, 0.65f, 0);
        Camera camera = cam.AddComponent<Camera>();
        cam.AddComponent<AudioListener>();
        MobilePlayerController controller = player.AddComponent<MobilePlayerController>();
        controller.cameraPivot = cam.transform;
        player.AddComponent<Health>();

        GameObject light = new GameObject("Atmosphere_Light");
        Light l = light.AddComponent<Light>();
        l.type = LightType.Directional;
        l.intensity = 0.65f;
        light.transform.rotation = Quaternion.Euler(45, -30, 0);

        GameObject zombie = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        zombie.name = "Zombie_Prototype";
        zombie.transform.position = new Vector3(0, 1, 7);
        NavMeshAgent agent = zombie.AddComponent<NavMeshAgent>();
        agent.speed = 2.2f;
        zombie.AddComponent<Health>();
        ZombieAI ai = zombie.AddComponent<ZombieAI>();
        ai.target = player.transform;

        GameObject weapon = new GameObject("WeaponSystem");
        WeaponController wc = weapon.AddComponent<WeaponController>();
        wc.aimCamera = camera;

        GameObject canvasObject = new GameObject("MobileUI");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObject.AddComponent<CanvasScaler>();
        canvasObject.AddComponent<GraphicRaycaster>();

        CreateButton(canvas.transform, "FIRE", new Vector2(0.82f, 0.22f), wc, MobileButtonInput.ActionType.Fire);
        CreateButton(canvas.transform, "RELOAD", new Vector2(0.82f, 0.10f), wc, MobileButtonInput.ActionType.Reload);

        string dir = "Assets/Scenes";
        if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
        EditorSceneManager.SaveScene(scene, dir + "/DeadZone_Prototype.unity");
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("DEAD ZONE", "Prototype scene created. Note: bake a NavMesh before testing zombie navigation, and add a proper mobile joystick/look-area UI.", "OK");
    }

    static void CreateButton(Transform parent, string label, Vector2 anchor, WeaponController weapon, MobileButtonInput.ActionType type)
    {
        GameObject go = new GameObject(label, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchor; rt.anchorMax = anchor; rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero; rt.sizeDelta = new Vector2(150, 70);
        Image img = go.GetComponent<Image>(); img.color = new Color(0.15f, 0.15f, 0.15f, 0.8f);
        GameObject textGo = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        textGo.transform.SetParent(go.transform, false);
        RectTransform tr = textGo.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
        Text text = textGo.GetComponent<Text>(); text.text = label; text.alignment = TextAnchor.MiddleCenter; text.color = Color.white; text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        MobileButtonInput input = go.AddComponent<MobileButtonInput>(); input.weapon = weapon; input.action = type;
    }
}
#endif
