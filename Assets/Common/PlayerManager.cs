using UnityEngine;
using System;
using System.Collections.Generic;

namespace Frap
{
    public class PlayerManager // might reference players by id
    {
        private readonly List<Transform> _players = new();
        public IReadOnlyList<Transform> Players => _players;

        public event Action<Transform> PlayerAdded;
        public event Action<Transform> PlayerRemoved;

        public void AddPlayer(Transform player)
        {
            _players.Add(player);
            PlayerAdded?.Invoke(player);
        }
        public void RemovePlayer(Transform player)
        {
            _players.Remove(player);
            PlayerRemoved?.Invoke(player);
        }
    }
}