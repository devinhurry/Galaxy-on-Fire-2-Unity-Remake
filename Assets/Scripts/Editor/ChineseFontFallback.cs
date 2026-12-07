using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.Text;

// Rebuilds the Chinese fallback after changing the bundled font or the UI font assets.
public static class ChineseFontFallback
{
    const string FontDir = "Assets/UI/Fonts/";
    const string FallbackPath = FontDir + "NotoSansCJKsc-Regular-SDF.asset";

    [MenuItem("GoF2/Build Chinese font fallback")]
    public static void Build()
    {
        var fallback = AssetDatabase.LoadAssetAtPath<FontAsset>(FallbackPath);
        if (fallback == null)
        {
            var source = AssetDatabase.LoadAssetAtPath<Font>(FontDir + "NotoSansCJKsc-Regular.otf");
            if (source == null) throw new Exception("Chinese source font could not be loaded.");
            fallback = FontAsset.CreateFontAsset(source);
            if (fallback == null) throw new Exception("Chinese font asset could not be created.");
            fallback.name = "NotoSansCJKsc-Regular-SDF";
            AssetDatabase.CreateAsset(fallback, FallbackPath);
            fallback.material.name = fallback.name + " Material";
            AssetDatabase.AddObjectToAsset(fallback.material, fallback);
            foreach (var texture in fallback.atlasTextures)
            {
                texture.name = fallback.name + " Atlas";
                AssetDatabase.AddObjectToAsset(texture, fallback);
            }
        }

        foreach (var name in new[] { "Klavika-Medium", "Klavika-Bold", "Klavika-Medium-Italic", "Klavika-Bold-Italic", "Inter-Regular", "Inter-SemiBold" })
        {
            var font = AssetDatabase.LoadAssetAtPath<FontAsset>(FontDir + name + "-SDF.asset");
            if (font == null) throw new Exception("Missing UI font asset: " + name);
            var fallbacks = font.fallbackFontAssetTable ?? new List<FontAsset>();
            if (!fallbacks.Contains(fallback)) fallbacks.Add(fallback);
            font.fallbackFontAssetTable = fallbacks;
            EditorUtility.SetDirty(font);
        }

        const string sample = "开始新的游戏合作战役简体中文语言设置";
        if (!fallback.TryAddCharacters(sample, out string missing))
            throw new Exception("Chinese font cannot render: " + missing);
        EditorUtility.SetDirty(fallback);
        AssetDatabase.SaveAssets();
        Debug.Log("Chinese font fallback configured and verified: " + sample);
    }
}
