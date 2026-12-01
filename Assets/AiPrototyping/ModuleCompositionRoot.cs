using UnityEngine;

namespace Frap
{
    public class ModuleCompositionRoot : MonoBehaviour
    {
        [SerializeField]
        private GameObject _playerPrefab;

        [SerializeField]
        private GameObject _enemyPrefab;

        [SerializeField]
        private UpdateService _updateService;

        [SerializeField]
        private LayerMask _groundMask;

        private void Start()
        {
            GameObject player = Instantiate(_playerPrefab, new Vector3(0, 1, 0), new Quaternion());
            CharacterController characterController = player.GetComponent<CharacterController>();
            Camera cam = player.GetComponentInChildren<Camera>();

            PlayerMovement playerMovement = new(_updateService, characterController, _groundMask);
            FpCamera fpCamera = new(_updateService, cam, player.transform);

            PlayerManager playerManager = new();
            playerManager.AddPlayer(player.transform);

            GameObject enemy = Instantiate(_enemyPrefab, new Vector3(10, 1, 0), new Quaternion());
            VisionSensor visionSensor = new(_updateService, playerManager, enemy.transform.Find("Head").transform);
        }
    }
}