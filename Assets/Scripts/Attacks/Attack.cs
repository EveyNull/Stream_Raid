using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "TileAttack", menuName = "ScriptableObjects/TileAttack", order = 1)]
public class Attack : ScriptableObject
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public virtual void DoAttack(TileGrid grid, List<Player> players, int[] modifiers)
    {
        DangerTile[] tile = { grid.GetTile(modifiers[0], modifiers[1]) };

        AttackTiles(tile);
        return;
    }

    protected void AttackTiles(DangerTile[] tiles)
    {
        foreach(DangerTile tile in tiles)
        {
            tile.AttackTile(3.0f, 0.5f);
        }
    }
}
