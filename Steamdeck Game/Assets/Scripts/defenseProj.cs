using UnityEngine;

public class defenseProj : MonoBehaviour
{

    [SerializeField] private float speed = 5f;
    [SerializeField] private float lifetime = 5f;
    [SerializeField] public bool fired = false; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (fired)
        {
            if (lifetime <= 0)
            {
                Destroy(gameObject);
            }
            else
            {
                lifetime -= Time.deltaTime;
            }

            this.transform.position += transform.up * Time.deltaTime * speed;
        }
    }
}
