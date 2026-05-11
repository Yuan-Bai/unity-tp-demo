using System;
using UnityEngine;

namespace BattleFramework.App
{
    [Serializable]
    public sealed class PlayerMovementData
    {
        [SerializeField] private PlayerIdleData playerIdleData = new PlayerIdleData();
        [SerializeField] private PlayerWalkData playerWalkData = new PlayerWalkData();
        [SerializeField] private PlayerRunData playerRunData = new PlayerRunData();
        [SerializeField] [Range(0.1f, 1f)] private float runInputThreshold = 0.6f;
        [SerializeField] [Min(0f)] private float rotationSpeed = 12f;

        public PlayerIdleData PlayerIdleData
        {
            get
            {
                if (playerIdleData == null)
                {
                    playerIdleData = new PlayerIdleData();
                }

                return playerIdleData;
            }
        }

        public PlayerWalkData PlayerWalkData
        {
            get
            {
                if (playerWalkData == null)
                {
                    playerWalkData = new PlayerWalkData();
                }

                return playerWalkData;
            }
        }

        public PlayerRunData PlayerRunData
        {
            get
            {
                if (playerRunData == null)
                {
                    playerRunData = new PlayerRunData();
                }

                return playerRunData;
            }
        }

        public float RunInputThreshold => Mathf.Clamp(runInputThreshold, 0.1f, 1f);
        public float RotationSpeed => Mathf.Max(0f, rotationSpeed);

        public static PlayerMovementData CreateDefault()
        {
            return new PlayerMovementData();
        }
    }
}
