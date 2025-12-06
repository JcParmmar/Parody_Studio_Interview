using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Values")]
    [SerializeField] private float playerSpeed = 5.0f;
    [SerializeField] private float jumpHeight = 1.5f;
    [SerializeField] private float gravityValue = -9.81f;
    [SerializeField] private Animator anim;
    private Vector3 _playerVelocity;
    
    [Header("Grounded Check")]
    public float sphereOffsetY;
    public float sphereRadius;
    public LayerMask whatIsGround;
    private bool _groundedPlayer;

    [Header("Camera Values")] 
    [SerializeField] private GameObject cameraParent;
    private float _lookX;
    private float _tempX;
    [SerializeField] private Vector3 newRotation;
    [SerializeField] private GameObject hologram;
    [SerializeField] private GameObject mesh;
    
    private GameManager _gameManager;
    private InputSystem _inputSystem;

    private void Start()
    {
        _inputSystem = InputSystem.Instance;
        _gameManager = GameManager.Instance;
        
        _gameManager.OnGameOver += OnGameStop;
    }

    void Update()
    {
        if(!_gameManager.isGameStart) return;
        
        _groundedPlayer = Physics.CheckSphere(transform.position + (transform.up * sphereOffsetY), sphereRadius, whatIsGround);
        
        if (_groundedPlayer)
        {
            if (_playerVelocity.y < 0f)
                _playerVelocity.y = 0f;
        }
        
        Vector3 move = new Vector3(_inputSystem.MovementInput.x, 0, _inputSystem.MovementInput.y);
        move = Vector3.ClampMagnitude(move, 1f);

        if (move != Vector3.zero)
        {
            transform.position += transform.forward * (move.z * playerSpeed * Time.deltaTime) + transform.right * (move.x * playerSpeed * Time.deltaTime);
            anim.SetBool("Running", true);
        }
        else
        {
            anim.SetBool("Running", false);
        }
        
        if (_groundedPlayer && _inputSystem.JumpInput)
        {
            _playerVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravityValue);
        }
        
        if(!_groundedPlayer)
            _playerVelocity.y += gravityValue * Time.deltaTime;
        
        transform.position += transform.up * (_playerVelocity.y * Time.deltaTime);
        
        anim.SetBool("Jump", !_groundedPlayer);
        
        ChangeGravity();
    }

    private void ChangeGravity()
    {
        var arrowInput = _inputSystem.GravityInput;
        if (arrowInput != Vector2.zero)
        {
            newRotation = transform.rotation.eulerAngles;

            if (arrowInput.x != 0)
            {
                newRotation += 90 * arrowInput.x * transform.forward;
            }
            else if(arrowInput.y != 0)
            {
                newRotation += 90 * -arrowInput.y * transform.right;
            }
            
            hologram.SetActive(true);
            hologram.transform.localRotation = Quaternion.Euler(90 * -arrowInput.y, 0f , 90 * arrowInput.x);
        }

        if (newRotation != Vector3.zero)
        {
            if (_inputSystem.EnterKeyInput)
            {
                _playerVelocity = Vector3.zero;
                transform.rotation = hologram.transform.rotation;

                if (Physics.Raycast(transform.position, -transform.up, out var hit))
                {
                    transform.rotation = Quaternion.FromToRotation(transform.up, hit.normal.normalized) * transform.rotation;
                }
                
                newRotation = Vector3.zero;
                
                hologram.SetActive(false);
                
            }

            if (_inputSystem.EscKeyInput)
            {
                newRotation = Vector3.zero;
                hologram.SetActive(false);
                
            }
        }
    }

    public float leftRightCameraSpeed, upDownCameraSpeed;
    
    private void LateUpdate()
    {
        if(!_gameManager.isGameStart) return;
        
        float mouseX = _inputSystem.LookInput.x * leftRightCameraSpeed;
        float mouseY = _inputSystem.LookInput.y * upDownCameraSpeed;

        _lookX += -mouseY; 
        _lookX = Mathf.Clamp(_lookX, -50f, 30f);
        cameraParent.transform.localRotation = Quaternion.Euler(_lookX, 0f, 0f);

        transform.Rotate(transform.up * mouseX, Space.World);

    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1, 1, 0, 0.75F);
        Gizmos.DrawWireSphere(transform.position + (transform.up * sphereOffsetY), sphereRadius);
    }

    private void OnGameStop()
    {
        anim.SetBool("Running", false);
        anim.SetBool("Jump", !_groundedPlayer);
    }
}
