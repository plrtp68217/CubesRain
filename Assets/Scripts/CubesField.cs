using UnityEngine;

public class CubesField : MonoBehaviour
{
    [SerializeField] private CubeSpawner _spawner;

    private void Start()
    {
        _spawner.StartSpawning();
    }
}
