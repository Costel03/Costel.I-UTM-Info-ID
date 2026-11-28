using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class ForestQuestUrpSetup
{
    private const string AssetFolder = "Assets/Settings";
    private const string PipelineAssetPath = AssetFolder + "/ForestQuest_URP.asset";
    private const string RendererAssetPath = AssetFolder + "/ForestQuest_Renderer.asset";

    [MenuItem("Forest Quest/Configure URP")]
    public static void Configure()
    {
        if (!AssetDatabase.IsValidFolder(AssetFolder))
            AssetDatabase.CreateFolder("Assets", "Settings");

        UniversalRenderPipelineAsset pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelineAssetPath);
        if (pipeline == null)
        {
            UniversalRendererData renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererAssetPath);
            if (renderer == null)
            {
                renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
                renderer.name = "ForestQuest_Renderer";
                AssetDatabase.CreateAsset(renderer, RendererAssetPath);
            }

            pipeline = UniversalRenderPipelineAsset.Create(renderer);
            pipeline.name = "ForestQuest_URP";
            AssetDatabase.CreateAsset(pipeline, PipelineAssetPath);
        }

        GraphicsSettings.defaultRenderPipeline = pipeline;
        int currentQuality = QualitySettings.GetQualityLevel();
        int qualityCount = QualitySettings.names.Length;
        for (int quality = 0; quality < qualityCount; quality++)
        {
            QualitySettings.SetQualityLevel(quality, false);
            QualitySettings.renderPipeline = pipeline;
        }
        QualitySettings.SetQualityLevel(currentQuality, false);

        EditorUtility.SetDirty(pipeline);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Forest Quest is now using URP. Restart Play mode if it is active.");
    }
}
