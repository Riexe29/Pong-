using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Ball : MonoBehaviour
{
    public Rigidbody2D rb2D;
    public float maxInitialAngle = 0.67f;
    public float moveSpeed = 1f;
    public float startX = 0f;
    public float startY = 4f;
    public GameManager gameManager;

    private void Start()
    {
        initialPush();
    }

    private void initialPush()
    {
        Vector2 dir = Vector2.left;

        if (Random.value < 0.5f)
            dir = Vector2.right;
        
        dir.y = Random.Range(-maxInitialAngle, maxInitialAngle);
        rb2D.linearVelocity = dir *  moveSpeed;
    }

    private void resetBall()
    {
        float posY = Random.Range(-startY, startY);
        Vector2 position = new Vector2(startX, posY);
        transform.position = position;
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        GoalZone scoreZone = collision.GetComponent<GoalZone>();
        if(scoreZone)
        {
            gameManager.OnSCoreZoneReached(scoreZone.id);
            resetBall();
            initialPush();
        }
    }
}
