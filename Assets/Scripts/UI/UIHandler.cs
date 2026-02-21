using UnityEngine;
using TMPro;

public class UIHandler : MonoBehaviour
{
    [SerializeField]
    TextMeshProUGUI distanceTravelledText;

    [SerializeField]
    CarHandler playerCarHandler;

    [SerializeField]
    CollisionHandler playerCollisionHandler;

    [SerializeField]
    AICarSpawner aICarSpawner;

    [SerializeField]
    float distanceTravelled;

    [SerializeField]
    public float decrement;

    [SerializeField]
    public float increment;

    [SerializeField]
    public float score;

    [SerializeField]
    public float difficultyMdf;

    public GameObject Car;
   

    void Awake()
    {
        playerCarHandler = Car.GetComponent<CarHandler>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    // Update is called once per frame
    void Update()
    {
        distanceTravelled = playerCarHandler.DistanceTravelled;
        decrement = playerCollisionHandler.Decrement;
        decrement = playerCollisionHandler.Increment;
        score = distanceTravelled - (decrement * 50) + (increment * 100);
        distanceTravelledText.text = score.ToString("000000");
        difficultyMdf = aICarSpawner.difficultyModifier;
    }
}
