using UnityEngine;

public class Field : MonoBehaviour
{
    [SerializeField] private Spawner _spawner;

    private void Start()
    {
        _spawner.StartSpawning();
    }
}