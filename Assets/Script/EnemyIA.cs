using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class EnemyAI : MonoBehaviour
{
    public Transform[] patrolPoints;
    private float detectionRange = 20f;
    private float chaseSpeed = 5f;
    private float patrolSpeed = 2f;
    public Transform player;
    private NavMeshAgent agent;
    private int currentPoint = 0;
    private bool chasing = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = patrolSpeed;
        MoveToNextPoint();
    }

    void Update()
    {
        if (chasing)
        {
            ChasePlayer();
        }
        else
        {
            Patrol();
            DetectPlayer();
        }
    }

    void Patrol()
    {
        if (agent.remainingDistance < 0.5f)
        {
            currentPoint = (currentPoint + 1) % patrolPoints.Length;
            MoveToNextPoint();
        }
    }

    void MoveToNextPoint()
    {
        if (patrolPoints.Length > 0)
        {
            agent.destination = patrolPoints[currentPoint].position;
        }
    }

    void DetectPlayer()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        
        if (distanceToPlayer < detectionRange)
        {
            RaycastHit hit;
            if (Physics.Raycast(transform.position + Vector3.up, (player.position - transform.position).normalized, out hit, detectionRange))
            {
                if (hit.collider.CompareTag("Player"))
                {
                    chasing = true;
                    agent.speed = chaseSpeed;
                }
            }
        }
    }

    void ChasePlayer()
    {
        agent.destination = player.position;

        if (Vector3.Distance(transform.position, player.position) > detectionRange * 1.5f)
        {
            chasing = false;
            agent.speed = patrolSpeed;
            MoveToNextPoint();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadScene("GameOver");
        }
    }
}
