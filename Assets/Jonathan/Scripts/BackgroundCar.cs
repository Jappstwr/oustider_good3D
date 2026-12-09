using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;

public class BackgroundCar : MonoBehaviour
{
    [Header("Waypoints")]
    [SerializeField] GameObject[] waypoints;
    public int currentWaypoint = 0;

    [Header("Car Setting")]
    [SerializeField] public GameObject carPrefab;
    [SerializeField] public GameObject playerPrefab;

    public float speed = 60f;

    private GameObject currentcar;
    private bool carIsDriving = false;

    float waitTime;
    private Rigidbody rb;
    float randomEvent; 
    

    void Start()
    {
        SetWaitTime();
    }

    void Update()
    {   
        if (!carIsDriving)
        {
            waitTime -= Time.deltaTime;

            if (waitTime <= 0f)
            {
                Spawncar();
            }
        }
        else
        {
            MoveCar();
        }
    }

    private void SetWaitTime()
    {
        waitTime = Random.Range(5f, 20f);
    }

    private void Spawncar()
    {
        if (waypoints.Length == 0)
        {
            return;
        }

        randomEvent = Random.Range(1f, 100f); 

        currentWaypoint = 0;

        if (randomEvent >= 2)
        {
            currentcar = Instantiate(carPrefab, waypoints[0].transform.position, Quaternion.identity);
        }
        else
        {
            currentcar = Instantiate(playerPrefab, waypoints[0].transform.position, Quaternion.identity); 
        }

        rb = currentcar.GetComponent<Rigidbody>();

        currentWaypoint = 1;
        carIsDriving = true;
    }

    private void MoveCar()
    {
        if (currentWaypoint >= waypoints.Length)
        {
            Destroy(currentcar);

            currentcar = null;
            rb = null;

            carIsDriving = false;

            SetWaitTime();

            return;
        }

        Transform target = waypoints[currentWaypoint].transform;

        Vector3 direction = target.position - currentcar.transform.position;
        direction.y = 0;

        if (direction.magnitude < 0.5f)
        {
            currentWaypoint++;
            return;
        }

        Vector3 movement = direction.normalized * speed * Time.deltaTime;

        rb.MovePosition(rb.position + movement);

        currentcar.transform.forward = direction.normalized;

        currentcar.transform.rotation = Quaternion.LookRotation(direction) * Quaternion.Euler(0, 90, 0);
    }

}
