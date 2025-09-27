using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private float _speed = 20f;
    private float _destroyTime = 5;
    private Vector3 _direction;
    private void Start()
    {
        _direction = Camera.main.transform.forward;
        Destroy(gameObject, _destroyTime);
    }
    void FixedUpdate()
    {
        transform.Translate(_direction * _speed * Time.deltaTime, Space.Self);
    }
}
