using System;
using UnityEngine;

namespace BattleFramework.App
{
    [Serializable]
    public sealed class PlayerRunData
    {
        [SerializeField] [Min(0f)] private float speed = 5f;
        [SerializeField] [Min(0f)] private float acceleration = 20f;

        public float Speed => Mathf.Max(0f, speed);
        public float Acceleration => Mathf.Max(0f, acceleration);
    }
}
