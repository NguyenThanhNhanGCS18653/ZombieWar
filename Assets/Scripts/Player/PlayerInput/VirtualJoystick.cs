using UnityEngine;
using UnityEngine.EventSystems;

namespace ZombieWar.Player
{
    /// <summary>
    /// Virtual Joystick UI - gắn vào 1 GameObject UI (Image nền + Image handle con).
    /// Xuất ra Input.Horizontal / Input.Vertical dạng Vector2 (-1..1) cho PlayerController đọc.
    /// Setup trong Editor:
    ///   Canvas (Screen Space - Overlay)
    ///     └─ JoystickBackground (Image, Anchor bottom-left, ~150x150)
    ///          └─ JoystickHandle (Image, con của Background, ~70x70)
    ///   Gắn script này vào JoystickBackground, kéo JoystickHandle vào field "handle".
    /// </summary>
    

    public class VirtualJoystick : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
    {
        [Header("References")]
        [SerializeField] private RectTransform background;
        [SerializeField] private RectTransform handle;

        [Header("Settings")]
        [SerializeField] private float handleRange = 1f; // giới hạn di chuyển handle (theo bán kính background)
        [SerializeField] private bool snapBackOnRelease = true;

        // Public output, PlayerController sẽ đọc giá trị này
        public Vector2 InputDirection { get; private set; } = Vector2.zero;

        private Vector2 _inputVector = Vector2.zero;

        private void Awake()
        {
            if (background == null) background = GetComponent<RectTransform>();
        }

        public void OnDrag(PointerEventData eventData)
        {
            Vector2 position;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                background,
                eventData.position,
                eventData.pressEventCamera,
                out position);

            // Chuẩn hóa theo kích thước background
            position.x = (position.x / background.sizeDelta.x) * 2f;
            position.y = (position.y / background.sizeDelta.y) * 2f;

            _inputVector = new Vector2(position.x, position.y);
            _inputVector = (_inputVector.magnitude > 1f) ? _inputVector.normalized : _inputVector;

            handle.anchoredPosition = new Vector2(
                _inputVector.x * (background.sizeDelta.x / 2f) * handleRange,
                _inputVector.y * (background.sizeDelta.y / 2f) * handleRange);

            InputDirection = _inputVector;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            OnDrag(eventData);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _inputVector = Vector2.zero;
            InputDirection = Vector2.zero;
            if (snapBackOnRelease)
            {
                handle.anchoredPosition = Vector2.zero;
            }
        }

        public float Horizontal => InputDirection.x;
        public float Vertical => InputDirection.y;
    }
}
