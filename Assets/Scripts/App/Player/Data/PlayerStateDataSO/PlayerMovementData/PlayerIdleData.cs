using System;
using UnityEngine;

namespace BattleFramework.App
{
    [Serializable]
    public sealed class PlayerIdleData
    {
        [SerializeField] [Min(0f)] private float stopDamping = 18f;
        [SerializeField] [Min(0f)] private float groundedSnapSpeed = 2f;

        public float StopDamping => Mathf.Max(0f, stopDamping);
        public float GroundedSnapSpeed => Mathf.Max(0f, groundedSnapSpeed);
    }
}
