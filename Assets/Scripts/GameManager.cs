using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Start is called before the first frame update
    public int wave;
    public int enemiesLeft;
    public GuiManager guiManager;
    bool waveEnded;
    public int enemiesToSpawn;
    public int kills = 0;
    private GameObject[] diceSpawns;
    void Start(){
        diceSpawns = GameObject.FindGameObjectsWithTag("DiceSpawns");
    }

    // Update is called once per frame
    void Update()
    {
        enemiesLeft = GameObject.FindGameObjectsWithTag("Enemy").Length;
        guiManager.EnemiesLeft(enemiesLeft);
    }

    void EndWave(){

    }

    void StartWave(){
        
    }

    void SpawnDice(){
        for (int i = 0; i <= 3; i++){
            int diceSpawnIndex = Random.Range(0, diceSpawns.Length);
        }
    }
}
