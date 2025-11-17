using System.Collections;
using UnityEngine;

public class ResourceSpawner : Spawner<Resource>
{
    [SerializeField] private Terrain _terrain;
    [SerializeField] private float _spawnDelay = 1f;

    private Vector3 _spawnPosition;
    private Vector3 _offsetY = Vector3.up * 0.1f;
    private float _terrainHeight;

    private void Start() =>
        StartCoroutine(SpawnResources());

    private IEnumerator SpawnResources()
    {
        WaitForSeconds wait = new(_spawnDelay);

        while (enabled)
        {
            _spawnPosition = GetSpawnPosition();
            _terrainHeight = _terrain.SampleHeight(_spawnPosition);
            _spawnPosition.y = _terrainHeight;

            Pool.Get().transform.position = _spawnPosition + _offsetY;

            yield return wait;
        }
    }
}