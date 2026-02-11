using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "StackSpreadAttack", menuName = "ScriptableObjects/StackSpreadAttack", order = 1)]
public class StackSpreadAttack : Attack
{

    public override void DoAttack(TileGrid grid, List<Player> players, int[] modifiers)
    {
        int numStacks = modifiers[0];
        bool stack = modifiers[1] == 0;
        List<Player> stackablePlayers = new List<Player>();
        foreach(Player player in players)
        {
            stackablePlayers.Add(player);
        }
        if (numStacks > players.Count)
        {
            numStacks = players.Count;
        }
        List<Player> stackingPlayers = new List<Player>();
        for (int i = 0; i < numStacks; ++i)
        {
            stackingPlayers.Add(stackablePlayers[Random.Range(0, stackablePlayers.Count)]);
        }

        foreach(Player player in stackingPlayers)
        {
            if(stack)
            {
                player.StackAttack(3.0f);
            }
            else
            {
                player.SpreadAttack(3.0f);
            }
        }
    }
}
