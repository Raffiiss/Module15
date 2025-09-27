using UnityEngine;

public class Character : MonoBehaviour
{
    private float _rotationY = 0;
    private float _rotationX = 0;
    private float _positionY = 1.76f;
    private float _rightBoundary = 50;
    private float _leftBoundary = -50;
    private float _speed = 5f;
    private float _health = 50f;
    private bool isMovingForward = false;
    private bool isMovingBack = false;

    [SerializeField] private Inventory inventory;
    [SerializeField] private Transform attachPoint;
    [SerializeField] private Explosion explosion;
    private Item item;

    public float Speed 
    {
        get => _speed; 

        set
        {
            if (value < 0)
                _speed = 5f;
            else
                _speed = value;
        }
    }

    public float Health
    {
        get => _health;

        set
        {
            if (value < 0)
                _health = 5f;
            else
                _health = value;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Item"))
        {
            item = other.GetComponent<Item>();

            if(inventory.isOccupied == false)
            {
                if (item != null)
                {
                    inventory.SetItem(item);
                    other.transform.SetParent(attachPoint);
                    other.transform.localPosition = Vector3.zero;
                    if (item.Name == "Банан")
                        other.transform.localRotation = Quaternion.Euler(0, 85, 165);
                    else
                        other.transform.localRotation = Quaternion.identity;
                }
            }           
        } 
    }

    private void Use()
    {
        if (inventory.isOccupied == true)
        {
            item.Effect(GetComponent<Character>());
            inventory.ClearItem();
            explosion.ExplosionPlay();
        }          
    }

    private void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        isMovingForward = Input.GetKey(KeyCode.W);
        isMovingBack = Input.GetKey(KeyCode.S);
        if(Input.GetKey(KeyCode.F))
        {
            Use();
        }
        RotationRequest();
    }

    private void FixedUpdate()
    {
        Run();
        Rotation();
    }

    private void Run()
    {
        if (isMovingForward)
            ProcessMoveTo(transform, Vector3.forward, Space.Self);
        if (isMovingBack)
            ProcessMoveTo(transform, Vector3.back, Space.Self);

        Vector3 _currentPosition = transform.position;
        _currentPosition.y = _positionY;
        transform.position = _currentPosition;
    }

    private void Rotation() => transform.rotation = Quaternion.Euler(_rotationX, _rotationY, 0);

    private void RotationRequest()
    {
        float aroundYRotation = Input.GetAxis("Mouse Y");
        float aroundXRotation = Input.GetAxis("Mouse X");

        _rotationX -= aroundYRotation;
        _rotationY += aroundXRotation;

        if (_rotationX > _rightBoundary)
            _rotationX = _rightBoundary;

        if (_rotationX < _leftBoundary)
            _rotationX = _leftBoundary;
    }
    private void ProcessMoveTo(Transform transform, Vector3 direction, UnityEngine.Space Space)
        => transform.Translate(direction * _speed * Time.deltaTime, Space);
}
