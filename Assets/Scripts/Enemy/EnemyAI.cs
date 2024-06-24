using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    private enum State
    {
        Roaming,
        Chasing
    }

    private State state;
    private EnemyPathFinding enemyPathFinding;
    private Transform playerTransform;

    private void Awake()
    {
        playerTransform = GameObject.FindWithTag("Player").GetComponent<Player>().transform;
        enemyPathFinding = GetComponent<EnemyPathFinding>();
        state = State.Roaming;
    }

    private void Start()
    {
        StartCoroutine(StateRoutine());
    }

    private IEnumerator StateRoutine()
    {
        while (true)
        {
            switch (state)
            {
                case State.Roaming:
                    yield return StartCoroutine(RoamingRoutine());
                    break;
                case State.Chasing:
                    yield return StartCoroutine(ChasingRoutine());
                    break;
            }
        }
    }

    private IEnumerator RoamingRoutine()
    {
        while (state == State.Roaming)
        {
            Vector2 roamPosition = GetRoamingPosition();
            enemyPathFinding.MoveTo(roamPosition);

            // Check distance to player
            if (Vector2.Distance(transform.position, playerTransform.position) < 2f)
            {
                state = State.Chasing;
                break;
            }

            yield return new WaitForSeconds(0.7f);
        }
    }

    private IEnumerator ChasingRoutine()
    {
        while (state == State.Chasing)
        {
            // Move towards the player
            enemyPathFinding.MoveTo(playerTransform.position);

            // Check distance to player
            if (Vector2.Distance(transform.position, playerTransform.position) >= 2f)
            {
                state = State.Roaming;
                break;
            }

            yield return null; // Wait for the next frame
        }
    }

    private Vector2 GetRoamingPosition()
    {
        return new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized;
    }
}
