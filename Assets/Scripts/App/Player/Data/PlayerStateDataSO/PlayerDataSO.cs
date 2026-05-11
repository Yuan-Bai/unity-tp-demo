using UnityEngine;

namespace BattleFramework.App
{
    [CreateAssetMenu(menuName = "BattleFramework/Player/Data", fileName = "PlayerDataSO")]
    public sealed class PlayerDataSO : ScriptableObject
    {
        [field: SerializeField] public PlayerMovementData PlayerMovementData { get; private set; } = new PlayerMovementData();
    }
}
