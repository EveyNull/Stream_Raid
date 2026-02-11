using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{

    public string username {  get; private set; }
    public DangerTile currentTile;

    public bool isLocal = false;

    public MeshRenderer playerAvatar;

    private bool xPressed = false;
    private bool yPressed = false;

    private bool newUsername = false;
    private bool loadedAvatar = false;

    private Coroutine loadAvatarCoroutine;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(newUsername && !loadedAvatar)
        {
            UpdateAvatar();
        }

        if (!isLocal)
        {
            return;
        }
        if (!xPressed)
        {
            if (Input.GetAxis("Horizontal") > 0)
            {
                xPressed = true;
                if (currentTile.rightTile)
                {
                    currentTile.MovePlayer(this, currentTile.rightTile);
                }
            }
            if (Input.GetAxis("Horizontal") < 0)
            {
                xPressed = true;
                if (currentTile.leftTile)
                {
                    currentTile.MovePlayer(this, currentTile.leftTile);
                }
            }
        }
        else if (Input.GetAxis("Horizontal") == 0)
        {
            xPressed = false;
        }
        if (!yPressed)
        {
            if (Input.GetAxis("Vertical") > 0)
            {
                yPressed = true;
                if (currentTile.upTile)
                {
                    currentTile.MovePlayer(this, currentTile.upTile);
                }
            }
            if (Input.GetAxis("Vertical") < 0)
            {
                yPressed = true;
                if (currentTile.downTile)
                {
                    currentTile.MovePlayer(this, currentTile.downTile);
                }
            }
        }
        else if (Input.GetAxis("Vertical") == 0)
        {
            yPressed = false;
        }
    }

    private void UpdateAvatar()
    {
        if(loadAvatarCoroutine == null)
        {
            loadAvatarCoroutine = StartCoroutine(HTTPHelper.GetAvatar(username, OnLoadedAvatar));
        }
    }

    private void OnLoadedAvatar(Texture2D sprite)
    {
        if(sprite != null)
        {
            loadedAvatar = true;

            playerAvatar.material.mainTexture = sprite;
        }
    }

    public void NewInput(string input)
    {
        input = input.Trim();
        input = input.ToLower();

        if (input == "left")
        {
            currentTile.MovePlayer(this, currentTile.leftTile);
        }

        if (input == "right")
        {
            currentTile.MovePlayer(this, currentTile.rightTile);
        }

        if (input == "up")
        {
            currentTile.MovePlayer(this, currentTile.upTile);
        }

        if (input == "down")
        {
            currentTile.MovePlayer(this, currentTile.downTile);
        }
    }

    public void SetName(string name)
    {
        username = name;
        newUsername = true;
        loadedAvatar = false;
    }

    public void StackAttack(float countdown)
    {
        StartCoroutine(DoStackAttack(countdown));
    }

    public void SpreadAttack(float countdown)
    {
        StartCoroutine(DoSpreadAttack(countdown));
    }

    public IEnumerator DoStackAttack(float countdown)
    {
        playerAvatar.material.color = Color.yellow;
        yield return new WaitForSeconds(countdown);


        playerAvatar.material.color = Color.white;
        currentTile.StackAttack();
    }

    public IEnumerator DoSpreadAttack(float countdown)
    {
        playerAvatar.material.color = Color.red;
        yield return new WaitForSeconds(countdown);

        playerAvatar.material.color = Color.white;
        currentTile.SpreadAttack();
    }
}
