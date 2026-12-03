using UnityEngine;

namespace GrayFields
{
    [DefaultExecutionOrder(100)]
    public class GrayFieldsParallax : MonoBehaviour
    {
        [SerializeField] private Camera sceneCamera;
        [SerializeField] private Vector2 cameraFollow = new Vector2(0.84f, 0.82f);

        private Vector3 startPosition;
        private Vector3 cameraStartPosition;

        private void Awake()
        {
            startPosition = transform.position;
            if (sceneCamera != null)
                cameraStartPosition = sceneCamera.transform.position;
        }

        private void LateUpdate()
        {
            if (sceneCamera == null)
                return;

            Vector3 movement = sceneCamera.transform.position - cameraStartPosition;
            transform.position = startPosition + new Vector3(
                movement.x * cameraFollow.x,
                movement.y * cameraFollow.y,
                0f);
        }
    }
}
