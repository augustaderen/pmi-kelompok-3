using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Flip.Managers;
using Flip.UI;

namespace Flip.Editor
{
    [InitializeOnLoad]
    public static class FlipUIAndAudioBuilder
    {
        static FlipUIAndAudioBuilder()
        {
            EditorApplication.delayCall += () =>
            {
                if (!System.IO.File.Exists("Assets/Game2_Flipped/Scenes/Flipped.unity"))
                    BuildMainMenu();
                if (!System.IO.File.Exists("Assets/Game2_Flipped/Scenes/GameComplete.unity"))
                    BuildGameComplete();
                if (!System.IO.File.Exists("Assets/Game2_Flipped/Prefabs/UI/HUD.prefab"))
                    BuildHUDPrefab();
                if (!System.IO.File.Exists("Assets/Game2_Flipped/Prefabs/Managers/AudioManager.prefab"))
                    BuildAudioManagerPrefab();
            };
        }

        [MenuItem("FLIP/Build UI & Audio")]
        public static void BuildAll()
        {
            BuildDeveloperSettingsPrefab();
            BuildAudioManagerPrefab();
            BuildHUDPrefab();
            BuildMainMenu();
            BuildGameComplete();
        }

        private static void BuildDeveloperSettingsPrefab()
        {
            System.IO.Directory.CreateDirectory("Assets/Game2_Flipped/Prefabs/Managers");
            var go = new GameObject("DeveloperSettings");
            go.AddComponent<DeveloperSettings>();
            PrefabUtility.SaveAsPrefabAsset(go, "Assets/Game2_Flipped/Prefabs/Managers/DeveloperSettings.prefab");
            Object.DestroyImmediate(go);
        }

        private static Sprite[] LoadCharacterSprites()
        {
            return new[]
            {
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Game2_Flipped/Sprites/Characters/player_robot.png"),
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Game2_Flipped/Sprites/Characters/player_engineer.png"),
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Game2_Flipped/Sprites/Characters/player_cyber.png")
            };
        }

        private static void BuildAudioManagerPrefab()
        {
            System.IO.Directory.CreateDirectory("Assets/Game2_Flipped/Prefabs/Managers");
            var go = new GameObject("AudioManager");
            var musicSrc = go.AddComponent<AudioSource>();
            musicSrc.volume = 0.5f;
            musicSrc.loop = true;

            var sfxSrc = go.AddComponent<AudioSource>();
            sfxSrc.volume = 0.8f;

            var am = go.AddComponent<AudioManager>();
            var so = new SerializedObject(am);
            so.FindProperty("musicSource").objectReferenceValue = musicSrc;
            so.FindProperty("sfxSource").objectReferenceValue = sfxSrc;
            so.FindProperty("titleMusic").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Game2_Flipped/Audio/Music/TitleScreen.wav");
            so.FindProperty("level1Music").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Game2_Flipped/Audio/Music/Level1.wav");
            so.FindProperty("level2Music").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Game2_Flipped/Audio/Music/Level2.wav");
            so.FindProperty("level3Music").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Game2_Flipped/Audio/Music/Level3.wav");
            so.FindProperty("endingMusic").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Game2_Flipped/Audio/Music/Ending.wav");
            so.FindProperty("jumpSfx").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Game2_Flipped/Audio/SFX/sfx_jump.wav");
            so.FindProperty("landSfx").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Game2_Flipped/Audio/SFX/sfx_land.wav");
            so.FindProperty("flipSfx").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Game2_Flipped/Audio/SFX/sfx_flip.wav");
            so.FindProperty("coinSfx").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Game2_Flipped/Audio/SFX/sfx_coin.wav");
            so.FindProperty("deathSfx").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Game2_Flipped/Audio/SFX/sfx_death.wav");
            so.FindProperty("batHitSfx").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Game2_Flipped/Audio/SFX/sfx_bat_hit.wav");
            so.FindProperty("winSfx").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Game2_Flipped/Audio/SFX/sfx_win.wav");
            so.FindProperty("clickSfx").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Game2_Flipped/Audio/SFX/sfx_click.wav");
            so.ApplyModifiedPropertiesWithoutUndo();

            PrefabUtility.SaveAsPrefabAsset(go, "Assets/Game2_Flipped/Prefabs/Managers/AudioManager.prefab");
            Object.DestroyImmediate(go);
        }

        public static void BuildHUDPrefab()
        {
            var canvasGo = CreateCanvas("HUDCanvas");
            var hud = canvasGo.AddComponent<HUDController>();
            var pauseMgr = canvasGo.AddComponent<PauseManager>();
            var settingsCtrl = canvasGo.AddComponent<AudioSettingsUI>();

            var fullHeart = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Game2_Flipped/Sprites/UI/heart_full.png");
            var emptyHeart = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Game2_Flipped/Sprites/UI/heart_empty.png");

            var hearts = new Image[3];
            for (int i = 0; i < 3; i++)
            {
                var hGo = new GameObject($"Heart{i + 1}");
                hGo.transform.SetParent(canvasGo.transform, false);
                var img = hGo.AddComponent<Image>();
                img.sprite = fullHeart;
                var hrt = hGo.GetComponent<RectTransform>();
                hrt.anchorMin = new Vector2(0, 1);
                hrt.anchorMax = new Vector2(0, 1);
                hrt.pivot = new Vector2(0, 1);
                hrt.sizeDelta = new Vector2(48, 48);
                hrt.anchoredPosition = new Vector2(40 + i * 56, -24);
                hearts[i] = img;
            }

            var coinText = CreateText(canvasGo.transform, "CoinText", "COINS: 0/0", 36, new Vector2(40, -86), TextAnchor.UpperLeft);
            var rt = coinText.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = new Vector2(40, -86);

            var controlsText = CreateText(canvasGo.transform, "ControlsText", "A/D: Move | Space: Jump | Auto-Flip: 5s | ESC/P: Pause", 20, new Vector2(0, -30), TextAnchor.UpperCenter);
            var crt = controlsText.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0.5f, 1);
            crt.anchorMax = new Vector2(0.5f, 1);
            crt.anchoredPosition = new Vector2(0, -30);
            crt.sizeDelta = new Vector2(820, 40);

            var feedbackText = CreateText(canvasGo.transform, "FeedbackText", "", 28, new Vector2(0, -82), TextAnchor.UpperCenter, new Color(0.98f, 0.8f, 0.08f, 1f));
            var frt = feedbackText.GetComponent<RectTransform>();
            frt.anchorMin = new Vector2(0.5f, 1);
            frt.anchorMax = new Vector2(0.5f, 1);
            frt.anchoredPosition = new Vector2(0, -82);
            frt.sizeDelta = new Vector2(900, 46);

            var so = new SerializedObject(hud);
            so.FindProperty("coinText").objectReferenceValue = coinText;
            so.FindProperty("feedbackText").objectReferenceValue = feedbackText;
            so.FindProperty("fullHeartSprite").objectReferenceValue = fullHeart;
            so.FindProperty("emptyHeartSprite").objectReferenceValue = emptyHeart;
            var heartsProp = so.FindProperty("heartImages");
            heartsProp.arraySize = 3;
            for (int i = 0; i < 3; i++)
                heartsProp.GetArrayElementAtIndex(i).objectReferenceValue = hearts[i];
            so.ApplyModifiedPropertiesWithoutUndo();

            // Pause Panel (RESUME, SETTINGS, MAIN MENU, MAIN HUB)
            var pausePanel = CreatePanel(canvasGo.transform, "PausePanel", new Vector2(460, 460), Vector2.zero);
            CreateText(pausePanel.transform, "PausedTitle", "PAUSED", 48, new Vector2(0, 165), TextAnchor.MiddleCenter);

            var resumeBtn = CreateButton(pausePanel.transform, "ResumeButton", "RESUME", new Vector2(0, 75));
            UnityEventTools.AddPersistentListener(resumeBtn.onClick, pauseMgr.ResumeGame);

            var settingsBtn = CreateButton(pausePanel.transform, "PauseSettingsButton", "SETTINGS", new Vector2(0, -10));
            UnityEventTools.AddPersistentListener(settingsBtn.onClick, pauseMgr.OpenSettings);

            var menuBtn = CreateButton(pausePanel.transform, "PauseMainMenuButton", "MAIN MENU", new Vector2(0, -95));
            UnityEventTools.AddPersistentListener(menuBtn.onClick, pauseMgr.ShowMainMenuConfirm);

            var hubBtn = CreateButton(pausePanel.transform, "PauseMainHubButton", "MAIN HUB", new Vector2(0, -180));
            UnityEventTools.AddPersistentListener(hubBtn.onClick, pauseMgr.BackToMainHub);

            // Main Menu Confirm Panel
            var mainMenuConfirm = CreatePanel(canvasGo.transform, "MainMenuConfirmPanel", new Vector2(560, 270), Vector2.zero);
            var confirmTxt = CreateText(mainMenuConfirm.transform, "ConfirmLabel", "Return to Main Menu?\nYour current level progress may be lost.", 26, new Vector2(0, 55), TextAnchor.MiddleCenter);
            confirmTxt.GetComponent<RectTransform>().sizeDelta = new Vector2(500, 110);
            var yesBtn = CreateButton(mainMenuConfirm.transform, "YesButton", "YES", new Vector2(-105, -60), new Vector2(160, 54));
            var noBtn = CreateButton(mainMenuConfirm.transform, "NoButton", "NO", new Vector2(105, -60), new Vector2(160, 54));
            UnityEventTools.AddPersistentListener(yesBtn.onClick, pauseMgr.ConfirmMainMenu);
            UnityEventTools.AddPersistentListener(noBtn.onClick, pauseMgr.CancelMainMenu);
            mainMenuConfirm.SetActive(false);

            // Shared Audio Settings Panel (returns to PausePanel)
            CreateSettingsPanel(canvasGo.transform, settingsCtrl, pausePanel, Vector2.zero);
            pausePanel.SetActive(false);

            var pSo = new SerializedObject(pauseMgr);
            pSo.FindProperty("pausePanel").objectReferenceValue = pausePanel;
            pSo.FindProperty("mainMenuConfirmPanel").objectReferenceValue = mainMenuConfirm;
            pSo.FindProperty("audioSettings").objectReferenceValue = settingsCtrl;
            pSo.ApplyModifiedPropertiesWithoutUndo();

            PrefabUtility.SaveAsPrefabAsset(canvasGo, "Assets/Game2_Flipped/Prefabs/UI/HUD.prefab");
            Object.DestroyImmediate(canvasGo);
        }

        private static void BuildMainMenu()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera(new Color(0.078f, 0.094f, 0.118f, 1f));
            CreateEventSystem();

            var dsPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game2_Flipped/Prefabs/Managers/DeveloperSettings.prefab");
            if (dsPrefab != null) PrefabUtility.InstantiatePrefab(dsPrefab);

            var gm = new GameObject("GameManager");
            gm.AddComponent<GameManager>();

            var amPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game2_Flipped/Prefabs/Managers/AudioManager.prefab");
            if (amPrefab != null) PrefabUtility.InstantiatePrefab(amPrefab);

            var canvas = CreateCanvas("MainMenuCanvas");
            var ctrl = canvas.AddComponent<MainMenuController>();
            var settingsCtrl = canvas.AddComponent<AudioSettingsUI>();
            var charCtrl = canvas.AddComponent<CharacterSelectionUI>();
            var charSprites = LoadCharacterSprites();

            // Tiled Factory Background UI
            var bgGo = new GameObject("FactoryBG", typeof(RectTransform));
            bgGo.transform.SetParent(canvas.transform, false);
            var bgImg = bgGo.AddComponent<RawImage>();
            bgImg.texture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Game2_Flipped/Sprites/Backgrounds/factory_bg.png");
            bgImg.uvRect = new Rect(0, 0, 12, 7);
            bgImg.color = new Color(0.65f, 0.65f, 0.7f, 1f);
            var bgRt = bgGo.GetComponent<RectTransform>();
            bgRt.anchorMin = Vector2.zero;
            bgRt.anchorMax = Vector2.one;
            bgRt.offsetMin = Vector2.zero;
            bgRt.offsetMax = Vector2.zero;

            CreateText(canvas.transform, "TitleText", "FLIP", 92, new Vector2(0, 290), TextAnchor.MiddleCenter);
            CreateText(canvas.transform, "SubtitleText", "THE UPSIDE DOWN FACTORY", 34, new Vector2(0, 215), TextAnchor.MiddleCenter, new Color(0.98f, 0.8f, 0.08f, 1f));

            // Mascot Character Preview
            var mascotGo = new GameObject("MascotPreview", typeof(RectTransform));
            mascotGo.transform.SetParent(canvas.transform, false);
            var mascotImg = mascotGo.AddComponent<Image>();
            mascotImg.sprite = charSprites[0];
            mascotImg.preserveAspect = true;
            var mascotRt = mascotGo.GetComponent<RectTransform>();
            mascotRt.sizeDelta = new Vector2(96, 96);
            mascotRt.anchoredPosition = new Vector2(-360, -40);

            // Main Buttons Panel
            var mainPanel = new GameObject("MainButtonsPanel", typeof(RectTransform));
            mainPanel.transform.SetParent(canvas.transform, false);
            var mainRt = mainPanel.GetComponent<RectTransform>();
            mainRt.anchorMin = Vector2.zero;
            mainRt.anchorMax = Vector2.one;
            mainRt.offsetMin = Vector2.zero;
            mainRt.offsetMax = Vector2.zero;

            var startBtn = CreateButton(mainPanel.transform, "StartButton", "START", new Vector2(0, 95));
            UnityEventTools.AddPersistentListener(startBtn.onClick, ctrl.PlayGame);

            var charBtn = CreateButton(mainPanel.transform, "CharacterButton", "CHARACTER", new Vector2(0, 15));
            UnityEventTools.AddPersistentListener(charBtn.onClick, charCtrl.OpenCharacterPanel);

            var settingsBtn = CreateButton(mainPanel.transform, "SettingsButton", "SETTINGS", new Vector2(0, -65));
            UnityEventTools.AddPersistentListener(settingsBtn.onClick, settingsCtrl.OpenSettings);

            var hubBtn = CreateButton(mainPanel.transform, "MainHubButton", "MAIN HUB", new Vector2(0, -145));
            UnityEventTools.AddPersistentListener(hubBtn.onClick, ctrl.BackToMainHub);

            var exitBtn = CreateButton(mainPanel.transform, "ExitButton", "EXIT", new Vector2(0, -225));
            UnityEventTools.AddPersistentListener(exitBtn.onClick, ctrl.ShowExitConfirm);

            // Exit Confirm Panel
            var exitConfirm = CreatePanel(canvas.transform, "ExitConfirmPanel", new Vector2(460, 240), new Vector2(0, -40));
            CreateText(exitConfirm.transform, "ConfirmLabel", "QUIT GAME?", 36, new Vector2(0, 50), TextAnchor.MiddleCenter);
            var yesBtn = CreateButton(exitConfirm.transform, "YesButton", "YES", new Vector2(-100, -45), new Vector2(160, 54));
            var noBtn = CreateButton(exitConfirm.transform, "NoButton", "NO", new Vector2(100, -45), new Vector2(160, 54));
            UnityEventTools.AddPersistentListener(yesBtn.onClick, ctrl.QuitGame);
            UnityEventTools.AddPersistentListener(noBtn.onClick, ctrl.CancelExit);
            exitConfirm.SetActive(false);

            // Character Selection Panel
            var charPanel = CreatePanel(canvas.transform, "CharacterPanel", new Vector2(680, 420), new Vector2(0, -50));
            CreateText(charPanel.transform, "CharTitle", "SELECT CHARACTER", 38, new Vector2(0, 155), TextAnchor.MiddleCenter);

            var prevGo = new GameObject("PreviewChar", typeof(RectTransform));
            prevGo.transform.SetParent(charPanel.transform, false);
            var prevImg = prevGo.AddComponent<Image>();
            prevImg.sprite = charSprites[0];
            prevImg.preserveAspect = true;
            var prevRt = prevGo.GetComponent<RectTransform>();
            prevRt.sizeDelta = new Vector2(110, 110);
            prevRt.anchoredPosition = new Vector2(0, 45);

            var charNameTxt = CreateText(charPanel.transform, "CharNameText", "VOLT-BOT", 30, new Vector2(0, -40), TextAnchor.MiddleCenter, new Color(0.23f, 0.51f, 0.96f, 1f));
            var prevBtn = CreateButton(charPanel.transform, "PrevButton", "< PREV", new Vector2(-190, 45), new Vector2(140, 54));
            var nextBtn = CreateButton(charPanel.transform, "NextButton", "NEXT >", new Vector2(190, 45), new Vector2(140, 54));
            var selectBtn = CreateButton(charPanel.transform, "SelectButton", "SELECT", new Vector2(-110, -135), new Vector2(190, 58));
            var charBackBtn = CreateButton(charPanel.transform, "CharBackButton", "BACK", new Vector2(110, -135), new Vector2(190, 58));

            var cSo = new SerializedObject(charCtrl);
            cSo.FindProperty("characterPanel").objectReferenceValue = charPanel;
            cSo.FindProperty("mainButtonsPanel").objectReferenceValue = mainPanel;
            cSo.FindProperty("previewImage").objectReferenceValue = prevImg;
            cSo.FindProperty("characterNameText").objectReferenceValue = charNameTxt;
            cSo.FindProperty("selectStatusText").objectReferenceValue = selectBtn.GetComponentInChildren<Text>();
            cSo.FindProperty("prevButton").objectReferenceValue = prevBtn;
            cSo.FindProperty("nextButton").objectReferenceValue = nextBtn;
            cSo.FindProperty("selectButton").objectReferenceValue = selectBtn;
            cSo.FindProperty("backButton").objectReferenceValue = charBackBtn;
            var csProp = cSo.FindProperty("characterSprites");
            csProp.arraySize = 3;
            for (int i = 0; i < 3; i++) csProp.GetArrayElementAtIndex(i).objectReferenceValue = charSprites[i];
            cSo.ApplyModifiedPropertiesWithoutUndo();
            charPanel.SetActive(false);

            // Shared Audio Settings Panel
            CreateSettingsPanel(canvas.transform, settingsCtrl, mainPanel, new Vector2(0, -50));

            var mSo = new SerializedObject(ctrl);
            mSo.FindProperty("mainButtonsPanel").objectReferenceValue = mainPanel;
            mSo.FindProperty("exitConfirmPanel").objectReferenceValue = exitConfirm;
            mSo.FindProperty("mascotPreview").objectReferenceValue = mascotImg;
            var msProp = mSo.FindProperty("characterSprites");
            msProp.arraySize = 3;
            for (int i = 0; i < 3; i++) msProp.GetArrayElementAtIndex(i).objectReferenceValue = charSprites[i];
            mSo.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, "Assets/Game2_Flipped/Scenes/Flipped.unity");
        }

        private static void BuildGameComplete()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera(new Color(0.14f, 0.19f, 0.27f, 1f));
            CreateEventSystem();

            var dsPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game2_Flipped/Prefabs/Managers/DeveloperSettings.prefab");
            if (dsPrefab != null) PrefabUtility.InstantiatePrefab(dsPrefab);

            var amPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game2_Flipped/Prefabs/Managers/AudioManager.prefab");
            if (amPrefab != null) PrefabUtility.InstantiatePrefab(amPrefab);

            var canvas = CreateCanvas("GameCompleteCanvas");
            var ctrl = canvas.AddComponent<GameCompleteController>();
            var charSprites = LoadCharacterSprites();

            // Brighter factory background
            var bgGo = new GameObject("FactoryBrightBG", typeof(RectTransform));
            bgGo.transform.SetParent(canvas.transform, false);
            var bgImg = bgGo.AddComponent<RawImage>();
            bgImg.texture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Game2_Flipped/Sprites/Backgrounds/factory_bg.png");
            bgImg.uvRect = new Rect(0, 0, 12, 7);
            bgImg.color = new Color(0.95f, 0.98f, 1f, 0.45f);
            var bgRt = bgGo.GetComponent<RectTransform>();
            bgRt.anchorMin = Vector2.zero;
            bgRt.anchorMax = Vector2.one;
            bgRt.offsetMin = Vector2.zero;
            bgRt.offsetMax = Vector2.zero;

            // Pixel Confetti
            Color[] confettiColors =
            {
                new Color(0.98f, 0.8f, 0.08f, 1f),
                new Color(0.23f, 0.51f, 0.96f, 1f),
                new Color(0.98f, 0.45f, 0.09f, 1f),
                new Color(0.94f, 0.27f, 0.27f, 1f)
            };
            var confettiList = new RectTransform[16];
            for (int i = 0; i < 16; i++)
            {
                var cGo = new GameObject($"Confetti_{i}", typeof(RectTransform));
                cGo.transform.SetParent(canvas.transform, false);
                var cImg = cGo.AddComponent<Image>();
                cImg.color = confettiColors[i % confettiColors.Length];
                var cRt = cGo.GetComponent<RectTransform>();
                cRt.sizeDelta = new Vector2(16, 16);
                cRt.anchoredPosition = new Vector2(-750 + i * 100, (i % 5) * 140 - 200);
                confettiList[i] = cRt;
            }

            CreateText(canvas.transform, "CongratsText", "CONGRATULATIONS!", 76, new Vector2(0, 230), TextAnchor.MiddleCenter, new Color(0.98f, 0.8f, 0.08f, 1f));
            CreateText(canvas.transform, "SubCompleteText", "YOU ESCAPED THE UPSIDE DOWN FACTORY!", 32, new Vector2(0, 145), TextAnchor.MiddleCenter);

            var vicGo = new GameObject("VictoryCharacter", typeof(RectTransform));
            vicGo.transform.SetParent(canvas.transform, false);
            var vicImg = vicGo.AddComponent<Image>();
            vicImg.sprite = charSprites[0];
            vicImg.preserveAspect = true;
            var vicRt = vicGo.GetComponent<RectTransform>();
            vicRt.sizeDelta = new Vector2(112, 112);
            vicRt.anchoredPosition = new Vector2(0, 15);

            var restartBtn = CreateButton(canvas.transform, "RestartButton", "RESTART", new Vector2(0, -105));
            UnityEventTools.AddPersistentListener(restartBtn.onClick, ctrl.PlayAgain);

            var menuBtn = CreateButton(canvas.transform, "MainMenuButton", "MAIN MENU", new Vector2(0, -185));
            UnityEventTools.AddPersistentListener(menuBtn.onClick, ctrl.BackToMainMenu);

            var hubBtn = CreateButton(canvas.transform, "MainHubButton", "MAIN HUB", new Vector2(0, -265));
            UnityEventTools.AddPersistentListener(hubBtn.onClick, ctrl.BackToMainHub);

            var gSo = new SerializedObject(ctrl);
            gSo.FindProperty("victoryCharacterImage").objectReferenceValue = vicImg;
            var gsProp = gSo.FindProperty("characterSprites");
            gsProp.arraySize = 3;
            for (int i = 0; i < 3; i++) gsProp.GetArrayElementAtIndex(i).objectReferenceValue = charSprites[i];
            var confProp = gSo.FindProperty("confettiPieces");
            confProp.arraySize = confettiList.Length;
            for (int i = 0; i < confettiList.Length; i++) confProp.GetArrayElementAtIndex(i).objectReferenceValue = confettiList[i];
            gSo.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, "Assets/Game2_Flipped/Scenes/GameComplete.unity");
        }

        private static GameObject CreateSettingsPanel(Transform parent, AudioSettingsUI settingsCtrl, GameObject returnPanel, Vector2 anchoredPos)
        {
            var settingsPanel = CreatePanel(parent, "SettingsPanel", new Vector2(720, 420), anchoredPos);
            CreateText(settingsPanel.transform, "SettingsTitle", "AUDIO SETTINGS", 40, new Vector2(0, 150), TextAnchor.MiddleCenter);

            CreateText(settingsPanel.transform, "BGMLabel", "BGM", 28, new Vector2(-240, 60), TextAnchor.MiddleLeft).GetComponent<RectTransform>().sizeDelta = new Vector2(120, 50);
            var bgmSlider = CreateSlider(settingsPanel.transform, "BGMSlider", new Vector2(-20, 60));
            var bgmPct = CreateText(settingsPanel.transform, "BGMPercent", "50%", 26, new Vector2(155, 60), TextAnchor.MiddleCenter);
            bgmPct.GetComponent<RectTransform>().sizeDelta = new Vector2(90, 50);
            var bgmMuteBtn = CreateButton(settingsPanel.transform, "BGMMuteButton", "MUTE", new Vector2(265, 60), new Vector2(130, 50));

            CreateText(settingsPanel.transform, "SFXLabel", "SFX", 28, new Vector2(-240, -25), TextAnchor.MiddleLeft).GetComponent<RectTransform>().sizeDelta = new Vector2(120, 50);
            var sfxSlider = CreateSlider(settingsPanel.transform, "SFXSlider", new Vector2(-20, -25));
            var sfxPct = CreateText(settingsPanel.transform, "SFXPercent", "80%", 26, new Vector2(155, -25), TextAnchor.MiddleCenter);
            sfxPct.GetComponent<RectTransform>().sizeDelta = new Vector2(90, 50);
            var sfxMuteBtn = CreateButton(settingsPanel.transform, "SFXMuteButton", "MUTE", new Vector2(265, -25), new Vector2(130, 50));

            var backBtn = CreateButton(settingsPanel.transform, "BackButton", "BACK", new Vector2(0, -135));
            UnityEventTools.AddPersistentListener(backBtn.onClick, settingsCtrl.CloseSettings);
            UnityEventTools.AddPersistentListener(bgmMuteBtn.onClick, settingsCtrl.ToggleMuteBGM);
            UnityEventTools.AddPersistentListener(sfxMuteBtn.onClick, settingsCtrl.ToggleMuteSFX);

            var sSo = new SerializedObject(settingsCtrl);
            sSo.FindProperty("settingsPanel").objectReferenceValue = settingsPanel;
            sSo.FindProperty("mainButtonsPanel").objectReferenceValue = returnPanel;
            sSo.FindProperty("bgmSlider").objectReferenceValue = bgmSlider;
            sSo.FindProperty("sfxSlider").objectReferenceValue = sfxSlider;
            sSo.FindProperty("bgmPercentText").objectReferenceValue = bgmPct;
            sSo.FindProperty("sfxPercentText").objectReferenceValue = sfxPct;
            sSo.FindProperty("bgmMuteLabel").objectReferenceValue = bgmMuteBtn.GetComponentInChildren<Text>();
            sSo.FindProperty("sfxMuteLabel").objectReferenceValue = sfxMuteBtn.GetComponentInChildren<Text>();
            sSo.ApplyModifiedPropertiesWithoutUndo();

            settingsPanel.SetActive(false);
            return settingsPanel;
        }

        private static GameObject CreatePanel(Transform parent, string name, Vector2 size, Vector2 pos)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Game2_Flipped/Sprites/UI/ui_panel.png");
            img.color = new Color(0.12f, 0.13f, 0.16f, 0.96f);
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = size;
            rt.anchoredPosition = pos;
            return go;
        }

        private static void CreateCamera(Color bgColor)
        {
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.backgroundColor = bgColor;
            cam.clearFlags = CameraClearFlags.SolidColor;
            camGo.AddComponent<AudioListener>();
        }

        private static void CreateEventSystem()
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }

        private static GameObject CreateCanvas(string name)
        {
            var go = new GameObject(name);
            var c = go.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            go.AddComponent<GraphicRaycaster>();
            return go;
        }

        private static Text CreateText(Transform parent, string name, string content, int fontSize, Vector2 pos, TextAnchor align, Color? color = null)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var t = go.AddComponent<Text>();
            t.text = content;
            t.fontSize = fontSize;
            t.alignment = align;
            t.color = color ?? Color.white;
            t.raycastTarget = false;
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var rt = t.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(1200, 120);
            rt.anchoredPosition = pos;
            return t;
        }

        private static Button CreateButton(Transform parent, string name, string label, Vector2 pos, Vector2? size = null)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Game2_Flipped/Sprites/UI/ui_button.png");
            img.color = new Color(0.29f, 0.33f, 0.41f, 1f);
            var btn = go.AddComponent<Button>();
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = size ?? new Vector2(280, 64);
            rt.anchoredPosition = pos;
            CreateText(go.transform, "Label", label, 28, Vector2.zero, TextAnchor.MiddleCenter);
            return btn;
        }

        private static Slider CreateSlider(Transform parent, string name, Vector2 pos)
        {
            var go = DefaultControls.CreateSlider(new DefaultControls.Resources());
            go.name = name;
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(240, 28);
            rt.anchoredPosition = pos;
            var slider = go.GetComponent<Slider>();
            slider.minValue = 0f;
            slider.maxValue = 1f;
            return slider;
        }

        private static void EnsureSceneInBuildSettings(string scenePath, bool insertFirst)
        {
            var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            foreach (var s in list)
            {
                if (s.path == scenePath) return;
            }
            var entry = new EditorBuildSettingsScene(scenePath, true);
            if (insertFirst) list.Insert(0, entry);
            else list.Add(entry);
            EditorBuildSettings.scenes = list.ToArray();
        }
    }
}
