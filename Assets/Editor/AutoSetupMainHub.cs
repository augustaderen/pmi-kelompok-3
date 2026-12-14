using TangkapBuah;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class AutoSetupMainHub
{
    private const string MainHubScenePath = "Assets/MainHub/MainHub.unity";
    private const string HubBgPath = "Assets/MainHub/hub_background.jpg";
    private const string TangkapBuahScenePath = "Assets/Game1_TangkapBuah/Scenes/MainGame.unity";

    [MenuItem("Tools/Build MainHub")]
    public static void BuildMainHub()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Main Camera
        GameObject camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        Camera cam = camObj.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5f;
        cam.backgroundColor = new Color(0.12f, 0.16f, 0.24f, 1f);
        camObj.transform.position = new Vector3(0f, 0f, -10f);
        camObj.AddComponent<AudioListener>();

        // EventSystem
        GameObject eventSysObj = new GameObject("EventSystem");
        eventSysObj.AddComponent<EventSystem>();
        eventSysObj.AddComponent<StandaloneInputModule>();

        // Canvas
        GameObject canvasObj = new GameObject("Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObj.AddComponent<GraphicRaycaster>();

        HubManager hubManager = canvasObj.AddComponent<HubManager>();

        // Background Image (full screen)
        TextureImporter bgImporter = AssetImporter.GetAtPath(HubBgPath) as TextureImporter;
        if (bgImporter != null && bgImporter.textureType != TextureImporterType.Sprite)
        {
            bgImporter.textureType = TextureImporterType.Sprite;
            bgImporter.SaveAndReimport();
        }
        GameObject bgObj = new GameObject("HubBackground");
        bgObj.transform.SetParent(canvasObj.transform, false);
        Image bgImg = bgObj.AddComponent<Image>();
        bgImg.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(HubBgPath);
        RectTransform bgRt = bgObj.GetComponent<RectTransform>();
        bgRt.anchorMin = Vector2.zero;
        bgRt.anchorMax = Vector2.one;
        bgRt.offsetMin = Vector2.zero;
        bgRt.offsetMax = Vector2.zero;

        // 3 Transparent Clickable Buttons aligned over the background image buttons
        CreateTransparentGameButton("Btn_TangkapBuah", canvasObj.transform, new Vector2(0, -10), new Vector2(560, 100), hubManager, "MainGame");
        CreateTransparentGameButton("Btn_Flipped", canvasObj.transform, new Vector2(0, -135), new Vector2(560, 100), hubManager, "Flipped");
        CreateTransparentGameButton("Btn_LintasanNeon", canvasObj.transform, new Vector2(0, -260), new Vector2(560, 100), hubManager, "LintasanNeon");

        EditorSceneManager.SaveScene(scene, MainHubScenePath);

        // Set Build Settings: MainHub at index 0, MainGame at index 1
        List<EditorBuildSettingsScene> buildScenes = new List<EditorBuildSettingsScene>
        {
            new EditorBuildSettingsScene(MainHubScenePath, true)
        };
        if (System.IO.File.Exists(TangkapBuahScenePath))
        {
            buildScenes.Add(new EditorBuildSettingsScene(TangkapBuahScenePath, true));
        }
        EditorBuildSettings.scenes = buildScenes.ToArray();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[AutoSetupMainHub] MainHub.unity berhasil dibuat!");
        EditorUtility.DisplayDialog("Selesai!", "MainHub.unity berhasil dibuat di Assets/MainHub/MainHub.unity!", "OK");
    }

    private static void CreateTMPText(string name, Transform parent, string text, float fontSize, Vector2 pos, Vector2 size, Color color)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = color;
        tmp.fontStyle = FontStyles.Bold;
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    private static void CreateGameButton(string name, Transform parent, string label, Vector2 pos, Color bgColor, HubManager hub, string sceneToLoad)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        Image img = go.AddComponent<Image>();
        img.color = bgColor;
        Button btn = go.AddComponent<Button>();
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(460, 100);

        CreateTMPText("Text", go.transform, label, 40, Vector2.zero, new Vector2(460, 100), Color.white);
        UnityEventTools.AddStringPersistentListener(btn.onClick, hub.OpenGame, sceneToLoad);
    }

    private static void CreateTransparentGameButton(string name, Transform parent, Vector2 pos, Vector2 size, HubManager hub, string sceneToLoad)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        Image img = go.AddComponent<Image>();
        img.color = new Color(0f, 0f, 0f, 0f);
        Button btn = go.AddComponent<Button>();
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        UnityEventTools.AddStringPersistentListener(btn.onClick, hub.OpenGame, sceneToLoad);
    }

    [MenuItem("Tools/Add Keluar Button to TangkapBuah")]
    public static void AddKeluarButtonToTangkapBuah()
    {
        Scene scene = EditorSceneManager.OpenScene(TangkapBuahScenePath, OpenSceneMode.Single);
        GameManager gm = Object.FindObjectOfType<GameManager>();
        if (gm == null)
        {
            Debug.LogError("[AutoSetupMainHub] GameManager tidak ditemukan di MainGame.unity!");
            return;
        }

        AddKeluarToPanel("MainMenuPanel", new Vector2(0, -230), gm);
        AddKeluarToPanel("PausePanel", new Vector2(0, -245), gm);
        AddKeluarToPanel("GameOverPanel", new Vector2(0, -260), gm);

        EditorSceneManager.SaveScene(scene, TangkapBuahScenePath);
        AssetDatabase.SaveAssets();
        Debug.Log("[AutoSetupMainHub] Tombol 'Keluar' berhasil ditambahkan ke MainGame.unity!");
        EditorUtility.DisplayDialog("Selesai!", "Tombol 'Keluar' berhasil ditambahkan ke MainGame.unity!", "OK");
    }

    private static void AddKeluarToPanel(string panelName, Vector2 pos, GameManager gm)
    {
        GameObject panel = GameObject.Find(panelName);
        if (panel == null) return;
        if (panel.transform.Find("KeluarButton") != null) return;

        GameObject go = new GameObject("KeluarButton");
        go.transform.SetParent(panel.transform, false);
        Image img = go.AddComponent<Image>();
        img.color = new Color(0.8f, 0.22f, 0.22f, 1f);
        Button btn = go.AddComponent<Button>();
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(360, 90);

        CreateTMPText("Text", go.transform, "Keluar", 40, Vector2.zero, new Vector2(360, 90), Color.white);
        UnityEventTools.AddPersistentListener(btn.onClick, gm.BackToHome);
    }
}


