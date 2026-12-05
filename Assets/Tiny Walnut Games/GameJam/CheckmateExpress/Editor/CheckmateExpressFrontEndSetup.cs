using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;

public static class CheckmateExpressFrontEndSetup
{
    private const string ScenePath = "Assets/Tiny Walnut Games/GameJam/CheckmateExpress/Scenes/CheckmateExpressFrontEnd.unity";
    private const string AssetRoot = "Assets/ThirdParty/Layer Lab/GUI Pro-CasualGame/";

    [MenuItem("Checkmate Express/Setup Front End Scene")]
    public static void CreateFrontEndScene()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null)
        {
            Debug.LogWarning("Checkmate Express front-end scene already exists; it was not overwritten.");
            return;
        }

        EnsureFolder("Assets/Tiny Walnut Games/GameJam/CheckmateExpress", "Scenes");
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        GameObject root = new GameObject("CheckmateExpressFrontEnd");
        CheckmateExpressFrontEnd frontEnd = root.AddComponent<CheckmateExpressFrontEnd>();

        AssignAssets(frontEnd);
        frontEnd.BuildSceneUI();
        CreateEventSystem();

        EditorSceneManager.SaveScene(scene, ScenePath);
        AddSceneToBuildSettings();
        AssetDatabase.SaveAssets();
        Selection.activeGameObject = root;
        Debug.Log("Created the Checkmate Express front-end scene and added it as the first enabled build scene.");
    }

    [MenuItem("Checkmate Express/Rebuild Front End UI")]
    public static void RebuildFrontEndUI()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null)
        {
            Debug.LogError("Checkmate Express front-end scene does not exist yet.");
            return;
        }

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }

        Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        GameObject root = GameObject.Find("CheckmateExpressFrontEnd");
        CheckmateExpressFrontEnd frontEnd = root != null ? root.GetComponent<CheckmateExpressFrontEnd>() : null;
        if (frontEnd == null)
        {
            Debug.LogError("Checkmate Express front-end controller was not found in the scene.");
            return;
        }

        AssignAssets(frontEnd);
        frontEnd.RebuildSceneUIForEditor();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Rebuilt the Checkmate Express front-end UI from its curated Layer Lab assets.");
    }

    private static void AssignAssets(CheckmateExpressFrontEnd frontEnd)
    {
        SerializedObject serialized = new SerializedObject(frontEnd);
        Assign(serialized, "displayFont", "ResourcesData/Fonts/LilitaOne-Regular SDF.asset");
        Assign(serialized, "panelFrame", "ResourcesData/Sprites/Components/Frame/BasicFrame_Round12.png");
        Assign(serialized, "primaryButton", "ResourcesData/Sprites/Components/Button/Button_Square01_Sky.png");
        Assign(serialized, "playIcon", "ResourcesData/Sprites/Components/Icon_PictoIcons/128/Pictoicon_Control_Play.Png");
        Assign(serialized, "levelsIcon", "ResourcesData/Sprites/Components/Icon_PictoIcons/128/Pictoicon_List_0.Png");
        Assign(serialized, "settingsIcon", "ResourcesData/Sprites/Components/Icon_PictoIcons/128/Pictoicon_Setting.Png");
        Assign(serialized, "homeIcon", "ResourcesData/Sprites/Components/Icon_PictoIcons/128/Pictoicon_Home_0.Png");
        Assign(serialized, "backIcon", "ResourcesData/Sprites/Components/Icon_PictoIcons/128/Pictoicon_Arrow_Backward.Png");
        Assign(serialized, "soundIcon", "ResourcesData/Sprites/Components/Icon_PictoIcons/128/Pictoicon_Sound.Png");
        Assign(serialized, "displayIcon", "ResourcesData/Sprites/Components/Icon_PictoIcons/128/Pictoicon_Display.Png");
        Assign(serialized, "sliderPrefab", "Prefabs/Prefabs_Component_Sliders/Slider_Basic01_White.prefab");

        InputActionAsset actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/InputSystem_Actions.inputactions");
        serialized.FindProperty("inputActions").objectReferenceValue = actions;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(frontEnd);
    }

    private static void Assign(SerializedObject serialized, string propertyName, string relativeAssetPath)
    {
        string path = AssetRoot + relativeAssetPath;
        Object asset = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (asset == null)
        {
            asset = AssetDatabase.LoadAssetAtPath<Object>(path);
        }

        if (asset == null)
        {
            Debug.LogError("Checkmate Express UI asset not found: " + path);
            return;
        }

        serialized.FindProperty(propertyName).objectReferenceValue = asset;
    }

    private static void CreateEventSystem()
    {
        GameObject eventSystemObject = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
    }

    private static void AddSceneToBuildSettings()
    {
        List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>();
        scenes.Add(new EditorBuildSettingsScene(ScenePath, true));

        EditorBuildSettingsScene[] currentScenes = EditorBuildSettings.scenes;
        for (int i = 0; i < currentScenes.Length; i++)
        {
            if (currentScenes[i].path != ScenePath)
            {
                scenes.Add(currentScenes[i]);
            }
        }

        EditorBuildSettings.scenes = scenes.ToArray();
    }

    private static void EnsureFolder(string parent, string folderName)
    {
        string path = parent + "/" + folderName;
        if (!AssetDatabase.IsValidFolder(path))
        {
            AssetDatabase.CreateFolder(parent, folderName);
        }
    }
}
