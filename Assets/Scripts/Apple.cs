using UnityEngine;

public class Apple : Item
{
    [SerializeField] private float _healthMagnitude = 10f;
    public override string Name => "яблоко";

    public override void Effect(Character character)
    {
        character.Health += _healthMagnitude;
        Debug.Log($"¬аше здоровье теперь равно {character.Health}");
    }
}
