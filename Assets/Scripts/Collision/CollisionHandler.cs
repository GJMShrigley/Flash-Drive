using UnityEngine;

public class CollisionHandler : MonoBehaviour
{
    [SerializeField]
    Rigidbody rb;

    [SerializeField]
    Transform gameModel;

    [SerializeField]
    LayerMask otherCarsLayerMask;

    [SerializeField]
    MeshCollider meshCollider;

    [SerializeField]
    float decrement = 0;

    [SerializeField]
    float increment = 0;

    [SerializeField]
    public float difficultyLevel = 10;

    public float Decrement => decrement;

    public float Increment => increment;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnCollisionEnter(Collision collision)
    {
        if (CompareTag("CarAI"))
        {
            decrement += 1;
            if (difficultyLevel > 10)
            {
                difficultyLevel -= 10;
            }
            
        }
        else if (CompareTag("Target"))
        {
            increment += 1;
            difficultyLevel += 10;
        }
        print("Player collided with" + collision.collider.gameObject.name);
        
    
    }
}
