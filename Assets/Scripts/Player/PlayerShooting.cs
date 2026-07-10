using UnityEngine;
using ZombieWar.Weapons;

namespace ZombieWar.Player
{
    /// <summary>
    /// Cầu nối giữa Input (nút bắn trên UI mobile) và WeaponSystem/AnimatorController.
    /// Tách riêng khỏi PlayerController (di chuyển) và WeaponBase (logic súng) theo đúng
    /// nguyên tắc mỗi script 1 trách nhiệm.
    ///
    /// Setup UI Fire Button:
    ///  1. Canvas > UI > Button, đặt góc phải màn hình (đối xứng joystick bên trái).
    ///  2. Dùng Event Trigger component trên Button (thay vì OnClick) để bắt được PointerDown/PointerUp,
    ///     vì súng liên thanh cần biết lúc nào bắt đầu/ngừng GIỮ nút, không chỉ 1 lần click:
    ///       - PointerDown -> gọi PlayerShooting.StartShooting()
    ///       - PointerUp   -> gọi PlayerShooting.StopShooting()
    ///  3. Kéo GameObject Player vào field tương ứng khi setup Event Trigger trong Inspector.
    /// </summary>
    
    public class PlayerShooting : MonoBehaviour
    {
        [SerializeField] private WeaponBase weapon;
        [SerializeField] private PlayerAnimatorController animatorController;

        private bool _isHoldingFire;

        private void Awake()
        {
            if (weapon == null) weapon = GetComponentInChildren<WeaponBase>();
            if (animatorController == null) animatorController = GetComponent<PlayerAnimatorController>();

            if (animatorController != null && weapon != null)
            {
                animatorController.SetCurrentWeapon(weapon);
            }
        }

        private void Update()
        {
            // Fallback test bằng chuột trong Editor: giữ chuột trái = bắn liên thanh
            if (Input.GetMouseButtonDown(0)) StartShooting();
            if (Input.GetMouseButtonUp(0)) StopShooting();

            if (_isHoldingFire && weapon != null)
            {
                weapon.Fire();
            }
        }

        /// <summary>Gọi từ Event Trigger (PointerDown) của nút Fire trên UI.</summary>
        public void StartShooting()
        {
            _isHoldingFire = true;
            animatorController?.SetShootingHeld(true);
        }

        /// <summary>Gọi từ Event Trigger (PointerUp) của nút Fire trên UI.</summary>
        public void StopShooting()
        {
            _isHoldingFire = false;
            animatorController?.SetShootingHeld(false);
        }

        /// <summary>Gọi từ nút Reload trên UI nếu muốn cho phép reload chủ động thay vì tự động khi hết đạn.</summary>
        public void ManualReload()
        {
            weapon?.Reload();
        }
    }
}
