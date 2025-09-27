using UnityEngine;

public class Pepper : Item
{
    public override string Name => "Острый перец";
    [SerializeField] private float _speedMagnitude = 2f;

    public override void Effect(Character character)
    {
        character.Speed += _speedMagnitude;
        Debug.Log($"Ваша скорость теперь равна {character.Speed}");
    }
}
