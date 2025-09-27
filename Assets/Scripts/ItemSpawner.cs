using System.Collections.Generic;
using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    private float _time;

    [SerializeField] private float _cooldown;
    [SerializeField] private List<Item> _items;
    [SerializeField] private List<SpawnPoint> _spawnPoints;

    private void Update()
    {
        _time += Time.deltaTime;

        if(_time >= _cooldown)
        {
            List<SpawnPoint> emptyPoints = GetEmptyPoints(); 

            if(emptyPoints.Count == 0)
            {
                _time = 0;
                return;
            }    

            SpawnPoint spawnPoint = emptyPoints[Random.Range(0, emptyPoints.Count)];

            Item item = Instantiate(_items[Random.Range(0, _items.Count)], spawnPoint.Position, Quaternion.identity);

            spawnPoint.Occupy(item);

            _time = 0;
        }
    }

    private List <SpawnPoint> GetEmptyPoints()
    {
        List<SpawnPoint> emptyPoints = new List<SpawnPoint>();

        foreach (SpawnPoint point in _spawnPoints)
            if (point.IsEmpty)
                emptyPoints.Add(point);

        return emptyPoints;
    }
}
