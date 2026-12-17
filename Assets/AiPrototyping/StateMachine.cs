using System.Collections.Generic;
using UnityEngine;

namespace Frap
{
    public class StateMachine
    {
        private readonly VisionSensor _visionSensor;
        private readonly ChaseState _chaseState;

        public StateMachine(IUpdateService updateService, VisionSensor visionSensor, ChaseState chaseState)
        {
            _visionSensor = visionSensor;
            _chaseState = chaseState;

            updateService.OnUpdate += OnUpdate;
        }

        private void OnUpdate()
        {
            IReadOnlyList<Transform> visiblePlayers = _visionSensor.GetVisiblePlayers();

            if (visiblePlayers.Count == 0)
                return;

            _chaseState.Enter(visiblePlayers[0]);
        }
    }
}