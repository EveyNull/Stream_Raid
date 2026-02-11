using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AttackTilesInArea", menuName = "ScriptableObjects/AttackTilesInArea", order = 1)]
public class AttackInArea : Attack
{
    public override void DoAttack(TileGrid grid, List<Player> players, int[] modifiers)
    {
        int startCol = modifiers[0];
        int startRow = modifiers[1];

        int endCol = modifiers[2];
        int endRow = modifiers[3];

        List<DangerTile> tiles = new List<DangerTile>();

        for (int i = startCol; i <= endCol; i++)
        {
            for(int j = startRow; j <= endRow; j++)
            {
                tiles.Add(grid.GetTile(i, j));
            }
        }

        DangerTile[] tilesToattack = tiles.ToArray();
        AttackTiles(tilesToattack);
    }
}
