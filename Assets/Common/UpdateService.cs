using System;
using UnityEngine;

namespace Frap
{
    public class UpdateService : MonoBehaviour, IUpdateService
    {
        public event Action OnUpdate;

        private void Update()
        {
            OnUpdate?.Invoke();
        }
    }
}