using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class SingleAgent : MonoBehaviour
{
    public List<GameObject> waypoints = new List<GameObject>();
    int newWaypoint;

    // Gridmap A* variables
    public Tilemap tilemap;
    public Vector3Int[,] nodes;
    AStar astar;
    List<Node> roadPath = new List<Node>();
    BoundsInt bounds;
    Vector2Int start;
    Vector2Int end;
    public float speed = 20;

    // Start is called before the first frame update
    void Start()
    {
        // Shrink bounds down to where there are tiles
        tilemap.CompressBounds();
        // Returns bounds
        bounds = tilemap.cellBounds;

        CreateGrid();
        // Creates instance of A*
        astar = new AStar(nodes, bounds.size.x, bounds.size.y);

        newWaypoint = 0;
        start = new Vector2Int(Mathf.RoundToInt(transform.position.x), Mathf.RoundToInt(transform.position.z));
        newWaypoint = Random.Range(0, waypoints.Count);
        end = new Vector2Int(Mathf.RoundToInt(waypoints[newWaypoint].transform.position.x), Mathf.RoundToInt(waypoints[newWaypoint].transform.position.z));
    }

    // Update is called once per frame
    void Update()
    {
        Movement();
    }

    // Creates grid
    public void CreateGrid()
    {
        // 2D array of whether or not there is a tile
        nodes = new Vector3Int[bounds.size.x, bounds.size.y];
        // Search whole area
        for(int x = bounds.xMin, i = 0; i < (bounds.size.x); x++, i++)
        {
            for(int y = bounds.yMin, j = 0; j < (bounds.size.y); y++, j++)
            {
                if(tilemap.HasTile(new Vector3Int(x, y, 0)))
                {
                    nodes[i, j] = new Vector3Int(x, y, 0); // Has tile
                }
                else
                {
                    nodes[i, j] = new Vector3Int(x, y, 1); // Doesn't have tile
                }
            }
        }
    }

    // Movement method that uses A*
    void Movement()
    {
        if(roadPath != null && roadPath.Count > 0)
        {
            // Move towards the next node
            transform.position = Vector3.MoveTowards(transform.position, new Vector3(roadPath[0].X, this.transform.position.y, roadPath[0].Y), speed * Time.deltaTime);

            Vector3 temp = new Vector3(roadPath[0].X, this.transform.position.y, roadPath[0].Y);

            // Switches to next node on path
            if(Vector3.Distance(transform.position, temp) < 0.1f)
            {
                roadPath.RemoveAt(0);
            }
            if(Vector2.Distance(new Vector2(transform.position.x, transform.position.z), new Vector2(Mathf.RoundToInt(waypoints[newWaypoint].transform.position.x), Mathf.RoundToInt(waypoints[newWaypoint].transform.position.z))) < 0.5f)
            {
                start = new Vector2Int(Mathf.RoundToInt(transform.position.x), Mathf.RoundToInt(transform.position.z));
                if(newWaypoint == 3)
                {
                    newWaypoint = 0;
                }
                else
                {
                    newWaypoint += 1;
                }
                end = new Vector2Int(Mathf.RoundToInt(waypoints[newWaypoint].transform.position.x), Mathf.RoundToInt(waypoints[newWaypoint].transform.position.z));
                roadPath.Clear();
            }
        }
        else
        {
            if(roadPath == null || roadPath.Count == 0)
            {
                // Calls the A* algorithm
                roadPath = astar.CreatePath(nodes, start, end);
            }
        }
    }
}
