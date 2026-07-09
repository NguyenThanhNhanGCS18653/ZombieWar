using UnityEngine;
using ZombieWar.Player;

namespace ZombieWar.Player
{
    /// <summary>
    /// Điều khiển di chuyển Player theo góc nhìn top-down.
    /// Dùng CharacterController thay vì Rigidbody vì:
    ///  - Kiểm soát chuyển động chính xác, không bị vật lý đẩy lung tung khi va chạm zombie
    ///  - Dễ kết hợp animation-driven turning
    /// Player xoay mặt theo hướng di chuyển (World Space, không phụ thuộc hướng camera vì camera cố định top-down).
    /// </summary>

    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Input Source")]
        [Tooltip("Kéo thả VirtualJoystick vào đây")]
        [SerializeField] private VirtualJoystick joystick;

        [Header("Movement")]
        [SerializeField] private float moveSpeed = 4.5f;
        [SerializeField] private float rotationSpeed = 12f;
        [SerializeField] private float gravity = -9.81f;

        [Header("Animation (đọc ở bước sau - Ngày 2)")]
        [SerializeField] private Animator animator;
        private static readonly int SpeedParam = Animator.StringToHash("Speed");

        private CharacterController _controller;
        private Vector3 _velocity;
        private Vector3 _moveDirection;

        // Public để các hệ thống khác (Weapon, Animator) đọc trạng thái di chuyển
        public float CurrentSpeed01 { get; private set; }
        public Vector3 MoveDirection => _moveDirection;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            if (animator == null) animator = GetComponentInChildren<Animator>();
        }

        private void Update()
        {
            ReadInput();
            ApplyGravity();
            Move();
            Rotate();
            UpdateAnimator();
        }

        private void ReadInput()
        {
            float h = 0f, v = 0f;

            if (joystick != null)
            {
                h = joystick.Horizontal;
                v = joystick.Vertical;
            }
            else
            {
                // Fallback test bằng bàn phím khi chạy thử trong Editor (Play Mode) chưa gắn joystick
                h = Input.GetAxisRaw("Horizontal");
                v = Input.GetAxisRaw("Vertical");
            }

            // Top-down: trục X joystick -> X thế giới, trục Y joystick -> Z thế giới
            _moveDirection = new Vector3(h, 0f, v);
            if (_moveDirection.magnitude > 1f) _moveDirection.Normalize();

            CurrentSpeed01 = _moveDirection.magnitude;
        }

        private void Move()
        {
            Vector3 horizontalMove = _moveDirection * moveSpeed;
            Vector3 finalMove = horizontalMove + Vector3.up * _velocity.y;
            _controller.Move(finalMove * Time.deltaTime);
        }

        private void ApplyGravity()
        {
            if (_controller.isGrounded && _velocity.y < 0)
            {
                _velocity.y = -2f; // giữ nhân vật bám đất ổn định trên dốc (dùng cho Level 2)
            }
            _velocity.y += gravity * Time.deltaTime;
        }

        private void Rotate()
        {
            if (_moveDirection.sqrMagnitude < 0.01f) return;

            Quaternion targetRotation = Quaternion.LookRotation(_moveDirection, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        private void UpdateAnimator()
        {
            if (animator != null)
            {
                animator.SetFloat(SpeedParam, CurrentSpeed01, 0.1f, Time.deltaTime);
            }
        }
    }
}