using System.Collections.Generic;
using UnityEngine;

namespace Frap
{
    public class HearingSensor
    {
        private const float HearingThreshold = 0.5f; // volume per unit distance

        private readonly SoundService _soundService;
        private readonly Transform _head;
        private readonly List<Vector3> _heardPlayerPositions = new();

        public IReadOnlyList<Vector3> HeardPlayerPositions => _heardPlayerPositions;

        public HearingSensor(SoundService soundService, Transform head)
        {
            _soundService = soundService;
            _head = head;

            _soundService.SoundMade += OnSoundMade;
        }

        private void OnSoundMade(SoundEvent sound)
        {
            if (sound.Source != SoundSource.Player)
                return;

            float heardVolume = SoundService.CalculateVolume(sound.Volume, sound.Position, _head.position);
            
            if (heardVolume < HearingThreshold)
                return;

            _heardPlayerPositions.Add(sound.Position);
        }
    }
}