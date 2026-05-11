using System;
using UnityEngine;

namespace BattleFramework.App
{
    [Serializable]
    public sealed class PlayerWalkData
    {
        [SerializeField] [Min(0f)] private float speed = 2.5f;
        [SerializeField] [Min(0f)] private float acceleration = 14f;

        public float Speed => Mathf.Max(0f, speed);
        public float Acceleration => Mathf.Max(0f, acceleration);
    }
}
