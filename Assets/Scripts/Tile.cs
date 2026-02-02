using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class Tile : MonoBehaviour
{
    public Vector3Int GridPosition { get; set; }
    private TileType type;
    public BuildingType buildingType = BuildingType.None;


    // Update is called once per frame
    void Update()
    {

    }

    public void SetType(TileType type, Material material)
    {
        this.type = type;
        GetComponentInChildren<Renderer>().material = material;
    }

    public TileType GetTileType()
    {
        return type;
    }

    public void OnMouseOver()
    {
        if (Input.GetMouseButtonDown(1))
        {
            if (!EventSystem.current.IsPointerOverGameObject())
            {
                GameManager.Instance.SelectTile(this);
                //GridManager.Instance.CreateNeigbours(gridPosition);
            }
        }
    }
}
