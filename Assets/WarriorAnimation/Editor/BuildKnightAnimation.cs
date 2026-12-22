using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public static class BuildKnightAnimation
{
    private const string Folder = "Assets/WarriorAnimation";
    [MenuItem("Tools/Arena/Build Warrior Animation")]
    private static void Build()
    {
        GameObject warrior = Selection.activeObject as GameObject;
        if (warrior == null || !PrefabUtility.IsPartOfPrefabAsset(warrior) ||
            !warrior.TryGetComponent<SpriteRenderer>(out var body) || body.sprite == null)
        {
            EditorUtility.DisplayDialog("Warrior", "Select the Warrior prefab in Project.", "OK");
            return;
        }
        string controllerPath = Folder + "/Warrior.controller";
        if (AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath) != null)
        {
            EditorGUIUtility.PingObject(AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath));
            return;
        }

        Sprite[] frames = new Sprite[6];
        for (int i = 0; i < frames.Length; i++)
        {
            string path = Folder + "/Frames/Knight" + i + ".png";
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) { Debug.LogError("Missing: " + path); return; }
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 340f / (body.sprite.bounds.size.y * 0.805f);
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteAlignment = (int)SpriteAlignment.Custom;
            settings.spritePivot = new Vector2(0.5f, 0.12f);
            importer.SetTextureSettings(settings);
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.SaveAndReimport();
            frames[i] = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        var idle = Clip("Idle", false, frames, 1, 1);
        var walk = Clip("Walk", true, frames, 0, 1, 2, 1, 0);
        var strike = Clip("Strike", false, frames, 3, 4, 5, 1);
        var controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
        controller.AddParameter("Walking", AnimatorControllerParameterType.Bool);
        var sm = controller.layers[0].stateMachine;
        var a = sm.AddState("Idle"); a.motion = idle;
        var b = sm.AddState("Walk"); b.motion = walk;
        var c = sm.AddState("Strike"); c.motion = strike;
        sm.defaultState = a;
        var start = a.AddTransition(b); start.hasExitTime = false; start.duration = 0;
        start.AddCondition(AnimatorConditionMode.If, 0, "Walking");
        var stop = b.AddTransition(a); stop.hasExitTime = false; stop.duration = 0;
        stop.AddCondition(AnimatorConditionMode.IfNot, 0, "Walking");
        var recover = c.AddTransition(a); recover.hasExitTime = true;
        recover.exitTime = 1f; recover.duration = 0;
        AssetDatabase.SaveAssets();
        EditorGUIUtility.PingObject(controller);
    }

    private static AnimationClip Clip(string name, bool loop, Sprite[] frames, params int[] poses)
    {
        var clip = new AnimationClip { name = name, frameRate = 9 };
        var keys = new ObjectReferenceKeyframe[poses.Length];
        for (int i = 0; i < poses.Length; i++)
            keys[i] = new ObjectReferenceKeyframe { time = i / clip.frameRate, value = frames[poses[i]] };
        AnimationUtility.SetObjectReferenceCurve(clip,
            EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite"), keys);
        var settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = loop;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
        AssetDatabase.CreateAsset(clip, Folder + "/" + name + ".anim");
        return clip;
    }
}
