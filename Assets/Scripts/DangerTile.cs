using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DangerTile : MonoBehaviour
{
    [SerializeField]
    private Renderer tileRenderer;

    [SerializeField]
    private Color warningColor;

    [SerializeField]
    private Color killColor;

    public DangerTile rightTile { get; private set; }
    public DangerTile leftTile { get; private set; }
    public DangerTile upTile { get; private set; }
    public DangerTile downTile { get; private set; }

    List<Player> PlayersOnTile;

    private void Start()
    {
        PlayersOnTile = new List<Player>();
    }

    public void MovePlayer(Player player, DangerTile tile)
    {
        tile.TakePlayer(player);
        PlayersOnTile.Remove(player);
    }

    public void SetUpNeighbours(DangerTile[] neighbours)
    {
        if(neighbours.Length != 4)
        {
            Debug.LogError("Wrong length of neighbours array");
            return;
        }
        leftTile = neighbours[0];
        rightTile = neighbours[1];
        upTile = neighbours[2];
        downTile = neighbours[3];
    }

    public void TakePlayer(Player newplayer)
    {
        PlayersOnTile.Add(newplayer);
        newplayer.currentTile = this;
        UpdatePlayerPositions();
    }

    private void UpdatePlayerPositions()
    {
        float newscale = 1.0f / (Mathf.CeilToInt(Mathf.Sqrt(PlayersOnTile.Count)));
        int numCols = Mathf.CeilToInt((1.0f / newscale));
        for (int i = 0; i < PlayersOnTile.Count; ++i)
        {
            Player player = PlayersOnTile[i];
            player.transform.localScale = new Vector3(newscale, newscale, newscale);

            Vector3 newPos = transform.position;
            newPos.z = -5.0f;
            int colPosition = i % numCols;
            int rowPosition = Mathf.FloorToInt(i / numCols);
            float baseXPos = (newscale/2) * (colPosition + 1);
            float baseYPos = -((newscale / 2) * (rowPosition + 1));
            newPos.x += baseXPos - (newscale / 2) * (numCols - colPosition);
            newPos.y += baseYPos + (newscale / 2) * (numCols - rowPosition);
            player.transform.position = newPos;
        }
    }

    public void StackAttack()
    {
        if(PlayersOnTile.Count <= 1)
        {
            AttackTile(0.0f, 0.5f);
        }
    }

    public void SpreadAttack()
    {
        if(PlayersOnTile.Count > 1)
        {
            AttackTile(0.0f, 0.5f);
        }
    }

    public void AttackTile(float timeUntilAttack = 3.0f, float attackDuration = 0.5f)
    {
        StartCoroutine(WaitUntilAttack(timeUntilAttack, attackDuration));
    }

    private IEnumerator WaitUntilAttack(float timeUntilAttack, float attackDuration)
    {

        tileRenderer.material.color = warningColor;
        yield return new WaitForSeconds(timeUntilAttack);

        StartCoroutine(DoAttack(attackDuration));
        yield break;
    }

    private IEnumerator DoAttack(float attackDuration)
    {
        tileRenderer.material.color = killColor;

        // Attack Enemies
        foreach (Player player in PlayersOnTile)
        {
            GameController.instance.KillPlayer(player);
        }
        PlayersOnTile.Clear();

        float attackCountdown = attackDuration;
        do
        {

            attackCountdown -= Time.deltaTime;
            yield return 0;
        }
        while (attackCountdown >= 0);

        tileRenderer.material.color = Color.white;
        yield break;
    }
}
