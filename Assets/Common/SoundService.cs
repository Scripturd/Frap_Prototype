using System;
using UnityEngine;

namespace Frap
{
    public class SoundService
    {
        public event Action<SoundEvent> SoundMade;

        public void MakeSound(float volume, Vector3 position)
        {
            SoundEvent sound = new()
            {
                Volume = volume,
                Position = position
            };
            SoundMade?.Invoke(sound);
        }

        public static float CalculateVolume(float baseVolume, Vector3 sourcePosition, Vector3 listenerPosition)
        {
            float distance = Vector3.Distance(sourcePosition, listenerPosition);
            float volume = baseVolume / distance;
            return volume;
        }
    }

    public record SoundEvent
    {
        public float Volume { get; set; }
        public Vector3 Position { get; set; }
        public SoundSource Source { get; set; }
    }

    public enum SoundSource
    {
        Player,
        Environment
    }
}