using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DiagonalAttack", menuName = "ScriptableObjects/DiagonalAttack", order = 1)]
public class DiagonalAttack : Attack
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
        DangerTile[] tiles = grid.GetDiagonals();

        AttackTiles(tiles);
    }
}
