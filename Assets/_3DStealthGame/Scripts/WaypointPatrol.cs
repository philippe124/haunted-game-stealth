using NUnit.Framework.Internal;
using UnityEngine;
using UnityEngine.AI;

public class WaypointPatrol : MonoBehaviour
{
    public float moveSpeed = 1.0f;
    // Tableau des points
    public Transform[] waypoints;

    private Rigidbody m_rigidBody;
    int m_currentWaypointIndex;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_rigidBody = GetComponent<Rigidbody>();    
    }


    void FixedUpdate()
    {
        Transform currentWaypoint = waypoints[m_currentWaypointIndex];
        Vector3 currentToTarget = currentWaypoint.position - m_rigidBody.position;

        if(currentToTarget.magnitude < 0.1f)
        {
            m_currentWaypointIndex = (m_currentWaypointIndex +1) % waypoints.Length;
        }
        Quaternion forwardRotation = Quaternion.LookRotation(currentToTarget);
        m_rigidBody.MoveRotation(forwardRotation);
        m_rigidBody.MovePosition(m_rigidBody.position + currentToTarget.normalized * moveSpeed * Time.deltaTime);
    }
}
