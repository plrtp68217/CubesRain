using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

public class Spawner : MonoBehaviour
{
    [SerializeField] private Cube _prefab;
    [SerializeField] private float _spawnRadius;

    [SerializeField] private float _minDestroyDelay = 2f;
    [SerializeField] private float _maxDestroyDelay = 5f;

    [SerializeField] private float _initialSpawnDelay = 0f;
    [SerializeField] private float _spawnInterval = 0.2f;

    private ObjectPool<Cube> _pool;

    public Vector3 Position => transform.position;

    private void Awake()
    {
        _pool = new ObjectPool<Cube>(
            createFunc: OnCreateObject,
            actionOnGet: OnGetObject,
            actionOnRelease: OnReleaseObject,
            actionOnDestroy: OnDestroyObject,
            collectionCheck: true,
            defaultCapacity: 10,
            maxSize: 50
            );
    }

    private void OnDisable()
    {
        _pool.Clear();
    }

    public void StartSpawning()
    {
        InvokeRepeating(nameof(GetCube), _initialSpawnDelay, _spawnInterval);
    }

    private void GetCube()
    {
        _pool.Get();
    }

    private void OnDeactivating(Cube cube)
    {
        StartCoroutine(DeactivateWithDelay(cube));
    }

    private IEnumerator DeactivateWithDelay(Cube cube)
    {
        float delay = Random.Range(_minDestroyDelay, _maxDestroyDelay);

        yield return new WaitForSeconds(delay);

        _pool.Release(cube);
    }

    private Cube OnCreateObject()
    {
        Cube cube = Instantiate(_prefab);

        cube.Deactivating += OnDeactivating;

        return cube;
    }

    private void OnGetObject(Cube cube)
    {
        cube.transform.position = GetSpawnPosition();
        cube.ResetState();
        cube.gameObject.SetActive(true);
    }

    private void OnReleaseObject(Cube cube)
    {
        cube.gameObject.SetActive(false);
    }

    private void OnDestroyObject(Cube cube)
    {
        cube.Deactivating -= OnDeactivating;

        Destroy(cube.gameObject);
    }

    private Vector3 GetSpawnPosition()
    {
        Vector2 randomPoint2D = Random.insideUnitCircle * _spawnRadius;

        Vector3 spawnPosition = new(
            randomPoint2D.x + Position.x,
            Position.y,
            randomPoint2D.y + Position.z
        );

        return spawnPosition;
    }
}