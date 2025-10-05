using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Worm
{
    private float _dir;
    private float _wormSensitivity;
    private Vector2Int _currentPos;
    private Func<int, int, float> _generator;

    public Worm(float originalDir, float wormSensitivity, Vector2Int originalPos, Func<int, int, float> generator)
    {
        _dir = originalDir;
        _wormSensitivity = wormSensitivity;
        _currentPos = originalPos;
        _generator = generator;
    }

    public Vector2Int GenerateWorm()
    {
        float weight = 2 * _generator(_currentPos.x, _currentPos.y) - 1;
        _dir = (360 + _dir + (90 * weight * _wormSensitivity)) % 360;
        int snapDir = (int)(_dir / 45) * 45;
        return _currentPos += Vector2Int.RoundToInt(new Vector2(Mathf.Cos(snapDir), Mathf.Sin(snapDir)));
    }
}
