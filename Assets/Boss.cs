using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss : MonoBehaviour
{
    public GameObject explode;
    public Sprite deathSprite;
    public float boomScale = 1.0f;

    public float startPosY = -10.0f;
    public float moveSpeed = 2.0f;
    private Vector3 standPos;

    public void Start()
    {
        standPos = transform.position;
        Vector3 newPos = standPos;
        newPos.y = startPosY;
        transform.position = newPos;
    }
    public void Die()
    {
        GameObject boom = Instantiate(explode, transform);
        Vector3 boomPos = boom.transform.position;
        boomPos.z -= 2.0f;
        boom.transform.position = boomPos;
        boom.transform.localScale = new Vector2(boomScale, boomScale);
        GetComponent<SpriteRenderer>().sprite = deathSprite;
        explode.SetActive(true);
    }

    public IEnumerator BossRise()
    {
        while (transform.position != standPos)
        {
            transform.position = Vector3.MoveTowards(transform.position, standPos, moveSpeed * Time.deltaTime);
            yield return null;
        }
    }
}
