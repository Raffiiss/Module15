using UnityEngine;

public class Banana: Item
{
    [SerializeField] private GameObject _bullet;
    public override string Name => "Банан";

    public override void Effect(Character character)
    {
        Instantiate(_bullet, transform.position, Quaternion.identity);
        Debug.Log($"Бах!");
    }
}
