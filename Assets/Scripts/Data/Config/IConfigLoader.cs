using UnityEngine;

namespace BattleFramework.Data.Config
{
    public interface IConfigLoader
    {
        TextAsset LoadTextAsset(string assetPath);
    }
}
