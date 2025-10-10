using System;
using UnityEngine;

public class Mine : MonoBehaviour
{
    [SerializeField] private Color _inactiveColor;
    [SerializeField] private Color _activeColor;
    [SerializeField] private float _activationDelay;

    public event EventHandler OnDestroyEvent;

    private SpriteRenderer _renderer;
    private float _timer;
    private bool _isActive;



    private void Start()
    {
        _timer = 0;
        _isActive = false;
        _renderer = GetComponent<SpriteRenderer>();
        _renderer.color = _inactiveColor;
    }

    private void Update()
    {
        if(_isActive)
        {
            // Logic here?
            return;
        }

        _timer += Time.deltaTime;
        if (_timer >= _activationDelay)
        {
            _isActive = true;
            _renderer.color = _activeColor;
        }
    }

    private void OnDestroy()
    {
        OnDestroyEvent?.Invoke(this, null);
    }
}
