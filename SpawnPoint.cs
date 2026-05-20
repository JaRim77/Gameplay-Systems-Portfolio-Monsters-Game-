using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    public GameObject[] normalObjectPrefab;
    public GameObject specialObjectPrefab;
    public Transform canvas;
    public SpawnBuilding curBuild;
    public TextMeshProUGUI countdownText;

    public static SpawnPoint instance;
    private GameObject currentObject;
    private float countdownDuration = 60f;



    private void Awake() {
        instance = this;
    }

    public void SpawnBuild() {
        GameObject buildToSpawn = normalObjectPrefab[Random.Range(0, normalObjectPrefab.Length)];
        Instantiate(buildToSpawn, canvas);

    }

    public void ReplaceBuild() {
        if (normalObjectPrefab != null) {
            SpawnBuild();
        } else {
            Debug.LogWarning("not found");
        }
        
    }

    public IEnumerator StartCountdown() {
        float timeLeft = countdownDuration;

        while (timeLeft > 0) {
            countdownText.text = "Time Left: " + Mathf.CeilToInt(timeLeft).ToString();
            timeLeft -= Time.deltaTime;
            yield return null;
        }

        countdownText.text = "Game Over!";


    }
}
