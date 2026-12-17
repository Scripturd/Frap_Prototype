using UnityEngine;

namespace Frap
{
    public class ChaseState
    {
        private readonly CharacterController _characterController;

        public ChaseState(CharacterController characterController)
        {
            _characterController = characterController;
        }

        public void Enter(Transform target)
        {
            Vector3 dir = (target.position - _characterController.transform.position).normalized;
            dir.y = 0f;

            _characterController.Move(10f * Time.deltaTime * dir);

            _characterController.transform.rotation = Quaternion.LookRotation(dir);            

            Debug.Log("Entering Chase State");
        }
    }
}