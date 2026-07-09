using Unity.Cinemachine;
using UnityEngine;

namespace ZombieWar.CameraSystem
{
    /// <summary>
    /// Gắn script này vào 1 GameObject quản lý camera trong scene (ví dụ "CameraRig").
    /// Nhiệm vụ: gán Follow/LookAt target cho Cinemachine Virtual Camera lúc runtime
    /// (hữu ích khi Player được Instantiate động thay vì đặt sẵn trong scene).
    ///
    /// Setup Cinemachine trong Editor (làm 1 lần):
    ///  1. Window > Package Manager > cài "Cinemachine" nếu chưa có.
    ///  2. GameObject > Cinemachine > Virtual Camera.
    ///  3. Đặt Position camera ở góc top-down, ví dụ (0, 12, -6), Rotation X ~ 60 độ
    ///     (điều chỉnh để vừa khung nhìn - đây là style "top-down 3/4" phổ biến cho game bắn zombie).
    ///  4. Body: chọn "Framing Transposer" (theo player mượt, có damping).
    ///     - Camera Distance: 10-14
    ///     - X/Y Damping: 0.5-1 (mượt, không giật khi player đổi hướng đột ngột)
    ///  5. Aim: "Do Nothing" (vì góc top-down cố định, không cần camera xoay nhìn theo player).
    ///  6. Kéo Player vào Follow field (script này set tự động nếu Player spawn runtime).
    /// </summary>

    public class CameraSetup : MonoBehaviour
    {
        [SerializeField] private CinemachineCamera virtualCamera;
        [SerializeField] private Transform playerTarget;

        private void Start()
        {
            if (virtualCamera == null)
            {
                virtualCamera = GetComponentInChildren<CinemachineCamera>();
            }

            if (playerTarget == null)
            {
                // Fallback: tìm player theo Tag "Player" nếu chưa gán tay trong Inspector
                GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
                if (playerObj != null) playerTarget = playerObj.transform;
            }

            BindTarget(playerTarget);
        }

        public void BindTarget(Transform target)
        {
            if (virtualCamera == null || target == null) return;
            virtualCamera.Follow = target;
            // LookAt để trống vì Aim = Do Nothing (góc top-down cố định)
        }
    }
}