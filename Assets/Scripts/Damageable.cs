using System.Collections.Generic;
using UnityEngine;

public class Damageable : MonoBehaviour
{
    [SerializeField] private float _hpMax;
    [SerializeField] private ParticleSystem _deathParticlePrefab;
    [SerializeField] private List<GameObject> _disableOnDeath;

    [HideInInspector] public bool IsAlive;

    private float _hp;

    private void Start()
    {
        IsAlive = true;
        _hp = _hpMax;
    }

    private void Update()
    {
        if (!IsAlive)
        {
            return;
        }

        if(_hp <= 0f)
        {
            IsAlive = false;
            Instantiate(_deathParticlePrefab, transform.position, Quaternion.identity);
            foreach (GameObject item in _disableOnDeath)
            {
                item.SetActive(false);
            }
        }
    }

    public void Damage(float damage)
    {
        _hp -= damage;
    }
}
