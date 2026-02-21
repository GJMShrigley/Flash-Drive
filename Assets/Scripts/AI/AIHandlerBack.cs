using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AIHandlerBack : MonoBehaviour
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

    public float speed = 0;
    public Vector3 target = new Vector3(0, 0, 0);
    
    public float startPoint;
  
    WaitForSeconds wait = new WaitForSeconds(0.2f);

    private void Awake()
    {
        if (CompareTag("Player"))
        {
            Destroy(this);
            return;
        }
        
        startPoint = rb.transform.position.x;
        speed = Random.Range(10f, 30f);
        target = new Vector3(rb.transform.position.x, rb.transform.position.y, rb.transform.position.z + 100);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        rb.transform.Rotate(0, 1f, 0, Space.Self);
        rb.transform.position = Vector3.MoveTowards(rb.transform.position, target, speed * Time.deltaTime);
         target = new Vector3(rb.transform.position.x, rb.transform.position.y, rb.transform.position.z + 100);
    }

    private void OnEnable()
    {

    }
 
}
