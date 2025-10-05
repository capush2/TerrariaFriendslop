using UnityEngine;
using UnityEngine.InputSystem;

public class FOVPlayerTester : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private FieldOfViewSO _flashLightSO;
    [SerializeField] private FieldOfViewSO _lampSO;

    [Header("Glowstick")]
    [SerializeField] private GameObject _glowstickPrefab;
    [SerializeField] private float _throwSpeed;

    private bool _usingLamp;

    private FieldOfView _fov;

    private float _lookAngle;

    private void Start()
    {
        _fov = GetComponentInChildren<FieldOfView>();
        _usingLamp = true;
        _fov.SetParameters(_lampSO);
    }

    private void Update()
    {
        transform.position += _speed * Time.deltaTime * 
            (Input.GetAxis("Vertical") * Vector3.up + 
            Input.GetAxis("Horizontal") * Vector3.right);

        if (Input.GetMouseButtonDown(1))
        {
            ThrowGlowstick();
        }
        if (Input.GetAxis("Mouse ScrollWheel") > 0)
        {
            SwitchLight();
        }
        if (Input.GetAxis("Mouse ScrollWheel") < 0)
        {
            SwitchLight();
        }

        Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = mouseWorldPos - (Vector2)transform.position;
        _lookAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        _fov.SetMedian(_lookAngle);
    }

    private void ThrowGlowstick()
    {
        GameObject instance = Instantiate(_glowstickPrefab, transform.position, Quaternion.identity);
        Rigidbody2D rb = instance.GetComponent<Rigidbody2D>();
        rb.velocity = _throwSpeed * Vector3Extension.GetVectorFromAngle(_lookAngle);
    }

    private void SwitchLight()
    {
        Debug.Log($"Switched lights to: {(_usingLamp ? nameof(_flashLightSO) : nameof(_lampSO))}.");
        _fov.SetParameters(_usingLamp ? _flashLightSO : _lampSO);
        _usingLamp = !_usingLamp;
    }
}
