using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Conveyer : MonoBehaviour, CanAcceptItems
{
    public GameObject DebugNext;
    //public Object Previous;
    public CanAcceptItems Next;
    
    public List<GameObject> objectsOnConveyer = new List<GameObject>();
    private Vector3 end;
    //private Vector3 start;

    // Start is called before the first frame update
    void Start()
    {
        if (DebugNext != null)
        {
            Next = DebugNext.GetComponent<CanAcceptItems>();
        }
        end =transform.GetChild(0).position;
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = objectsOnConveyer.Count - 1; i >= 0; i--)
        {
            GameObject obj = objectsOnConveyer[i];
            obj.transform.position = Vector3.MoveTowards(obj.transform.position, end, Time.deltaTime);
            if (Vector3.Distance(obj.transform.position, end) < 0.1f && Next != null)
            {
                Next.AddItem(obj);
                objectsOnConveyer.RemoveAt(i);
            }
        }
    }

    public void AddItem(GameObject item)
    {
        objectsOnConveyer.Add(item);
    }
}

public interface CanAcceptItems
{
    void AddItem(GameObject item);
}
