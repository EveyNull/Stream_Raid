using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ColumnAttack", menuName = "ScriptableObjects/ColumnAttack", order = 1)]
public class ColumnAttack : Attack
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    override public void DoAttack(TileGrid grid, List<Player> players, int[] modifiers)
    {
        for (int i = 0; i < modifiers.Length; ++i)
        {
            DangerTile[] tiles = grid.GetColumn(modifiers[i]);

            AttackTiles(tiles);
        }
    }
}
