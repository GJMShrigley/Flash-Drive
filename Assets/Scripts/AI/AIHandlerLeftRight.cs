using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AIHandlerLeftRight : MonoBehaviour
{
    [SerializeField]
    Rigidbody rb;

    [SerializeField]
    Transform gameModel;

    [SerializeField]
    LayerMask otherCarsLayerMask;

    [SerializeField]
    MeshCollider meshCollider;
    RaycastHit[] raycastHits = new RaycastHit[1];

    public int direction = 1;
    public float speed = 5f;
    public Vector3 target = new Vector3(0, 0, 0);

    WaitForSeconds wait = new WaitForSeconds(0.2f);

    private void Awake()
    {
        if (CompareTag("Player"))
        {
            Destroy(this);
            return;
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        rb.transform.Rotate(0, 1f, 0, Space.Self);

        if (direction == 1)
        {
            target = new Vector3(-8, rb.transform.position.y, rb.transform.position.z);
            rb.transform.position = Vector3.MoveTowards(rb.transform.position, target, speed * Time.deltaTime);
        }
        else if (direction == -1 || direction == 0)
        {
            target = new Vector3(8, rb.transform.position.y, rb.transform.position.z);
            rb.transform.position = Vector3.MoveTowards(rb.transform.position, target, speed * Time.deltaTime);
        }

        if (rb.transform.position.x == -8)
        {
            direction = -1;
        }
        else if (rb.transform.position.x == 8)
        {
            direction = 1;
        }
    }

    private void OnEnable()
    {
        direction = Random.Range(1, -1);
    }
    
    void OnCollisionEnter(Collision c)
 
    {
    
    // print ("Player collided with" + c.collider.gameObject.name);
    
    }
 
}
