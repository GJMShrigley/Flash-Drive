using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AICarSpawner : MonoBehaviour
{

    [SerializeField]
    CarHandler playerCarHandler;

    [SerializeField]
    UIHandler playerUIHandler;

    [SerializeField]
    CollisionHandler playerCollisionHandler;

    [SerializeField]
    GameObject[] carAIPrefabs;

    [SerializeField]
    GameObject[] targetAIPrefabs;

    GameObject[] targetAIPool = new GameObject[5];

    GameObject[] carAIPool = new GameObject[20];

    [SerializeField]
    float distanceTravelled;

    Transform playerCarTransform;

    public GameObject Car;

    float distanceLastCarSpawned = 0;

    [SerializeField]
    public float difficultyModifier = 1000;

    [SerializeField]
    float distanceSinceLastCar = 0;

    [SerializeField]
    float distanceSinceLastTarget = 0;

    WaitForSeconds wait = new WaitForSeconds(0.5f);

    [SerializeField]
    LayerMask otherCarsLayerMask;

    public int[] Numbers = { -5, -3, 0, 3, 5 };

    Collider[] overlappedCheckCollider = new Collider[1];

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerCarHandler = Car.GetComponent<CarHandler>();
        
        playerCarTransform = GameObject.FindGameObjectWithTag("Player").transform;

        int prefabIndex = 0;

        for (int i = 0; i < carAIPool.Length; i++)
        {
            carAIPool[i] = Instantiate(carAIPrefabs[prefabIndex]);
            carAIPool[i].SetActive(false);

            prefabIndex++;

            if (prefabIndex > carAIPrefabs.Length - 1)
                prefabIndex = 0;
        }

        for (int i = 0; i < targetAIPool.Length; i++)
        {
            targetAIPool[i] = Instantiate(targetAIPrefabs[prefabIndex]);
            targetAIPool[i].SetActive(false);

            prefabIndex++;

            if (prefabIndex > targetAIPrefabs.Length - 1)
                prefabIndex = 0;
        }
 
        StartCoroutine(UpdateLessOftenCO());
    }

    IEnumerator UpdateLessOftenCO()
    {
        while (true)
        {
            distanceTravelled = playerCarHandler.DistanceTravelled;
            CleanUpCarsBeyondView();
            adjustDifficulty();
            SpawnNewCars();

            yield return wait;
        }
    }

    void SpawnNewCars()
    {
        distanceSinceLastCar = (distanceTravelled - distanceLastCarSpawned);
        distanceSinceLastTarget = (distanceTravelled - distanceLastTargetSpawned);
        if (distanceSinceLastCar < difficultyModifier)
        {
          return;

        } else {
            
        int[] weights = { 1, 1, 1, 1, 2, 2, 2, 3, 3, 4 };

        int weightsIndex = UnityEngine.Random.Range(0, 8);

        int amountToSpawn;

        string[] carTypesArray = { "Car AI PF Variant(Clone)", "Car AI PF Variant 1(Clone)", "Car AI PF Variant 2(Clone)", "Car AI PF Variant 3(Clone)" };

        int carTypeIndex = UnityEngine.Random.Range(0, 3);

        if (carTypesArray[carTypeIndex] == "Car AI PF Variant(Clone)")
        {
            amountToSpawn = 1;
        } else {
            amountToSpawn = weights[weightsIndex];
        }

        int startPoint;

        int targetSpawn;
        
        GameObject carToSpawn = null;
        int[] positionArray = { -6, -2, 2, 6 };

        for (int i = 0; i < amountToSpawn; i++)
        {
            Vector3 spawnPosition;
            int positionIndex = UnityEngine.Random.Range(0, positionArray.Length);
            startPoint = positionArray[positionIndex];
            List<int> numberList = new List<int>(positionArray);
            numberList.RemoveAt(positionIndex);
            positionArray = numberList.ToArray();
            float currentPosition = playerCarTransform.transform.position.z;

            foreach (GameObject aiCar in carAIPool)
            {                
                if (aiCar.name == carTypesArray[carTypeIndex])
                {
                    if (aiCar.activeInHierarchy)
                        continue;

                    carToSpawn = aiCar;    

                    spawnPosition = new Vector3(startPoint, carToSpawn.transform.position.y, currentPosition + 200);

                    if (carToSpawn == null)
                        return;

                    if (Physics.OverlapBoxNonAlloc(spawnPosition, Vector3.one * 2, overlappedCheckCollider, Quaternion.identity, otherCarsLayerMask) > 0)
                        return;

                    carToSpawn.transform.position = spawnPosition;
                    carToSpawn.SetActive(true);

                    distanceLastCarSpawned = distanceTravelled;
                    break;
                }
            }

            if (distanceSinceLastTarget > difficultyModifier)
                {
                     foreach (GameObject aiTarget in targetAIPool)
            {                
                if (aiTarget.name == carTypesArray[carTypeIndex])
                {
                    if (aiTarget.activeInHierarchy)
                        continue;

                    targetToSpawn = aiTarget;    

                    spawnPosition = new Vector3(startPoint, targetToSpawn.transform.position.y, currentPosition + 200);

                    if (targetToSpawn == null)
                        return;

                    if (Physics.OverlapBoxNonAlloc(spawnPosition, Vector3.one * 2, overlappedCheckCollider, Quaternion.identity, otherCarsLayerMask) > 0)
                        return;

                    targetToSpawn.transform.position = spawnPosition;
                    targetToSpawn.SetActive(true);

                    distanceLastCarSpawned = distanceTravelled;
                    break;
                }
            }
                }


        }
    }
    }

    void CleanUpCarsBeyondView()
    {
        foreach (GameObject aiCar in carAIPool)
        {
            if (!aiCar.activeInHierarchy)
                continue;
            
            if (aiCar.transform.position.z - playerCarTransform.position.z > 200)
            {
                aiCar.SetActive(false);
            }
            else if (aiCar.transform.position.z - playerCarTransform.position.z < -50)
            {
                aiCar.SetActive(false);
            }   
        }

        foreach (GameObject aiTarget in targetAIPool)
        {
            if (!aiTarget.activeInHierarchy)
                continue;
            
            if (aiTarget.transform.position.z - playerCarTransform.position.z > 200)
            {
                aiTarget.SetActive(false);
            }
            else if (aiTarget.transform.position.z - playerCarTransform.position.z < -50)
            {
                aiTarget.SetActive(false);
            }   
        }
    }

    void adjustDifficulty()
    {
        // Add more gradients/levels to lengthen difficulty curve
        if ((distanceTravelled / 10) < 100)
        {
            difficultyModifier = 100;
        } else if ((distanceTravelled / 10) > 100 && ((distanceTravelled / 10) < 500)) {
            difficultyModifier = (1000 / (distanceTravelled / 100));
        } else if ((distanceTravelled / 10) > 500 && ((distanceTravelled / 10) < 1000)) {
            difficultyModifier = (500 / (distanceTravelled / 100));
        } else if ((distanceTravelled / 10) > 1000) {
            difficultyModifier = (100 / (distanceTravelled / 100));
        }
            
        //Introduce decrement/increment for hitting obstacles/targets
        
        // float difficultyMultiplier = 10;

        // if ((100 - playerCollisionHandler.difficultyLevel) > 0 )
        // {
        //     difficultyModifier = (100 - playerCollisionHandler.difficultyLevel) + difficultyMultiplier;
           
        // } else if ((100 - playerCollisionHandler.difficultyLevel) == 0 )
        // {
        //     difficultyModifier = 1;
        // }
        
    }

}
