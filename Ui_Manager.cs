using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class UI_Manager : MonoBehaviour
{
    public static bool returnFromGame = false;

    public GameObject loadingPanel;
    public GameObject mainMenuPanel;
    public Slider loadingBar;
    public float loadTime = 3f; // seconds of fake loading

    public GameObject LevelSelection;
    public GameObject ModeSelection;
    public GameObject Store;
    public GameObject RateUs;
    public GameObject Settings;
    public GameObject Policy;
    public GameObject Exit;
    public GameObject UnlockEverything;
    public GameObject DailyReward;
    public GameObject LevelComplete;
    public GameObject LevelFail;
    public GameObject Pause;
    public GameObject GamePlay;


    private void Start()
    {
        if (returnFromGame)
        {
            // Came from gameplay → skip loading and daily reward
            loadingPanel.SetActive(false);
            mainMenuPanel.SetActive(true);
            DailyReward.SetActive(false);

            // Reset the flag so next time works normally
            returnFromGame = false;
        }
        else
        {
            // Normal startup → show loading + daily reward
            loadingPanel.SetActive(true);
            mainMenuPanel.SetActive(false);
            StartCoroutine(ShowLoadingThenMenu());
        }
    }

    IEnumerator ShowLoadingThenMenu()
    {
        float elapsed = 0f;

        // Ensure slider starts at 0
        if (loadingBar != null)
            loadingBar.value = 0f;

        // Wait and update progress
        while (elapsed < loadTime)
        {
            elapsed += Time.deltaTime;

            if (loadingBar != null)
                loadingBar.value = elapsed / loadTime;

            yield return null;
        }

        // Switch panels
        loadingPanel.SetActive(false);
        mainMenuPanel.SetActive(true);

        yield return new WaitForSeconds(3f);
        DailyReward.SetActive(true);
       
    }

    public void MainmenuPlay()
    {
        mainMenuPanel.SetActive(false);
        LevelSelection.SetActive(true);
    }

    public void LevelSelectiolnPlay() 
    {
      LevelSelection.SetActive(false);
      ModeSelection.SetActive(true);
    }

   public void OpenStore()
    {
        mainMenuPanel.SetActive(false);
        LevelSelection.SetActive(false );
        ModeSelection.SetActive(false );
        Store.SetActive(true);
    }

    // Exit Button And Panel
    public void ExitGame()
    {
        mainMenuPanel.SetActive(false);
       Exit.SetActive(true);
    }

    public void Yes()
    {
        Application.Quit();
    }

    public void No()
    {
        Exit.SetActive(false);
        mainMenuPanel.SetActive(true );
    }
    // Back Buttons in each screen
    public void BackMode()
    {
        ModeSelection.SetActive(false );
        LevelSelection.SetActive(true);
    }

    public void LevelSelectionBack()
    {
        LevelSelection.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    public void StoreBack()
    {
       Store.SetActive(false );
       mainMenuPanel.SetActive(true );
    }
     // Settings Panel 
    public void SettingsPanel()
    {
        mainMenuPanel.SetActive(false);
        Settings.SetActive(true);
    }
    public void Home()
    {
        Settings.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    public void Save()
    {
        Settings.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    // Rate Us btn
    public void OpenRateUs()
    {
        mainMenuPanel.SetActive(false);
        RateUs.SetActive(true);
    }

    public void Later()
    {
        RateUs.SetActive(false);
        mainMenuPanel.SetActive(true);
    }
    // Privay Policy btn
    public void PrivacyPolicy()
    {
        mainMenuPanel.SetActive(false);
        Policy.SetActive(true);
    }

    public void Accept()
    {
        Policy.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    public void OpenCoins()
    {
        mainMenuPanel.SetActive(false);
        Store.SetActive(true);
    }

    public void UnlockAllLevels()
    {
        LevelSelection.SetActive(false);
        UnlockEverything.SetActive(true);
    }

    // Play (Open Next Scene)
    public void playFromModes()
    {
        SceneManager.LoadScene(1);
    }
    
    public void DailyRewardCross()
    {
        DailyReward.SetActive(false);
        
    }

    public void UnlolckEverthingCross()
    {
        UnlockEverything.SetActive(false);
        LevelSelection.SetActive(true);
    }
    // Pause Panel

    public void PauseBtn()
    {
        Pause.SetActive(true);
    }

    public void HomeForGamePLay()
    {
        UI_Manager.returnFromGame = true; 
        SceneManager.LoadScene(0);
    }

    public void RestartAfterPause()
    {
        SceneManager.LoadScene(1);
    }



}
