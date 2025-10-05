using UnityEngine;

public class FieldOfView : MonoBehaviour
{
    [SerializeField] private FieldOfViewSO _fovSO;
    [SerializeField] private LayerMask _wallLayer;

    [Button("PreBakeMesh", "Bake Mesh")]
    public bool BakeMeshButton;

    private Mesh _mesh;
    private float _median;

    private void Start()
    {
        _mesh = new Mesh();
        GetComponent<MeshFilter>().mesh = _mesh;
    }

    private void LateUpdate()
    {
        BakeMesh();
    }

    public void SetParameters(FieldOfViewSO fovSO)
    {
        _fovSO = fovSO;
    }

    public void SetMedian(float median)
    {
        _median = median;
    }

    // Inspector purposes only
    private void PreBakeMesh()
    {
        Start();
        BakeMesh();
    }

    private void BakeMesh()
    {
        float angle = _median + _fovSO.FOV / 2f;
        float angleIncrease = _fovSO.FOV / _fovSO.RayCount;

        Vector3[] vertices = new Vector3[_fovSO.RayCount + 2];
        Vector2[] uv = new Vector2[vertices.Length];
        int[] triangles = new int[_fovSO.RayCount * 3];

        vertices[0] = Vector3.zero;

        int vertexIndex = 1;
        int triangleIndex = 0;
        for (int i = 0; i <= _fovSO.RayCount; i++)
        {
            Vector3 rayDirection = Vector3Extension.GetVectorFromAngle(angle);
            Vector3 vertex;
            RaycastHit2D hit = Physics2D.Raycast(transform.position, rayDirection, _fovSO.ViewDistance, _wallLayer);

            if (hit.collider == null)
            {
                vertex = rayDirection * _fovSO.ViewDistance;
            }
            else
            {
                vertex = new Vector3(hit.point.x, hit.point.y) - transform.position;
            }

            vertices[vertexIndex] = vertex;

            if (i > 0)
            {
                triangles[triangleIndex] = 0;
                triangles[triangleIndex + 1] = vertexIndex - 1;
                triangles[triangleIndex + 2] = vertexIndex;

                triangleIndex += 3;
            }

            vertexIndex++;
            angle -= angleIncrease;
        }

        _mesh.vertices = vertices;
        _mesh.uv = uv;
        _mesh.triangles = triangles;

        _mesh.RecalculateBounds();
    }
}
