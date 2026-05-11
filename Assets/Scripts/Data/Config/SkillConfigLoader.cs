using System;
using UnityEngine;

namespace BattleFramework.Data.Config
{
    public sealed class SkillConfigLoader
    {
        private readonly IConfigLoader _configLoader;

        public SkillConfigLoader(IConfigLoader configLoader)
        {
            _configLoader = configLoader ?? throw new ArgumentNullException(nameof(configLoader));
        }

        public SkillConfigCollection Load(string assetPath)
        {
            var textAsset = _configLoader.LoadTextAsset(assetPath);
            if (textAsset == null || string.IsNullOrWhiteSpace(textAsset.text))
            {
                throw new InvalidOperationException($"Skill config is empty: {assetPath}.");
            }

            var collection = JsonUtility.FromJson<SkillConfigCollection>(textAsset.text);
            if (collection == null || collection.skills == null)
            {
                throw new InvalidOperationException($"Failed to parse skill config JSON: {assetPath}.");
            }

            return collection;
        }
    }
}
