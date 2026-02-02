using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public abstract class Task
{
    protected Worker Worker { get; private set; }
    protected Tile Tile { get; private set; }

    protected Task(Worker worker, Tile tile)
    {
        Worker = worker;
        Tile = tile;
    }

    public abstract void PerformTask();

    public abstract bool IsCompleted();

    public virtual void OnTaskStarted() { }

    public virtual void OnTaskCompleted() { }
}

public class MoveTask : Task
{

    public MoveTask(Worker worker, Tile tile) : base(worker, tile) { }

    public override void PerformTask()
    {
        Worker.Pivot.position = Vector3.MoveTowards(Worker.Pivot.position, Tile.transform.position, Time.deltaTime * Worker.MoveSpeed);
    }

    public override bool IsCompleted()
    {
        return Vector3.Distance(Worker.Pivot.position, Tile.transform.position) < 0.1f;
    }
}

public class ScoutTask : Task
{
    private List<Vector3Int> undiscoveredNeighbours;
    private float progress;
    private float baseScoutDuration = 5f;
    //private float scoutDuration;
    public ScoutTask(Worker worker, Tile tile, List<Vector3Int> unNeighbours) : base(worker, tile)
    {
        undiscoveredNeighbours = unNeighbours;
        progress = 0f;
        //scoutDuration = baseScoutDuration * undiscoveredNeighbours.Count;
    }

    public override void OnTaskStarted()
    {
        Worker.SetProgress(0f);
        Worker.SetProgressVisibility(true);
    }

    public override void PerformTask()
    {
        progress += Time.deltaTime * Worker.ScoutSpeed / baseScoutDuration;
        Worker.SetProgress(Mathf.Clamp01(progress));
        if (progress >= 1)
        {
            foreach (var neighbourPos in undiscoveredNeighbours)
            {
                GridManager.Instance.DiscoverTileAt(neighbourPos);
            }
        }
    }

    public override bool IsCompleted()
    {
        return progress >= 1;
    }
}

public class GatherTask : Task
{
    private float individualProgress;
    private float totalProgress;
    private float gatherDuration;
    private float totalGatherDuration;


    public GatherTask(Worker worker, Tile tile) : base(worker, tile)
    {
        individualProgress = 0f;
        totalProgress = 0f;
        if (tile.GetTileType() == TileType.Wheat)
        {
            gatherDuration = 3f;
        }
        else if (tile.GetTileType() == TileType.Stone)
        {
            gatherDuration = 5f;
        }
        else
        {
            gatherDuration = 4f;
        }

        totalGatherDuration = gatherDuration * worker.GetRemainingCarryCapacity();
    }

    public override void OnTaskStarted()
    {
        individualProgress = 0f;
        totalProgress = 0f;
        Worker.SetProgress(0f);
        Worker.SetProgressVisibility(true);
        totalGatherDuration = gatherDuration * Worker.GetRemainingCarryCapacity();

    }

    public override void PerformTask()
    {
        individualProgress += Time.deltaTime * Worker.GatherSpeed / gatherDuration;
        totalProgress += Time.deltaTime * Worker.GatherSpeed / totalGatherDuration;
        Worker.SetProgress(Mathf.Clamp01(totalProgress));
        if (individualProgress >= 1 || totalProgress >= 1)
        {
            Debug.Log(Worker.GetRemainingCarryCapacity());
            Worker.AddToInventory(Tile.GetTileType() == TileType.Wheat ? ResourceType.Wheat : ResourceType.Stone, 1);
            individualProgress = 0f;
        }
    }
    public override bool IsCompleted()
    {
        return totalProgress >= 1 && Worker.GetRemainingCarryCapacity() == 0;
    }

    public override void OnTaskCompleted()
    {
        Worker.SetTarget(Tile);
    }
}

public class DepositTask : Task
{
    public DepositTask(Worker worker, Tile tile) : base(worker, tile)
    {
    }

    public override bool IsCompleted()
    {
        return true;
    }

    public override void PerformTask()
    {
        Worker.DebugClearInventory();
        Debug.Log("Depositing resources at base.");
    }
}