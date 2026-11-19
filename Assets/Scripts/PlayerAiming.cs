using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAiming : MonoBehaviour
{
    [SerializeField] private float _turnSpeed = 100f;
    [SerializeField] private float _lookUpSpeed = 50f;
    [SerializeField] private Transform _cameraRoot;

    private InputAction _lookAction;
    private Vector2 _lookInput;
    private float _pitch;

    private void Start()
    {
        _lookAction = InputSystem.actions["Look"];
        _lookAction.Enable();
    }

    private void OnEnable() 
    { 
        Cursor.lockState = CursorLockMode.Locked; 
        Cursor.visible = false;
    }

    private void OnDisable() 
    { 
        Cursor.lockState = CursorLockMode.None; 
        Cursor.visible = true;
    }

    private void Update()
    {
#if UNITY_EDITOR
        if (Time.time < 1f) return;
#endif

        _lookInput = _lookAction.ReadValue<Vector2>();
        UpdateYaw();
        UpdatePitch();
    }

    private void UpdateYaw() => transform.Rotate(Vector3.up, _lookInput.x * _turnSpeed * Time.deltaTime);

    private void UpdatePitch()
    {
        _pitch -= _lookInput.y * _turnSpeed * Time.deltaTime;
        _pitch = Mathf.Clamp(_pitch, -80f, 80f);
        _cameraRoot.localEulerAngles = new Vector3(_pitch, 0, 0);
    }

}
