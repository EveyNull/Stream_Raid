using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TileGrid : MonoBehaviour
{
    public int numCols;
    private int numRows;

    public DangerTile Prefab;

    public List<DangerTile> tileList;

    void Awake()
    {
        numRows = numCols;
        for (int i = 0; i < (numCols * numRows); i++)
        {
            GameObject newTile = Instantiate(Prefab.gameObject, transform);
            float xPos = ((i % numCols) - (numCols / 2.0f)) + 0.5f;
            float yPos = (numRows / 2.0f) - (Mathf.Floor(i / numCols)) - 0.5f;
            newTile.transform.position = new Vector3(xPos, yPos, 0);
            tileList.Add(newTile.GetComponent<DangerTile>());
        }

        SetUpNeighbours();
    }

    private void SetUpNeighbours()
    {
        for(int i = 0; i < tileList.Count; ++i)
        {
            DangerTile tile = tileList[i];
            DangerTile[] neighbours = { null, null, null, null };

            int col = i % numCols;
            int row = Mathf.FloorToInt(i / numCols);

            if(col > 0)
            {
                neighbours[0] = tileList[i - 1];
            }
            if(col < numCols-1)
            {
                neighbours[1] = tileList[i + 1];
            }

            if(row > 0)
            {
                neighbours[2] = tileList[i - numCols];
            }
            if(row < numRows - 1)
            {
                neighbours[3] = tileList[i + numCols];
            }

            tile.SetUpNeighbours(neighbours);
        }
    }

    public DangerTile GetCenterTile()
    {
        int index = (int)Mathf.Floor(tileList.Count / 2);

        int col = Mathf.CeilToInt(numCols / 2.0f);
        int row = Mathf.CeilToInt(numRows / 2.0f);

        index = col + ((row-1)*numCols);

        return tileList[index - 1];
    }

    public DangerTile[] GetColumn(int col)
    {
        int firstIndex = col;
        DangerTile[] columnTiles = new DangerTile[numRows];

        for(int i = 0; i < numRows; i++)
        {
            columnTiles[i] = tileList[firstIndex + numCols * i];
        }

        return columnTiles;
    }

    public DangerTile[] GetRow(int row)
    {
        int firstIndex = row * numCols;
        DangerTile[] rowTiles = new DangerTile[numCols];

        for(int i = 0; i < numCols; i++)
        {
            rowTiles[i] = tileList[firstIndex + i];
        }
        return rowTiles;
    }

    public DangerTile[] GetDiagonals()
    {
        int numTiles = (numCols % 2 == 0) ? 4 * (numCols / 2) : 1 + (4 * (Mathf.FloorToInt(numCols / 2)));
        DangerTile[] tiles = new DangerTile[numTiles];

        int j = 0;
        for(int i = 0; i < numCols; ++i)
        {
            DangerTile tile1 = GetTile(i, i);
            tiles[j++] = tile1;

            DangerTile tile2 = GetTile(numCols - (i + 1), i);
            if(tile1 != tile2)
            {
                tiles[j++] = tile2;
            }
        }

        return tiles;
    }

    public DangerTile GetTile(int row, int col)
    {
        int index = row * numCols + col;

        return tileList[index];
    }
}
