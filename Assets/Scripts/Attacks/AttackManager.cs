using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackManager : MonoBehaviour
{
    public static AttackManager instance;

    // Start is called before the first frame update
    void Start()
    {
        if(instance)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }

    public void AttackWithTimer(float time, List<DangerTile> targets)
    {
        StartCoroutine(AttackTiles(time, targets));
    }

    public IEnumerator AttackTiles(float time, List<DangerTile> targets)
    {
        while (targets.Count > 0)
        {
            targets[0].AttackTile(time);
            targets.RemoveAt(0);
            yield return new WaitForSeconds(time);
        }
    }
}
