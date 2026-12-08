using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Objective UI")]
    public TextMeshProUGUI objectiveText;

    private bool enteredBuilding = false;
    private bool foundKeycard = false;
    private bool accessedFiles = false;
    public GameObject gameOverUI;
    public GameObject impactUI;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RefreshObjectiveUI();

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void gameOver()
    {
        if(impactUI != null)
        {
            impactUI.SetActive(false);
        }

        gameOverUI.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

    }

    public void restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Debug.Log("Restart");
    }

    public void mainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Main Menu");
        Debug.Log("Main Menu");
    }

    public void quit()
    {
        Application.Quit();
        Debug.Log("Quit");
    }

    public void CompleteEnterBuilding()
    {
        enteredBuilding = true;
        RefreshObjectiveUI();
    }

    public void CompleteFindKeycard()
    {
        foundKeycard = true;
        RefreshObjectiveUI();
    }

    public void CompleteAccessFiles()
    {
        accessedFiles = true;
        RefreshObjectiveUI();
    }

    void RefreshObjectiveUI()
    {
        if (objectiveText == null) return;
       
        string obj1 = enteredBuilding ? "<color=#888888><s>[X] Enter building and collect resources</s></color>" : "[ ] Enter building and collect resources";

        string obj2 = foundKeycard ? "<color=#888888><s>[X] Find keycard</s></color>" : "[ ] Find keycard";

        string obj3 = accessedFiles ? "<color=#888888><s>[X] Locate security room to access secret files</s></color>" : "[ ] Locate security room to access secret files";
        
        objectiveText.text = $"<b>OBJECTIVES:</b>\n{obj1}\n{obj2}\n{obj3}";
    }

    public void HideObjectiveUI()
    {
        if (objectiveText != null)
            objectiveText.gameObject.SetActive(false);
    }

}
