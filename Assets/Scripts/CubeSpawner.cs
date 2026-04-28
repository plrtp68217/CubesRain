using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

public class CubeSpawner : MonoBehaviour
{
    [SerializeField] private Cube _prefab;
    [SerializeField] private float _spawnRadius;

    private readonly float minDestroyDelay = 2f;
    private readonly float maxDestroyDelay = 5f;

    private ObjectPool<Cube> _pool;

    public Vector3 SpawnerPosition => transform.position;


    private void Awake()
    {
        _pool = new ObjectPool<Cube>(
            createFunc: OnCreateCube,
            actionOnGet: OnGetCube,
            actionOnRelease: OnReleaseCube,
            actionOnDestroy: OnDestroyCube,
            collectionCheck: true,
            defaultCapacity: 10,
            maxSize: 50
            );
    }

    public void StartSpawning()
    {
        InvokeRepeating(nameof(GetCube), 0f, 0.2f);
    }

    private void GetCube()
    {
        _pool.Get();
    }

    private Cube OnCreateCube()
    {
        Cube cube = Instantiate(_prefab);

        cube.Destroying += OnDestroying;

        return cube;
    }

    private void OnDestroying(Cube cube)
    {
        StartCoroutine(DestroyWithDelay(cube));
    }

    private IEnumerator DestroyWithDelay(Cube cube)
    {
        float delay = Random.Range(minDestroyDelay, maxDestroyDelay);

        yield return new WaitForSeconds(delay);

        _pool.Release(cube);
    }

    private void OnGetCube(Cube cube)
    {
        cube.transform.position = GetSpawnPosition();
        cube.ResetState();
        cube.gameObject.SetActive(true);
    }

    private void OnReleaseCube(Cube cube)
    {
        cube.gameObject.SetActive(false);
    }

    private void OnDestroyCube(Cube cube)
    {
        Destroy(cube.gameObject);
    }

    private Vector3 GetSpawnPosition()
    {
        Vector2 randomPoint2D = Random.insideUnitCircle * _spawnRadius;

        Vector3 spawnPosition = new(
            randomPoint2D.x + SpawnerPosition.x,
            SpawnerPosition.y,
            randomPoint2D.y + SpawnerPosition.z
        );

        return spawnPosition;
    }
}