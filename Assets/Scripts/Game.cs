using System.Collections;
using System.Collections.Generic;
using Microsoft.Win32.SafeHandles;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

using UnityEngine.UI;

public class Game : MonoBehaviour
{
    public enum GAME_STATE
    {
        Ready,
        InGame,
        GameOver
    }

    public GameObject panelReady;
    public GameObject panelIngame;
    public GameObject PanelGameOver;
    public PipelineManager pipelineManager;
    private GAME_STATE status;
    public Player Player;

    public int score;
    public TMP_Text uiScore;
    public TMP_Text uiScore2;

    public int Score
    {
        get { return score; }
        set
        {
            score = value;
            uiScore.text = score.ToString();
            uiScore2.text = score.ToString();
        }
    }


    private GAME_STATE Status
    {
        get { return status; }
        set
        {
            status = value;
            UpdateUI();
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        this.panelReady.SetActive(true);
        this.Status = GAME_STATE.Ready;
        this.Player.OnDeath += Player_OnDeath;
        this.Player.OnScore += Player_OnScore;
    }

    private void Player_OnScore(int score)
    {
        this.Score += score;
    }

    private void Player_OnDeath()
    {
        this.Status = GAME_STATE.GameOver;
        this.pipelineManager.Stop();
        // UpdateUI();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void StartGame()
    {
        this.Status = GAME_STATE.InGame;
        // UpdateUI();
        pipelineManager.StartRun();
        Player.Fly();
        Debug.LogFormat("StartGame:{0}",this.status);
    }

    public void UpdateUI()
    {
        this.panelReady.SetActive(this.status == GAME_STATE.Ready);
        this.panelIngame.SetActive(this.status == GAME_STATE.InGame);
        this.PanelGameOver.SetActive(this.status == GAME_STATE.GameOver);
    }

    public void Restart()
    {
        this.Status = GAME_STATE.Ready;
        this.pipelineManager.Init();
        this.Player.Init();
        this.Score = 0;
    }
}
