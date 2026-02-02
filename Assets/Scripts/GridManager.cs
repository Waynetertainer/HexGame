using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

public class GridManager : MonoBehaviour
{

    public static GridManager Instance;

    public GameObject tilePrefab;

    public TileMaterialPair[] TileMaterials;

    private Dictionary<Vector3Int, Tile> gridTiles = new Dictionary<Vector3Int, Tile>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }

        DontDestroyOnLoad(gameObject);
    }

    // Start is called before the first frame update
    void Start()
    {
        //Tile tempTile = Instantiate(tilePrefab, Vector3Int.zero, tilePrefab.transform.rotation, GetComponent<Transform>()).GetComponent<Tile>();
        //gridTiles.Add(Vector3Int.zero, tempTile);

        AddTile(Vector3Int.zero).buildingType = BuildingType.Base;
        Vector3Int[] neighbours = CircleCoordinates;
        for (int i = 0; i < neighbours.Length; i++)
        {
            Vector3Int dir = neighbours[i];
            if (i == 1)
            {
                AddTile(dir, TileType.Wheat);
            }
            else if (i == 4)
            {
                AddTile(dir, TileType.Stone);
            }
            else
            {
                AddTile(dir);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void CreateNeigbours(Vector3Int centerPosition)
    {
        foreach (Vector3Int dir in CircleCoordinates)
        {
            Vector3Int neighborPos = centerPosition + dir;
            AddTile(neighborPos);
        }
    }

    private Tile AddTile(Vector3Int position, TileType type = TileType.Grass)
    {
        if (!gridTiles.ContainsKey(position))
        {
            Vector3 pos = new Vector3(
                position.x + position.y / 2f,
                0,
                position.y * 1.5f / Mathf.Sqrt(3)) * 10;
            Tile newTile = Instantiate(tilePrefab, pos, tilePrefab.transform.rotation, GetComponent<Transform>()).GetComponent<Tile>();
            newTile.GridPosition = position;
            newTile.SetType(type, TileMaterials.Where(p => p.tileType == type).Select(p => p.material).First());
            gridTiles.Add(position, newTile);
            return newTile;
        }
        return null;
    }

    public void DiscoverTileAt(Vector3Int position)
    {
        float rnd = UnityEngine.Random.value;
        if (rnd < 0.1f)
        {
            AddTile(position, TileType.Stone);
            return;
        }
        else if (rnd < 0.3f)
        {
            AddTile(position, TileType.Wheat);
            return;
        }
        else
        {
            AddTile(position, TileType.Grass);
        }
    }

    public static readonly Vector3Int[] CircleCoordinates =
    {
        new Vector3Int(1, -1, 0),
        new Vector3Int(1, 0, -1),
        new Vector3Int(0, 1, -1),
        new Vector3Int(-1, 1, 0),
        new Vector3Int(-1, 0, 1),
        new Vector3Int(0, -1, 1)
    };

    public List<Vector3Int> GetUndiscoveredNeighbours(Vector3Int centerPosition)
    {
        List<Vector3Int> undiscovered = new List<Vector3Int>();
        foreach (Vector3Int dir in CircleCoordinates)
        {
            Vector3Int neighborPos = centerPosition + dir;
            if (!gridTiles.ContainsKey(neighborPos))
            {
                undiscovered.Add(neighborPos);
            }
        }
        return undiscovered;
    }

    public Tile GetNearestStorage(Vector3Int fromPosition)
    {
        Tile nearestStorage = null;
        float nearestDistance = float.MaxValue;
        foreach (var tilePair in gridTiles)
        {
            Tile tile = tilePair.Value;
            if (tile.buildingType == BuildingType.Storage || tile.buildingType == BuildingType.Base)
            {
                float distance = Vector3.Distance(gridTiles[fromPosition].transform.position, tile.transform.position);
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestStorage = tile;
                }
            }
        }
        return nearestStorage;
    }

    [Serializable]
    public struct TileMaterialPair
    {
        public TileType tileType;
        public Material material;
        public TileMaterialPair(TileType type, Material mat)
        {
            tileType = type;
            material = mat;
        }
    }
}
