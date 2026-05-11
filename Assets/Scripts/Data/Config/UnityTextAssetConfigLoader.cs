using System;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace BattleFramework.Data.Config
{
    public sealed class UnityTextAssetConfigLoader : IConfigLoader
    {
        public TextAsset LoadTextAsset(string assetPath)
        {
            if (string.IsNullOrWhiteSpace(assetPath))
            {
                throw new ArgumentException("Config asset path cannot be empty.", nameof(assetPath));
            }

#if UNITY_EDITOR
            var editorAsset = AssetDatabase.LoadAssetAtPath<TextAsset>(assetPath);
            if (editorAsset != null)
            {
                return editorAsset;
            }
#endif
            var resourcesPath = ToResourcesPath(assetPath);
            if (!string.IsNullOrEmpty(resourcesPath))
            {
                var resourcesAsset = Resources.Load<TextAsset>(resourcesPath);
                if (resourcesAsset != null)
                {
                    return resourcesAsset;
                }
            }

            throw new InvalidOperationException($"Unable to load TextAsset config: {assetPath}.");
        }

        private static string ToResourcesPath(string assetPath)
        {
            var normalizedPath = assetPath.Replace('\\', '/');
            var resourcesToken = "/Resources/";
            var marker = normalizedPath.IndexOf(resourcesToken, StringComparison.Ordinal);
            if (marker < 0)
            {
                return string.Empty;
            }

            var relativePath = normalizedPath.Substring(marker + resourcesToken.Length);
            if (relativePath.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
            {
                relativePath = relativePath.Substring(0, relativePath.Length - ".json".Length);
            }

            return relativePath;
        }
    }
}
