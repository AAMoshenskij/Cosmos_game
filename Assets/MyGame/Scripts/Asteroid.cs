using UnityEngine;

public class Asteroid : MonoBehaviour
{
    public float speed = 3f;
    private Vector3 targetStation;

    void Start()
    {
        targetStation = new Vector3(0, -2, 5);
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, targetStation, speed * Time.deltaTime);
        
        if (Vector3.Distance(transform.position, targetStation) < 0.5f)
        {
            Destroy(gameObject);
            Debug.Log("Астероид достиг станции!");
        }
    }
}