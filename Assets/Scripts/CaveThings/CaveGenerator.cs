using NavMeshPlus.Components;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Tilemaps;

public class CaveGenerator : MonoBehaviour
{
    private enum CaveTile
    {
        None,
        Floor,
        Wall,
    }
    [SerializeField] private bool _debugVisualize;
    [SerializeField] private Vector2Int _caveSize;
    [SerializeField][Range(0, 1)] private float _caveDensity;
    [SerializeField] private float _perlinSensitivity;
    [SerializeField] private GameObject _cubePrefab;
    [SerializeField] private NavMeshAgent _connectedTestAgent;
    private float[,] _weights;
    private float _xOffset;
    private float _yOffset;

    [Header("Worm")]
    [SerializeField][Range(0, 1)] private float _wormSensitivity;
    [SerializeField] private List<Vector2Int> _origins;
    private List<Worm> _worms;
    private bool[,] _wormedSpaces;

    [Header("Tiles")]
    [SerializeField] private Tile _floorTile;
    [SerializeField] private Tile _wallTile;
    [SerializeField] private Tilemap _wallLightMap;
    [SerializeField] private Tilemap _wallDarkMap;
    [SerializeField] private Tilemap _floorDarkMap;
    [SerializeField] private Tilemap _floorLightMap;
    [SerializeField] private int _caveRadius;
    [SerializeField] private int _wallThickness;
    [SerializeField] private int _brushSize;
    private CaveTile[,] _tiles;


    private GameObject[,] _debugCubes;

    private void Start()
    {
        _wormedSpaces = new bool[_caveSize.x, _caveSize.y];
        _weights = new float[_caveSize.x, _caveSize.y];
        _debugCubes = new GameObject[_caveSize.x, _caveSize.y];
        _tiles = new CaveTile[_caveSize.x, _caveSize.y];
        _worms = new();

        if(_debugVisualize)
        {
            return;
        }
        GenerateNewCave();
    }

    private void Update()
    {
        if (!_debugVisualize)
        {
            return;
        }
        if (Input.GetKeyDown(KeyCode.Z))
        {
            GenerateCave();
            DebugVisualizeCave();
        }
        if (Input.GetKey(KeyCode.X))
        {
            GenerateWorms();
        }
        if (Input.GetKeyDown(KeyCode.C))
        {
            CreateNewWorms();
        }
        if (Input.GetKeyDown(KeyCode.V))
        {
            GenerateCave();
            DebugVisualizeCave();
            CreateNewWorms();
            while(_worms.Count > 0)
            {
                GenerateWorms();
            }
        }
        if (Input.GetKeyDown(KeyCode.B))
        {
            CreateTileMap();
        }
    }

    private void GenerateNewCave()
    {
        bool mapConnected = false;

        while (!mapConnected)
        {
            Debug.Log("Generating new map.");
            GenerateCave();
            CreateNewWorms();
            while (_worms.Count > 0)
            {
                GenerateWorms();
            }
            CreateTileMap();
            BuildNavMesh();

            mapConnected = true;
            _connectedTestAgent.transform.position = new(_floorDarkMap.transform.lossyScale.x * _origins[0].x, _floorDarkMap.transform.lossyScale.y * _origins[0].y, 0f);
            foreach(Vector2Int origin in _origins)
            {
                Vector3 target = new(_floorDarkMap.transform.lossyScale.x * origin.x, _floorDarkMap.transform.lossyScale.y * origin.y, 0f);
                NavMeshPath path = new();
                if(!_connectedTestAgent.CalculatePath(target, path) || path.status != NavMeshPathStatus.PathComplete)
                {
                    mapConnected = false;
                }
            }
        }
    }

    private void BuildNavMesh()
    {
        FindObjectOfType<NavMeshSurface>().BuildNavMesh();
    }

    private void GenerateCave()
    {
        _weights = new float[_caveSize.x, _caveSize.y];
        _xOffset = Random.Range(0, 10000);
        _yOffset = Random.Range(0, 10000);
        for (int i = 0; i < _caveSize.x; i++)
        {
            for(int j = 0;  j < _caveSize.y; j++)
            {
                _weights[i,j] = GenerateWeight(i, j);
            }
        }
    }

    private float GenerateWeight(int i, int j)
    {
        return Mathf.PerlinNoise((i + _xOffset) * _perlinSensitivity, (j + _yOffset) * _perlinSensitivity);
    }

    private void GenerateWorms()
    {
        List<Worm> wormsToRemove = new();
        foreach (Worm worm in _worms)
        {
            Vector2Int pos = worm.GenerateWorm();

            if (pos.x < _caveRadius || pos.x >= _caveSize.x - _caveRadius || pos.y < _caveRadius || pos.y >= _caveSize.y - _caveRadius)
            {
                wormsToRemove.Add(worm);
                continue;
            }

            _wormedSpaces[pos.x, pos.y] = true;

            if (!_debugVisualize)
            {
                continue;
            }
            GameObject cube = _debugCubes[pos.x, pos.y];
            cube.GetComponent<MeshRenderer>().material.color = Color.blue;
        }
        foreach (Worm worm in wormsToRemove)
        {
            _worms.Remove(worm);
        }
    }

    private void CreateNewWorms()
    {
        _worms.Clear();
        foreach(Vector2Int origin in _origins)
        {
            _worms.Add(new Worm(180f, _wormSensitivity, origin, GenerateWeight));
        }
        for (int i = 0; i < _caveSize.x; i++)
        {
            for (int j = 0; j < _caveSize.y; j++)
            {
                _wormedSpaces[i, j] = false;
            }
        }
    }

    private void DebugVisualizeCave()
    {
        foreach(Transform child in transform)
        {
            Destroy(child.gameObject);
        }

        if (!_debugVisualize)
        {
            return;
        }

        for (int i = 0; i < _caveSize.x; i++)
        {
            for (int j = 0; j < _caveSize.y; j++)
            {
                GameObject instance = Instantiate(_cubePrefab, new Vector3(i, j, 0), Quaternion.identity, transform);
                instance.GetComponent<MeshRenderer>().material.color = _weights[i,j] > _caveDensity ? Color.green : Color.red;
                _debugCubes[i, j] = instance;
            }
        }
    }

    private void CreateTileMap()
    {
        for (int i = 0; i < _caveSize.x; i++)
        {
            for (int j = 0; j < _caveSize.y; j++)
            {
                _tiles[i, j] = CaveTile.None;
            }
        }
        for (int i = 0; i < _caveSize.x; i++)
        {
            for (int j = 0; j < _caveSize.y; j++)
            {
                if (_wormedSpaces[i, j])
                {
                    FloodFloor(i, j);
                }
            }
        }
        for (int i = 0; i < _caveSize.x; i++)
        {
            for (int j = 0; j < _caveSize.y; j++)
            {
                if (_tiles[i, j] == CaveTile.Floor)
                {
                    FloodWall(i, j);
                }
            }
        }
        FillTileMap();
    }

    private void FloodFloor(int posX, int posY)
    {
        for (int i = -_caveRadius; i <= _caveRadius; i++)
        {
            for (int j = -_caveRadius; j <= _caveRadius; j++)
            {
                if (posX + i < 0 || posX + i >= _caveSize.x || posY + j < 0 || posY + j >= _caveSize.y)
                {
                    continue;
                }
                if (i * i + j * j < _caveRadius * _caveRadius)
                {
                    _tiles[posX + i, posY + j] = CaveTile.Floor;
                }
            }
        }
    }

    private void FloodWall(int posX, int posY)
    {
        for (int i = -_wallThickness; i <= _wallThickness; i++)
        {
            for (int j = -_wallThickness; j <= _wallThickness; j++)
            {
                if (posX + i < 0 || posX + i >= _caveSize.x || posY + j < 0 || posY + j >= _caveSize.y)
                {
                    continue;
                }
                if (i * i + j * j < _wallThickness * _wallThickness && _tiles[posX + i, posY + j] == CaveTile.None)
                {
                    _tiles[posX + i, posY + j] = CaveTile.Wall;
                }
            }
        }
    }

    private void FillTileMap()
    {
        _wallLightMap.ClearAllTiles();
        _wallDarkMap.ClearAllTiles();
        _floorDarkMap.ClearAllTiles();
        _floorLightMap.ClearAllTiles();
        for (int i = 0; i < _caveSize.x; i++)
        {
            for (int j = 0; j < _caveSize.y; j++)
            {
                switch(_tiles[i, j])
                {
                    case CaveTile.Floor:
                        PaintTiles(_floorDarkMap, new Vector3Int(i, j, 0), _floorTile);
                        PaintTiles(_floorLightMap, new Vector3Int(i, j, 0), _floorTile);
                        break;
                    case CaveTile.Wall:
                        PaintTiles(_wallLightMap, new Vector3Int(i, j, 0), _wallTile);
                        PaintTiles(_wallDarkMap, new Vector3Int(i, j, 0), _wallTile);
                        break;
                    default:
                        break;
                }
            }
        }
    }

    private void PaintTiles(Tilemap map, Vector3Int pos, Tile tile)
    {
        for (int i = 0; i < _brushSize; i++)
        {
            for (int j = 0; j < _brushSize; j++)
            {
                map.SetTile(_brushSize * pos + new Vector3Int(i, j, 0), tile);
            }
        }
    }
}
