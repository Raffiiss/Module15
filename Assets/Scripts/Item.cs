using UnityEngine;

public abstract class Item : MonoBehaviour
{
    private float _time;
    

    [SerializeField] private float _rotateSpeed;
    [SerializeField] private float _destroyTime;

    public Vector3 _defaultPosition;
    public bool _isTaken = false;
    public abstract string Name { get;}

    public abstract void Effect(Character character);

   

    private void Start()
    {
        _defaultPosition = transform.position;
        Invoke("DestroyItem", _destroyTime);
    }

    protected void Update()
    {
        _time = Time.deltaTime * 5;

        if (_isTaken == false)
        {
            transform.Rotate(Vector3.up, _time * _rotateSpeed);
            transform.position = _defaultPosition + Vector3.up * Mathf.Sin(_time / 5);
        }
        else
        {
            CancelInvoke("DestroyItem");
        }
    }

    private void DestroyItem() => Destroy(gameObject);

   
}
