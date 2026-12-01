using System.Collections.Generic;
using UnityEngine;

namespace Frap
{
    public class VisionSensor
    {
        private const int MaxAngle = 30;

        private readonly PlayerManager _playerManager;
        private readonly Transform _head;

        public IReadOnlyList<Transform> VisiblePlayers { get; private set; } = new List<Transform>();

        public VisionSensor(IUpdateService updateService, PlayerManager playerManager, Transform head)
        {
            _playerManager = playerManager;
            _head = head;

            updateService.OnUpdate += OnUpdate;
        }

        private void OnUpdate()
        {
            List<Transform> visiblePlayers = new();
            foreach (Transform playerTransform in _playerManager.Players)
            {
                Ray rayToPlayer = new(_head.position, playerTransform.position - _head.position);

                if (!Physics.Raycast(rayToPlayer, out RaycastHit hitInfo) || hitInfo.transform != playerTransform)
                    continue;

                Ray forwardRay = new(_head.position, _head.forward);

                float angle = Vector3.Angle(rayToPlayer.direction, forwardRay.direction);

                if (angle < MaxAngle)
                    visiblePlayers.Add(playerTransform);
            }
            
            VisiblePlayers = visiblePlayers;
        }
    }
}