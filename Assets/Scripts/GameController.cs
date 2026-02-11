using System.Collections;
using System.Collections.Generic;
using TMPro;
using TwitchLib.Client.Models;
using TwitchLib.Unity;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Secrets

{
    public static string client_secret = "juki9vj12wl7ej6e6nolxsnadtppy4";

}

public class GameController : MonoBehaviour
{
    public AudioSource WinJingle;
    public AudioSource LossJingle;

    public TMP_Text WinText;
    public TMP_Text LossText;

    public static GameController instance;
    public List<Player> players {  get; private set; }
    public TileGrid tileGrid;

    public GameObject twitchPlayerPrefab;

    public Client client;

    public Boss boss;

    private Queue<System.Tuple<string, string>> requests;

    private DangerTile spawnTile;

    public bool gameRunning {  get; private set; }


    // Start is called before the first frame update
    void Start()
    {
        if (instance)
        {
            Destroy(this);
        }
        instance = this;
        players = new List<Player>();
        requests = new Queue<System.Tuple<string, string>>();

        spawnTile = tileGrid.GetCenterTile();
        gameRunning = false;

        ConnectionCredentials credentials = new ConnectionCredentials("moramunch", Secrets.client_secret);
        client = new Client();
        client.Initialize(credentials, "moramunch");
        client.Connect();

        client.OnMessageReceived += OnChatMessageReceived;
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            StartGame();
        }
        if(Input.GetKeyDown(KeyCode.Alpha1))
        {
            SceneManager.LoadScene(0);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            SceneManager.LoadScene(1);
        }
        if(Input.GetKeyDown(KeyCode.KeypadEnter) && !gameRunning)
        {
            Player localPlayer = Instantiate(twitchPlayerPrefab).GetComponent<Player>();
            localPlayer.isLocal = true;
            tileGrid.GetCenterTile().TakePlayer(localPlayer);
            players.Add(localPlayer);
        }

        if (requests.Count > 0)
        {
            System.Tuple<string, string> nextRequest = requests.Dequeue();

            string command = nextRequest.Item1;
            string username = nextRequest.Item2;

            Player player = players.Find(entry => entry.username == username);
            if (player == null)
            {
                if (command.ToLower() == "join")
                {
                    if(gameRunning)
                    {
                        return;
                    }
                    player = Instantiate(twitchPlayerPrefab).GetComponent<Player>();
                    player.SetName(username);
                    spawnTile.TakePlayer(player);
                    players.Add(player);
                }
            }
            else if(gameRunning)
            {
                player.NewInput(command);
            }
        }
    }

    private void OnChatMessageReceived(object sender, TwitchLib.Client.Events.OnMessageReceivedArgs e)
    {
        ChatMessage ChatMessage = e.ChatMessage;
        requests.Enqueue(new System.Tuple<string, string>(ChatMessage.Message, ChatMessage.Username));
    }

    public void KillPlayer(Player player)
    {
        players.Remove(player);
        Destroy(player.gameObject);

        if(players.Count <= 0)
        {
            EndGame(false);
        }
    }

    public void StartGame()
    {
        gameRunning = true;
        GetComponent<AudioSource>().Play();
        StartCoroutine(boss.BossRise());
    }

    public void EndGame(bool win)
    {
        gameRunning = false;
        GetComponent<AudioSource>().Stop();
        if(win)
        {
            WinJingle.Play();
            WinText.enabled = true;
            boss.Die();
        }
        else
        {
            StartCoroutine(PlayLoss());
            LossText.enabled = true;
        }
    }

    IEnumerator PlayLoss()
    {
        LossJingle.Play();

        yield return new WaitForSeconds(3.5f);

        LossJingle.Stop();
    }
}
