using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.FirstPersonMovement
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMovement : MonoBehaviour
    {
        public Transform PlayerCam;

        [Header("Movement")]
        [SerializeField] private float _moveSpeed = 7.0f;
        [SerializeField] private float _gravityScale = 20f;
        [SerializeField] private float _groundFriction = 6f;
        [SerializeField] private float _shiftMultiplier = 0.5f;
        [SerializeField] private float _runAcceleration = 14f;
        [SerializeField] private float _runDeacceleration = 10f;
        [SerializeField] private float _jumpSpeed = 8f;
        [SerializeField] private float _maxSpeed;
        [SerializeField] private float _airAcceleration = 2f;
        [SerializeField] private float _airDecceleration = 2f;
        [SerializeField] private float _airControl = 0.3f;
        
        [Header("Camera")]
        [SerializeField] private Vector2 _mouseSensitivity = new Vector2(30, 30);
        [SerializeField] private bool _invertX;
        [SerializeField] private bool _invertY;

        private float _xRot;
        private float _yRot = -90;

        private CharacterController _characterController;
        private PlayerInput _playerInput;

        private bool _wishJump;
        private Vector3 _velocity;
        private Vector2 _moveInput;
        private Vector2 _lookInput;

        public bool IsGrounded => _characterController?.isGrounded ?? false;
        public Vector3 Velocity => _velocity;

        private void Start()
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
            
            _characterController = GetComponent<CharacterController>();
            _playerInput = GetComponent<PlayerInput>();
        }

        private void Update()
        {
            _moveInput = _playerInput.actions["Move"].ReadValue<Vector2>();
            _lookInput = _playerInput.actions["Look"].ReadValue<Vector2>();

            Look();

            if (_playerInput.actions["Jump"].WasPerformedThisFrame() && IsGrounded)
            {
                _wishJump = true;
            }
            
            if (_characterController.isGrounded)
                GroundMovement();
            else
                AirMovement();

            _characterController.Move(_velocity * Time.unscaledDeltaTime);
        }
        
        private void GroundMovement()
        {
            _velocity = MovementHelper.ApplyFriction(_velocity, _groundFriction, _runDeacceleration, !_wishJump ? 1f : 0);

            Vector3 wishDir = new Vector3(_moveInput.x, 0, _moveInput.y);
            wishDir = transform.TransformDirection(wishDir);
            wishDir = wishDir.normalized;

            float wishSpeed = wishDir.magnitude;
            wishSpeed *= _moveSpeed;

            if (_playerInput.actions["Sprint"].IsPressed())
            {
                wishSpeed *= _shiftMultiplier;
            }

            _velocity = MovementHelper.Accelerate(_velocity, wishDir, wishSpeed, _runAcceleration);

            if (_wishJump)
            {
                _velocity.y = _jumpSpeed;
                _wishJump = false;
            }
        }

        private void AirMovement()
        {
            Vector3 wishDir = new Vector3(_moveInput.x, 0, _moveInput.y);
            wishDir = transform.TransformDirection(wishDir);
            wishDir = wishDir.normalized;

            float wishSpeed = wishDir.magnitude;
            wishSpeed *= _moveSpeed;
            
            float accel = Vector3.Dot(_velocity, wishDir) < 0 ? _airDecceleration : _airAcceleration;

            float wishSpeed2 = wishSpeed;
            if (_maxSpeed > 0 && wishSpeed > _maxSpeed)
                wishSpeed = _maxSpeed;

            _velocity = MovementHelper.Accelerate(_velocity, wishDir, wishSpeed, accel);

            if (_airControl > 0)
            {
                _velocity = MovementHelper.AirControl(_velocity, wishDir, _airControl, wishSpeed2);
            }
            
            _velocity.y -= _gravityScale * Time.unscaledDeltaTime;
        }

        private void Look()
        {
            float xSensitivity = _mouseSensitivity.x;
            float ySensitivity = _mouseSensitivity.y;
            xSensitivity = _invertX ? -xSensitivity : xSensitivity;
            ySensitivity = _invertY ? -ySensitivity : ySensitivity;

            _xRot -= (_lookInput.y * Time.unscaledDeltaTime) * xSensitivity * 0.5f;
            _yRot += (_lookInput.x * Time.unscaledDeltaTime) * ySensitivity * 0.5f;

            if (_xRot < -90)
                _xRot = -90;
            else if (_xRot > 90)
                _xRot = 90;

            transform.rotation = Quaternion.Euler(0, _yRot, 0);
            PlayerCam.rotation = Quaternion.Euler(_xRot, _yRot, 0);
        }
    }
}