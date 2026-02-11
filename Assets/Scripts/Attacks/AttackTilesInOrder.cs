using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AttackTilesInOrder", menuName = "ScriptableObjects/AttackTilesInOrder", order = 1)]
public class AttackTilesInOrder : Attack
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    public override void DoAttack(TileGrid grid, List<Player> players, int[] modifiers)
    {
        bool attackRow = modifiers[0] == 0;
        int index = modifiers[1];

        bool reverse = false;
        if(modifiers.Length > 3)
        {
            reverse = modifiers[3] == 1;
        }

        List<DangerTile> tilesToAttack = new List<DangerTile>(attackRow ? grid.GetRow(index) : grid.GetColumn(index));
        if (reverse)
        {
            tilesToAttack.Reverse();
        }
        if(tilesToAttack.Count > 0)
        {
            AttackManager.instance.AttackWithTimer(modifiers[2], tilesToAttack);
        }
    }
}
