using System;
using UnityEngine;

namespace HorrorFramework.Core
{
    public enum NoiseType
    {
        Footstep,
        Sprint,
        Door,
        Locker,
        Generator,
        Distraction
    }

    public readonly struct NoiseEvent
    {
        public readonly Vector3 Position;
        public readonly float Radius;
        public readonly float Loudness;
        public readonly NoiseType Type;

        public NoiseEvent(Vector3 position, float radius, float loudness, NoiseType type)
        {
            Position = position;
            Radius = radius;
            Loudness = loudness;
            Type = type;
        }
    }

    /// <summary>
    /// Global acoustic propagation bus connecting player/world actions to Stalker AI hearing.
    /// </summary>
    public static class NoiseSystem
    {
        public static event Action<NoiseEvent> OnNoiseEmitted;

        public static void EmitNoise(Vector3 position, float radius, float loudness, NoiseType type)
        {
            if (radius <= 0f || loudness <= 0f) return;
            OnNoiseEmitted?.Invoke(new NoiseEvent(position, radius, loudness, type));
        }
    }
}
