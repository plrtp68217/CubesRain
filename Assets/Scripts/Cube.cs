using System;
using System.Collections;
using UnityEngine;

public class Cube : MonoBehaviour
{
    [SerializeField] private Renderer _renderer;

    [SerializeField] private float _minDeactivationDelay = 2f;
    [SerializeField] private float _maxDeactivationDelay = 5f;

    private bool _isPlatformTouched = false;
    private Color _originalColor;
    private Coroutine _coroutine;

    public event Action<Cube> Deactivating;

    public Renderer Renderer => _renderer;

    private void Start()
    {
        _originalColor = Renderer.material.color;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (_isPlatformTouched)
        {
            return;
        }

        if (collision.gameObject.TryGetComponent(out Platform _))
        {
            _isPlatformTouched = true;

            Renderer.material.color = UnityEngine.Random.ColorHSV();

            _coroutine = StartCoroutine(DeactivatingWithDelay());
        }
    }

    private void OnDisable()
    {
        if (_coroutine != null)
        {
            StopCoroutine(DeactivatingWithDelay());
        }
    }

    private IEnumerator DeactivatingWithDelay()
    {
        float delay = UnityEngine.Random.Range(_minDeactivationDelay, _maxDeactivationDelay);

        yield return new WaitForSeconds(delay);

        Deactivating?.Invoke(this);
    }

    public void ResetState()
    {
        _isPlatformTouched = false;

        Renderer.material.color = _originalColor;

        _coroutine = null;
    }
}