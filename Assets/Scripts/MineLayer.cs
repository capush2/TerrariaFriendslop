using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MineLayer : MonoBehaviour
{
    [SerializeField] private float _layingPeriod;
    [SerializeField] private Mine _minePrefab;

    private List<Mine> _mineList;
    private float _timer;

    private void Start()
    {
        _timer = 0;
        _mineList = new();
    }

    private void Update()
    {
        _timer += Time.deltaTime;
        if (_timer > _layingPeriod)
        {
            _timer = 0f;
            Mine mine = Instantiate(_minePrefab, transform.position, Quaternion.identity);
            mine.OnDestroyEvent += Mine_OnDestroyEvent;
        }
    }

    private void Mine_OnDestroyEvent(object sender, System.EventArgs e)
    {
        if(sender is Mine mine)
        {
            _mineList.Remove(mine);
        }
    }
}
