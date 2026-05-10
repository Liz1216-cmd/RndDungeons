using System.Collections.Generic;
using UnityEngine;


public class DungeonGenerator : MonoBehaviour
{

    public class Cell
    {
        public bool visited = false;
        public bool[] status = new bool[4];
    }

    [System.Serializable]
    public class Rule
    {
        public GameObject room;
        public Vector2Int MinPosition;
        public Vector2Int MaxPosition;

        public bool obligatory;

        public int ProbabilityOfSpawning(int x, int y)
        {
            if (x >= MinPosition.x && x <= MaxPosition.x && y >= MinPosition.y && y <= MaxPosition.y)
            {
                return obligatory ? 2 : 1;
            }
            else
            {
                return 0;
            }
        }

    }

    public Vector2Int size;
    public int startPos = 0;
    public Vector2 offset;

    public Rule[] rooms;


    List<Cell> board;

    void Start()
    {
        MazeGenerator();
    }


    void Update()
    {

    }

    void GenerateDungeon()
    {
        for (int i = 0; i < size.x; i++)
        {
            for (int j = 0; j < size.y; j++)
            {
                Cell currentCell = board[(i + j * size.x)];
                if (currentCell.visited)
                {
                    int randomRoom = -1;
                    List<int> possibleRooms = new List<int>();

                    for (int k = 0; k < rooms.Length; k++)
                    {
                        int p = rooms[k].ProbabilityOfSpawning(i, j);

                        if (p == 2)
                        {
                            randomRoom = k;
                            break;
                        }
                        else if (p == 1)
                        {
                            possibleRooms.Add(k);
                        }
                    }

                    if (randomRoom == -1)
                    {
                        if (possibleRooms.Count > 0)
                        {
                            randomRoom = possibleRooms[Random.Range(0, possibleRooms.Count)];
                        }
                        else
                        {
                            randomRoom = 0;
                        }
                    }



                    var newRoom = Instantiate(rooms[randomRoom].room, new Vector3(i * offset.x, 0, -j * offset.y), Quaternion.identity, transform).GetComponent<RoomBehaviour>();
                    newRoom.UpdateRoom(currentCell.status);

                    newRoom.name += " " + i + "-" + j;
                }

            }
        }
    }

    void MazeGenerator()
    {
        board = new List<Cell>();

        for (int i = 0; i < size.x; i++)
        {
            for (int j = 0; j < size.y; j++)
            {
                board.Add(new Cell());
            }
        }

        int currentCell = startPos;

        Stack<int> path = new Stack<int>();

        int k = 0;

        while (k < 1000)
        {
            k++;

            board[currentCell].visited = true;

            if (currentCell == board.Count - 1)
            {
                break;
            }

            //Check neighboring cells
            List<int> neighbors = CheckNeighbors(currentCell);

            if (neighbors.Count == 0)
            {
                if (path.Count == 0)
                {
                    break;
                }
                else
                {
                    currentCell = path.Pop();
                }
            }
            else
            {
                path.Push(currentCell);

                int newCell = neighbors[Random.Range(0, neighbors.Count)];

                if (newCell > currentCell)
                {
                    //down or right
                    if (newCell - 1 == currentCell)
                    {
                        board[currentCell].status[2] = true;
                        currentCell = newCell;
                        board[currentCell].status[3] = true;
                    }
                    else
                    {
                        board[currentCell].status[1] = true;
                        currentCell = newCell;
                        board[currentCell].status[0] = true;
                    }
                }
                else
                {
                    //up or left
                    if (newCell + 1 == currentCell)
                    {
                        board[currentCell].status[3] = true;
                        currentCell = newCell;
                        board[currentCell].status[2] = true;
                    }
                    else
                    {
                        board[currentCell].status[0] = true;
                        currentCell = newCell;
                        board[currentCell].status[1] = true;
                    }
                }
            }

        }

        GenerateDungeon();

        List<int> CheckNeighbors(int cell)
        {
            List<int> neighbors = new List<int>();

            //Check up neighbors
            if (cell - size.x >= 0 && !board[(cell - size.x)].visited)
            {
                neighbors.Add((cell - size.x));
            }

            //Check down neighbors
            if (cell + size.x < board.Count && !board[(cell + size.x)].visited)
            {
                neighbors.Add((cell + size.x));
            }

            //Check right neighbors
            if ((cell + 1) % size.x != 0 && !board[(cell + 1)].visited)
            {
                neighbors.Add((cell + 1));
            }

            //Check left neighbors
            if (cell % size.x != 0 && !board[(cell - 1)].visited)
            {
                neighbors.Add((cell - 1));
            }

            return neighbors;
        }
    }
}