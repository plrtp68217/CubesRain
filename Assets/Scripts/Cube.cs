using System;
using UnityEngine;

public class Cube : MonoBehaviour
{
    [SerializeField] private float _rayLength = 1.5f;
    [SerializeField] private Renderer _renderer;

    private Color _originalColor;

    private bool _isPlatformTouched = false;

    public event Action<Cube> Destroying;

    public Renderer Renderer => _renderer;

    private void FixedUpdate()
    {
        if (_isPlatformTouched)
        {
            return;
        }

        if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, _rayLength))
        {
            if (hit.collider.CompareTag("Platform"))
            {
                _isPlatformTouched = true;

                Renderer.material.color = UnityEngine.Random.ColorHSV();

                Destroying?.Invoke(this);
            }
        }

        Debug.DrawRay(transform.position, Vector3.down * _rayLength, Color.red);
    }

    private void Start()
    {
        _originalColor = Renderer.material.color;
    }

    public void ResetState()
    {
        _isPlatformTouched = false;
        Renderer.material.color = _originalColor;
    }
}