using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AIHandlerForward : MonoBehaviour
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
    public Vector3 target = new Vector3(0, 2, 0);
    public float startPoint;
  
    WaitForSeconds wait = new WaitForSeconds(0.2f);

    private void Awake()
    {
        if (CompareTag("Player"))
        {
            Destroy(this);
            return;
        }

        speed = 10f;
        startPoint = rb.transform.position.x;
        rb.transform.position = new Vector3(rb.transform.position.x, 2, rb.transform.position.z);
        target = new Vector3(rb.transform.position.x, rb.transform.position.y, 0);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    rb.transform.position = new Vector3(rb.transform.position.x, 2, rb.transform.position.z);
    }

    // Update is called once per frame
    void Update()
    {
        rb.transform.Rotate(0, 1f, 0, Space.Self);
        rb.transform.position = Vector3.MoveTowards(rb.transform.position, target, speed * Time.deltaTime);
    }

    private void OnEnable()
    {
    rb.transform.position = new Vector3(rb.transform.position.x, 2, rb.transform.position.z);
    }
 
}
