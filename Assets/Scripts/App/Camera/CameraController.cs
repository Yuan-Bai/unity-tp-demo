using UnityEngine;
using Cinemachine;
using BattleFramework.Core.Input;
namespace BattleFramework.App
{
    [DisallowMultipleComponent]
    public sealed class CameraController : MonoBehaviour
    {
        [SerializeField] private float zoomSpeed = 1.0f;
        [SerializeField] [Min(0.01f)] private float zoomSmoothTime = 0.12f;
        [SerializeField] [Range(0.5f, 4f)] private float minDistance = 3f;
        [SerializeField] [Range(4f, 10f)] private float maxDistance = 8f;

        private float _targetDistance;
        private float _zoomVelocity;
        private CinemachineFramingTransposer _vcamBody;
        private IPlayerInputReader _inputReader;

        private void Awake()
        {
            _vcamBody = GetComponent<CinemachineVirtualCamera>().GetCinemachineComponent<CinemachineFramingTransposer>();
            if (_vcamBody != null)
            {
                _targetDistance = _vcamBody.m_CameraDistance;
            }
        }

        public void InitializeInput(IPlayerInputReader inputReader)
        {
            _inputReader = inputReader;
        }

        private void LateUpdate()
        {
            if (_vcamBody == null || _inputReader == null) return;

            var zoomDelta = _inputReader.ZoomDelta;
            if (Mathf.Abs(zoomDelta) > Mathf.Epsilon)
            {
                _targetDistance = Mathf.Clamp(_targetDistance - zoomDelta * zoomSpeed * Time.deltaTime, minDistance, maxDistance);
            }

            _vcamBody.m_CameraDistance = Mathf.SmoothDamp(
                _vcamBody.m_CameraDistance,
                _targetDistance,
                ref _zoomVelocity,
                zoomSmoothTime);
        }

    }
}
