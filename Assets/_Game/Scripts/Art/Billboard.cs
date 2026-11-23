using UnityEngine;
using Unity.Cinemachine;

public class SpriteBillboard : MonoBehaviour
{
    [SerializeField] private bool lockVerticalRotation = true;

    [SerializeField] private CinemachineCamera _followCamera;

    private void LateUpdate()
    {
        if (_followCamera == null) return;

        if (lockVerticalRotation)
        {
            // Rotates only around the Y-axis (best for characters, health bars, or standing sprites)
            Vector3 cameraForward = _followCamera.transform.forward;
            cameraForward.y = 0f;

            if (cameraForward.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.LookRotation(cameraForward);
            }
        }
        else
        {
            // Aligns completely parallel to the camera plane (best for floating icons or particles)
            transform.rotation = _followCamera.transform.rotation;
        }
    }
}