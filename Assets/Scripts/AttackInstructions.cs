using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AttackInstructions : MonoBehaviour
{
    public TileGrid grid;

    public GameController controller;

    [Serializable]
    public struct AttackInstruction
    {
        public Attack attack;
        public int[] modifiers;
        public float waitTime;
    }

    public List<AttackInstruction> attackList;

    private float countdownToNextAttack = 0;

    private Coroutine countingDownEnding;

    // Start is called before the first frame update
    void Start()
    {
        if(attackList.Count > 0)
        {
            countdownToNextAttack = attackList[0].waitTime;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(!controller.gameRunning)
        {
            return;
        }
        if (attackList.Count == 0)
        {
            if (countingDownEnding == null)
            {
                countingDownEnding = StartCoroutine(CountdownTilEnd());
            }
            return;
        }
        if ((countdownToNextAttack -= Time.deltaTime) <= 0)
        {
            AttackInstruction nextInstruction = attackList[0];
            Attack nextAttack = nextInstruction.attack;

            nextAttack.DoAttack(grid, controller.players, nextInstruction.modifiers);

            attackList.RemoveAt(0);

            if (attackList.Count > 0)
            {
                countdownToNextAttack = attackList[0].waitTime;
            }
        }
    }

    IEnumerator CountdownTilEnd()
    {
        yield return new WaitForSeconds(8.0f);

        controller.EndGame(true);
    }
}
