using System.Collections;
using UnityEngine;

namespace Flip.Managers
{
    /// <summary>
    /// Follows the player smoothly and handles 180-degree Z-axis camera rotation on gravity flip.
    /// </summary>
    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] private float smoothSpeed = 8f;
        [SerializeField] private float fixedY = 0f;
        [SerializeField] private float rotateDuration = 0.5f;

        private Transform _target;
        private float _currentZAngle;
        private float _targetZAngle;
        private Coroutine _rotateCoroutine;

        private void LateUpdate()
        {
            if (_target == null)
            {
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null) _target = player.transform;
                else return;
            }

            Vector3 desired = new Vector3(_target.position.x, fixedY, -10f);
            transform.position = Vector3.Lerp(transform.position, desired, smoothSpeed * Time.deltaTime);
        }

        public void Rotate180()
        {
            _targetZAngle += 180f;
            if (_rotateCoroutine != null)
            {
                StopCoroutine(_rotateCoroutine);
            }
            _rotateCoroutine = StartCoroutine(SmoothRotateZ(_targetZAngle));
        }

        private IEnumerator SmoothRotateZ(float targetAngle)
        {
            float duration = DeveloperSettings.Instance != null ? DeveloperSettings.Instance.CameraRotateDuration : rotateDuration;
            float startAngle = _currentZAngle;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / Mathf.Max(0.01f, duration)));
                _currentZAngle = Mathf.Lerp(startAngle, targetAngle, t);
                transform.rotation = Quaternion.Euler(0f, 0f, _currentZAngle);
                yield return null;
            }

            _currentZAngle = targetAngle;
            transform.rotation = Quaternion.Euler(0f, 0f, targetAngle);
            _rotateCoroutine = null;
        }
    }
}
