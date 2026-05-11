using UnityEngine;

public sealed class Test : MonoBehaviour
{
    private void Awake()
    {
        Debug.Log("[BattleFramework] Legacy Test entry replaced. Runtime bootstrap is handled by BattleBootstrapInstaller.");
    }
}
