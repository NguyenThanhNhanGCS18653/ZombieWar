using UnityEngine;
using ZombieWar.Weapons;

namespace ZombieWar.Player
{
    /// <summary>
    /// Chỉ chịu trách nhiệm ĐỌC trạng thái từ PlayerController/WeaponBase và SET animator params.
    /// Không chứa logic gameplay (input, di chuyển, bắn) -> tách biệt rõ ràng theo nguyên tắc
    /// Single Responsibility, dễ debug khi animation sai mà không đụng vào logic di chuyển/bắn.
    ///
    /// Setup Animator Controller trong Editor:
    ///  1. Tạo Animator Controller, gắn vào Animator component của model Soldier.
    ///  2. Layer 0 "Base Layer": Blend Tree 1D hoặc 2D với param "Speed" (float, 0 = Idle, 1 = Run).
    ///  3. Thêm Layer mới, đặt tên "UpperBody":
    ///     - Weight: có thể để 1 mặc định, hoặc set qua code (animator.SetLayerWeight) nếu muốn
    ///       Idle không bị ảnh hưởng bởi shoot pose lúc không bắn.
    ///     - Avatar Mask: tạo 1 Avatar Mask chỉ tick phần Spine/Arms trở lên (không tick chân)
    ///       để chạy (Base Layer) và bắn (Upper Body) không đè lên nhau.
    ///     - Trong layer này tạo state "Shoot" (animation bắn súng), transition qua lại với "Empty"
    ///       dựa theo Bool param "IsShooting".
    ///  4. Thêm Trigger "FireShot" nếu muốn bắn 1 phát riêng biệt kiểu "Play One Shot" thay vì giữ bool
    ///     (dùng cho súng bắn phát một); còn "IsShooting" bool phù hợp cho súng bắn liên thanh khi giữ nút.
    /// </summary>

    [RequireComponent(typeof(PlayerController))]
    public class PlayerAnimatorController : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private PlayerController playerController;
        [SerializeField] private WeaponBase currentWeapon;

        private static readonly int SpeedParam = Animator.StringToHash("Speed");
        private static readonly int IsShootingParam = Animator.StringToHash("IsShooting");
        private static readonly int FireShotTrigger = Animator.StringToHash("FireShot");
        private static readonly int IsReloadingParam = Animator.StringToHash("IsReloading");

        [Header("Smoothing")]
        [SerializeField] private float speedDampTime = 0.1f;

        private bool _isShootingHeld;

        private void Awake()
        {
            if (animator == null) animator = GetComponentInChildren<Animator>();
            if (playerController == null) playerController = GetComponent<PlayerController>();
        }

        private void OnEnable()
        {
            BindWeaponEvents(currentWeapon);
        }

        private void OnDisable()
        {
            UnbindWeaponEvents(currentWeapon);
        }

        private void Update()
        {
            if (animator == null || playerController == null) return;

            animator.SetFloat(SpeedParam, playerController.CurrentSpeed01, speedDampTime, Time.deltaTime);
        }

        /// <summary>Gọi khi player switch súng (WeaponSwitcher sẽ gọi hàm này ở bước sau).</summary>
        public void SetCurrentWeapon(WeaponBase weapon)
        {
            UnbindWeaponEvents(currentWeapon);
            currentWeapon = weapon;
            BindWeaponEvents(currentWeapon);
        }

        /// <summary>Gọi liên tục khi người chơi giữ nút bắn (súng liên thanh) - PlayerShooting sẽ gọi.</summary>
        public void SetShootingHeld(bool isHeld)
        {
            _isShootingHeld = isHeld;
            if (animator != null) animator.SetBool(IsShootingParam, isHeld);
        }

        private void BindWeaponEvents(WeaponBase weapon)
        {
            if (weapon == null) return;
            weapon.OnFired += HandleWeaponFired;
            weapon.OnReloadStart += HandleReloadStart;
            weapon.OnReloadEnd += HandleReloadEnd;
        }

        private void UnbindWeaponEvents(WeaponBase weapon)
        {
            if (weapon == null) return;
            weapon.OnFired -= HandleWeaponFired;
            weapon.OnReloadStart -= HandleReloadStart;
            weapon.OnReloadEnd -= HandleReloadEnd;
        }

        private void HandleWeaponFired()
        {
            // Trigger dùng cho animation "giật" 1 phát trên Upper Body mỗi lần bắn,
            // độc lập với bool IsShooting (bool dùng để giữ pose ngắm/bắn liên thanh).
            if (animator != null) animator.SetTrigger(FireShotTrigger);
        }

        private void HandleReloadStart()
        {
            if (animator != null) animator.SetBool(IsReloadingParam, true);
        }

        private void HandleReloadEnd()
        {
            if (animator != null) animator.SetBool(IsReloadingParam, false);
        }
    }
}
