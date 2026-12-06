using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DataSC : MonoBehaviour
{
    public string deviceID;
    public bool isFirstPlay;

    //Player's data variables
    public string pName;
    public int pHighScore, pTotalScore, pHighLv, pGems;
    public int pSFX, pTheme;
    public int pAllowClaimDaily;
    public int pDailyStreak;
    public string pLastDailyClaim;

    public int pJumpState, pInvicibleState, pDoublePointState, pFortuneState, pRevivalState, pExtraHeartState;

    public int pTreeGrowState, pWaterCount;
    private void Awake()
    {
        DontDestroyOnLoad(this);
        SettingStart();
    }
    void Start() { }
    void Update() { }

    #region Local Handle
    private void SettingStart()
    {
        deviceID = SystemInfo.deviceUniqueIdentifier;
        if (CheckFirstPlay() == true)
        {
            SetNewPlayer();
        }
        else if (CheckFirstPlay() == false)
        {
            LoadOldPlayer();
        }
    }

    #endregion

    #region Player Data Handle
    private void SetNewPlayer()
    {
        Debug.Log("in new layer");
        string subStringID = deviceID.Substring(8, 12).ToString();
        string nameFistPlay = "Player" + subStringID;
        PlayerPrefs.SetInt("HasPlayed", 1);
        PlayerPrefs.SetString("PlayerName", nameFistPlay);

        PlayerPrefs.SetInt("Highscore", 0); //For total overview, leaderboard
        PlayerPrefs.SetInt("TotalMoney", 0); //Actual player in-game currency
        PlayerPrefs.SetInt("TotalGems", 0); //Player's PIA currency
        PlayerPrefs.SetInt("TreeGrowState", 0);
        PlayerPrefs.SetInt("WaterCountExp", 0);
        PlayerPrefs.SetInt("soundState", 1);
        PlayerPrefs.SetInt("sfxState", 1);


        //Patrol Reward
        PlayerPrefs.SetInt("AllowClaimDaily", 0);
        PlayerPrefs.SetString("LastPatrolDailyTime", "");
        PlayerPrefs.SetInt("PatrolDailyStreak", 0);

        Invoke("LoadOldPlayer", 3f); //De tam thoi
    }
    private void LoadOldPlayer()
    {
        pName = PlayerPrefs.GetString("PlayerName");
        pHighScore = PlayerPrefs.GetInt("Highscore");
        pTotalScore = PlayerPrefs.GetInt("TotalMoney");
        pGems = PlayerPrefs.GetInt("TotalGems");
        pTreeGrowState = PlayerPrefs.GetInt("TreeGrowState");
        pWaterCount = PlayerPrefs.GetInt("WaterCountExp");
        pTheme = PlayerPrefs.GetInt("soundState");
        pSFX = PlayerPrefs.GetInt("sfxState");

        //Patrol Reward
        pLastDailyClaim = PlayerPrefs.GetString("LastPatrolDailyTime");
        pAllowClaimDaily = PlayerPrefs.GetInt("AllowClaimDaily");
        pDailyStreak = PlayerPrefs.GetInt("PatrolDailyStreak");
    }
    public void DataDelete()
    {
        PlayerPrefs.DeleteAll();
        SetNewPlayer();
        //infor.GetPlayerData();
    }
    public void UploadPlayerData()
    {

    }
    #endregion

    #region Data Update
    public void UpdatePName(string name)
    {
        PlayerPrefs.SetString("PlayerName", name);
        pName = PlayerPrefs.GetString("PlayerName");
    }
    public void UpdateHighScore(int highScore)
    {
        PlayerPrefs.SetInt("Highscore", highScore);
        pHighScore = PlayerPrefs.GetInt("Highscore");
    }
    public void UpdateTotalCoin(int type, int currency)
    {
        if (type == 0) 
        {
            PlayerPrefs.SetInt("Totalscore", currency);
            pTotalScore = PlayerPrefs.GetInt("Totalscore");
        }
        else if(type == 1)
        {
            PlayerPrefs.SetInt("TotalGems", currency);
            pGems = PlayerPrefs.GetInt("TotalGems");
        }
    }
    public void UpdateSoundState(int type, int state)
    {
        switch (type)
        {
            case 0:
                PlayerPrefs.SetInt("soundState", state);
                pTheme = PlayerPrefs.GetInt("soundState");
                break;
            case 1:
                PlayerPrefs.SetInt("sfxState", state);
                pSFX = PlayerPrefs.GetInt("sfxState");
                break;
        }
    }
    public void UpdatePatrolDailyReward(string lastPatrolDaily)
    {
        PlayerPrefs.SetString("LastPatrolDailyTime", lastPatrolDaily);
        pLastDailyClaim = PlayerPrefs.GetString("LastPatrolDailyTime");
    }
    public void UpdateAllowClaimDaily(int state)
    {
        PlayerPrefs.SetInt("AllowClaimDaily", state);
        pAllowClaimDaily = PlayerPrefs.GetInt("AllowClaimDaily");
    }
    public void UpdateStreak(int value)
    {
        PlayerPrefs.SetInt("PatrolDailyStreak", value);
        pDailyStreak = value;
    }
    public void UpdateTreeGrowState(int value)
    {
        PlayerPrefs.SetInt("TreeGrowState", value);
        pTreeGrowState = PlayerPrefs.GetInt("TreeGrowState");
    }
    public void UpdateWaterTimeCount(int value)
    {
        PlayerPrefs.SetInt("WaterCountExp", value);
        pWaterCount = PlayerPrefs.GetInt("WaterCountExp");
    }
    #endregion

    #region Checking Zone
    private bool CheckFirstPlay()
    {
        print("FirstPlay: " + PlayerPrefs.GetInt("HasPlayed"));
        if (PlayerPrefs.GetInt("HasPlayed") == 1)
        {
            return isFirstPlay = false;
        }
        else return true;
    }
    #endregion
}
