using cakeslice;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Worker : MonoBehaviour
{
    private Queue<Task> taskQueue = new Queue<Task>();
    private Task currentTask;
    private Outline outline;
    private Dictionary<ResourceType, int> inventory = new Dictionary<ResourceType, int>();

    public UnityEngine.UI.Image ProgressBar;
    public Transform Pivot { get; private set; }
    public float MoveSpeed = 100f;
    public int CarryCapacity = 10;
    public float ScoutSpeed = 3f;
    public float GatherSpeed = 1f;

    private void Awake()
    {
        outline = GetComponent<Outline>();
        Pivot = transform.parent.GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        if (currentTask == null && taskQueue.Count > 0)
        {
            currentTask = taskQueue.Dequeue();
            if (currentTask != null)
            {
                currentTask.OnTaskStarted();
            }
        }

        currentTask?.PerformTask();
        if (currentTask != null && currentTask.IsCompleted())
        {
            currentTask.OnTaskCompleted();
            currentTask = null;
            ProgressBar.transform.localScale = Vector3.one;
            ProgressBar.transform.parent.gameObject.SetActive(false);
        }
    }

    public void SetProgress(float progress)
    {
        ProgressBar.transform.localScale = new Vector3(progress, 1, 1);
    }

    public void SetProgressVisibility(bool visible)
    {
        ProgressBar.transform.parent.gameObject.SetActive(visible);
    }

    public int GetRemainingCarryCapacity()
    {
        int currentLoad = 0;
        foreach (var item in inventory)
        {
            currentLoad += item.Value;
        }
        return CarryCapacity - currentLoad;
    }

    public int GetCarryCapacity()
    {
        return CarryCapacity;
    }

    public void AddToInventory(ResourceType resourceType, int amount)
    {
        if (inventory.ContainsKey(resourceType))
        {
            inventory[resourceType] += amount;
        }
        else
        {
            inventory[resourceType] = amount;
        }
    }

    public void DebugClearInventory()
    {
        inventory.Clear();
    }

    public void SetTarget(Tile tile)
    {
        switch (tile.GetTileType())
        {
            case TileType.Grass:
                taskQueue.Enqueue(new MoveTask(this, tile));
                List<Vector3Int> undiscoveredNeighbours = GridManager.Instance.GetUndiscoveredNeighbours(tile.GridPosition);
                if (undiscoveredNeighbours.Count != 0)
                {
                    taskQueue.Enqueue(new ScoutTask(this, tile, undiscoveredNeighbours));
                }
                break;
            case TileType.Wheat:
            case TileType.Stone:
                taskQueue.Enqueue(new MoveTask(this, tile));
                taskQueue.Enqueue(new GatherTask(this, tile));
                Tile storage = GridManager.Instance.GetNearestStorage(tile.GridPosition);
                taskQueue.Enqueue(new MoveTask(this, storage));
                taskQueue.Enqueue(new DepositTask(this, storage));
                break;
            default:
                break;
        }
        outline.eraseRenderer = true;
        GameManager.Instance.SelectedWorker = null;
    }


    public void OnMouseOver()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (!EventSystem.current.IsPointerOverGameObject())
            {
                outline.eraseRenderer = false;
                GameManager.Instance.SelectedWorker = this;
            }
        }
    }
}
