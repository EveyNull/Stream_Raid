using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "RowAttack", menuName = "ScriptableObjects/RowAttack", order = 1)]
public class RowAttack : Attack
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public override void DoAttack(TileGrid grid, List<Player> players, int[] modifiers)
    {
        for (int i = 0; i < modifiers.Length; ++i)
        {
            DangerTile[] tiles = grid.GetRow(modifiers[i]);

            AttackTiles(tiles);
        }
        return;
    }
}
