using UnityEngine;

[CreateAssetMenu(menuName = "FieldOfViewSO")]
public class FieldOfViewSO : ScriptableObject
{
    public float FOV;
    public int RayCount;
    public float ViewDistance;
}
