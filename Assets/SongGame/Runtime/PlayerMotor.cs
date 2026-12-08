using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace SongGame
{
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public sealed class PlayerMotor : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float speed = 4.5f;
        private Rigidbody2D body;
        private Vector2 input;
        private bool automated;

        public static Vector2 MovementDelta(Vector2 direction, float movementSpeed, float seconds)
        {
            return Vector2.ClampMagnitude(direction, 1f) * Mathf.Max(0f, movementSpeed) * Mathf.Max(0f, seconds);
        }

        private void Awake() => body = GetComponent<Rigidbody2D>();

        private void Update()
        {
            if (automated) return;
            input = Vector2.zero;
#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) input.x -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) input.x += 1f;
            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) input.y -= 1f;
            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) input.y += 1f;
            if (keyboard.escapeKey.wasPressedThisFrame) Application.Quit();
#elif ENABLE_LEGACY_INPUT_MANAGER
            input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            if (Input.GetKeyDown(KeyCode.Escape)) Application.Quit();
#endif
        }

        private void FixedUpdate() => Step(input, Time.fixedDeltaTime);

        public void Step(Vector2 direction, float seconds)
        {
            if (body == null) body = GetComponent<Rigidbody2D>();
            body.MovePosition(body.position + MovementDelta(direction, speed, seconds));
        }

        public void SetAutomatedInput(Vector2 direction)
        {
            automated = true;
            input = direction;
        }

        private void OnGUI()
        {
            GUI.Box(new Rect(16, 16, 460, 66), "SongGame environment check\nWASD / Arrow keys: move   |   Escape: quit\nThe walls should block the player.");
        }
    }
}
