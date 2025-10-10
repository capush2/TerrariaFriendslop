using System.Collections.Generic;
using UnityEngine;

public class MineLayer : MonoBehaviour
{
    [SerializeField] private float _layingPeriod;
    [SerializeField] private float _layingDistance;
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

            bool isLayingTooClose = false;
            foreach(Mine mine in _mineList)
            {
                if (Vector3.Distance(transform.position, mine.transform.position) < _layingDistance)
                {
                    isLayingTooClose = true;
                }
            }

            if(isLayingTooClose)
            {
                return;
            }

            Mine mineInstance = Instantiate(_minePrefab, transform.position, Quaternion.identity);
            _mineList.Add(mineInstance);
            mineInstance.OnDestroyEvent += Mine_OnDestroyEvent;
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
