using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Party : MonoBehaviour
{
    public string levelID; // Scene Name

    // Health variables
    public int MaxHealth;
    public int currHealth;
    public Image healthOv1;
    public Image healthOv2;
    public GameObject Healthbar;


    public Transform[] Agents;
    public Text[] menuObj;
    public Text Equation;
    public Text EquationTracker;
    public Text[] Actions;

    // Enemies
    public List<Enemy> Enemies;
    public int selectedEnemyIndex = 0;

    public Text BackButton;

    // Game Over
    public GameObject GameOver;
    public Text GameOverText;
    public Text GameOverButtons;

    // Win
    public Text WinText;
    public Text ErrorMessage;

    // Audio
    public AudioSource SFXNavigate;
    public AudioSource SFXSelect;
    public AudioSource SFXAttackImpact;
    public AudioSource SFXOpenMenu;

    private Text healthText;

    private string[,] menu = new string[4, 6];
    private int[,] menuNums = new int[4, 2];

    private string[] eqNums = new string[3];
    private string[] eqOper = new string[2];
    private int answer;
    private bool[] actionTracker = new bool[5];

    private int agentIndex;
    private int menuIndex;
    private bool inMenu;
    private int turn;

    private bool backSelected = false;

    private int gameOverSelection = 0;
    private bool inGameOver = false;
    private bool gameOverFinished = false;

    private int deadEnemies = 0;

    void Start()
    {
        //Initialize Health
        currHealth = MaxHealth;
        healthText = Healthbar.GetComponentInChildren<Text>();
        healthText.text = currHealth + "";

        // Highlight selected agent
        Agents[0].Find("Highlight").gameObject.SetActive(true);

        // Set up menus
        agentIndex = 0;
        menuIndex = 0;
        inMenu = false;
        turn = 0;

        for (int i = 0; i < menu.GetLength(0); i++)
        {
            for (int j = 0; j < menu.GetLength(1); j++)
            {
                menu[i, j] = "";
                if (j < menuNums.GetLength(1))
                    menuNums[i, j] = Random.Range(1, 14);
            }
        }
        menu[0, 0] = "Operator: +";
        menu[1, 0] = "Operator: -";
        menu[2, 0] = "Operator: ×";
        menu[3, 0] = "Operator: ÷";
        RefactorMenuData();

        // Set up equation
        eqNums[0] = "_";
        eqNums[1] = "_";
        eqNums[2] = "_";
        eqOper[0] = "_";
        eqOper[1] = "_";
        answer = -999;

        // Set Up Action Tracking
        for (int i = 0; i < actionTracker.Length; i++)
            actionTracker[i] = false;


        foreach (var e in Enemies)
        {
            if (e != null)
                e.OnEnemyDeath += HandleEnemyDeath;
        }


        StartCoroutine(ScrollLevelTitle());
    }

    // Show level title sequence on level load
    private IEnumerator ScrollLevelTitle()
    {
        WinText.gameObject.SetActive(true);

        yield return new WaitForSeconds(1f);

        string title = "Level";
        LevelDatabase db = LevelDatabase.Load();
        LevelData level = db.levels.Find(l => l.sceneName == levelID);
        if (level != null)
            title = level.displayTitle;

        WinText.text = "";
        for (int i = 0; i < title.Length; i++)
        {
            WinText.text = title.Substring(0, i + 1);
            yield return new WaitForSeconds(0.05f);
        }

        yield return new WaitForSeconds(3f);

        for (int i = title.Length; i > 0; i--)
        {
            WinText.text = title.Substring(0, i - 1);
            yield return new WaitForSeconds(0.03f);
        }

        WinText.gameObject.SetActive(false);
        WinText.text = "";
    }

    void Update()
    {
        // Game over screen
        if (inGameOver)
        {
            if (!gameOverFinished)
                return; 

            if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
            {
                SFXNavigate.Play();
                gameOverSelection = 0;
                UpdateGameOverCursor();
            }
            else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
            {
                SFXNavigate.Play();
                gameOverSelection = 1;
                UpdateGameOverCursor();
            }
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
            {
                SFXSelect.Play();
                if (gameOverSelection == 0)
                {
                    SceneManager.LoadScene("MainMenu");
                }
                else
                {
                    Application.Quit();
                }
            }

            return;
        }

        // Back button navigation
        if (backSelected)
        {
            if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                backSelected = false;
                Agents[agentIndex].Find("Highlight").gameObject.SetActive(true);
                BackButton.text = "Back";
            }
            else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
            {
                SceneManager.LoadScene("WorldMap");
            }
            return;
        }

        if (!inMenu)
        {
            if (backSelected)
            {
                if (Input.GetKeyDown(KeyCode.RightArrow))
                {
                    backSelected = false;
                    Agents[agentIndex].Find("Highlight").gameObject.SetActive(true);
                    BackButton.text = "Back";
                }
                else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
                {
                    SceneManager.LoadScene("WorldMap");
                }
                return;
            }

            // Normal agent navigation
            if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
            {
                SFXNavigate.Play();
                Agents[agentIndex].Find("Highlight").gameObject.SetActive(false);
                agentIndex = (agentIndex == 0) ? 3 : agentIndex - 1;
                Agents[agentIndex].Find("Highlight").gameObject.SetActive(true);
            }
            else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
            {
                SFXNavigate.Play();
                Agents[agentIndex].Find("Highlight").gameObject.SetActive(false);
                agentIndex = (agentIndex == 3) ? 0 : agentIndex + 1;
                Agents[agentIndex].Find("Highlight").gameObject.SetActive(true);
            }
            else if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                // Select back button
                SFXNavigate.Play();
                backSelected = true;
                Agents[agentIndex].Find("Highlight").gameObject.SetActive(false);
                BackButton.text = ">Back";
            }
        }
        else
        {
            // Menu Navigations
            int maxIndex = 0;
            for (int i = 0; i < menu.GetLength(1); i++)
            {
                if (!menu[agentIndex, i].Equals(string.Empty))
                {
                    maxIndex++;
                }
            }
            maxIndex--;
            if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
            {
                SFXNavigate.Play();
                menuIndex = (menuIndex == 0) ? maxIndex : menuIndex - 1;
                UpdateMenus();
            }
            else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
            {
                SFXNavigate.Play();
                menuIndex = (menuIndex == maxIndex) ? 0 : menuIndex + 1;
                UpdateMenus();
            }



            // Selecting Actions


            if (( Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space) ) && (!actionTracker[agentIndex] || !actionTracker[4]))
            {
                SFXSelect.Play();
                if (turn == 0 || turn == 2 || turn == 4)
                {
                    if (menuIndex == 0)
                    {
                        Debug.Log("Error: Select a number.");
                        return;
                    }

                    if (eqNums[0].Equals("_"))
                        eqNums[0] = "" + menuNums[agentIndex, menuIndex - 1];
                    else if (eqNums[1].Equals("_"))
                        eqNums[1] = "" + menuNums[agentIndex, menuIndex - 1];
                    else
                        eqNums[2] = "" + menuNums[agentIndex, menuIndex - 1];
                }
                else
                {
                    if (menuIndex == 0)
                    {
                        string oper = menu[agentIndex, menuIndex].Substring(menu[agentIndex, menuIndex].Length - 1, 1);

                        if (oper == "÷" && !IsDivisionPossible())
                        {
                            DisplayError("Error: No valid numbers for division.");
                            return;
                        }

                        if (eqOper[0].Equals("_"))
                            eqOper[0] = menu[agentIndex, menuIndex].Substring(menu[agentIndex, menuIndex].Length - 1, 1);
                        else
                            eqOper[1] = menu[agentIndex, menuIndex].Substring(menu[agentIndex, menuIndex].Length - 1, 1);
                    }
                    else
                    {
                        Debug.Log("Error: Select an operator.");
                        return;
                    }
                }
                bool isValid = SetEquation();

                if (isValid)
                {
                    TrackActions();
                    turn++;
                }
                else
                {
                    Debug.Log("Error: Invalid selection. Try again.");
                }
            }
        }

        // Open agent menu
        if (!inMenu && Input.GetKeyDown(KeyCode.RightArrow))
        {
            SFXOpenMenu.Play();
            Agents[agentIndex].Find("Menu").gameObject.SetActive(true);
            inMenu = true;
            menuIndex = 0;
            UpdateMenus();
        }

        // Close agent menu
        if (inMenu && Input.GetKeyDown(KeyCode.LeftArrow))
        {
            SFXOpenMenu.Play();
            Agents[agentIndex].Find("Menu").gameObject.SetActive(false);
            inMenu = false;
        }
    }

    // Convert menu data into visible text
    void UpdateMenus()
    {
        for (int i = 0; i < menuObj.Length; i++)
        {
            string str = "";
            for (int j = 0; j < menu.GetLength(1); j++)
            {
                if (string.IsNullOrEmpty(menu[i, j])) continue;

                if (i == agentIndex && j == menuIndex && inMenu)
                    str += (j != 0 ? "\n" : "") + ">" + menu[i, j];
                else
                    str += (j != 0 ? "\n" : "") + menu[i, j];
            }
            menuObj[i].text = str;
        }
    }

    // Remove selection highlight at the end of player turn
    private void RemoveSelectionHighlight()
    {
        foreach (var agent in Agents)
        {
            agent.Find("Highlight").gameObject.SetActive(false);
        }
    }


    // Rewrite menu data
    void RefactorMenuData()
    {
        for (int i = 0; i < menuNums.GetLength(0); i++)
        {
            for (int j = 0;j < menuNums.GetLength(1);j++)
            {
                menu[i, j + 1] = "Number: " + menuNums[i,j];
            }
        }
        UpdateMenus();
    }

    // Calculate and print equation
    bool SetEquation() {
        bool valid = true;
        bool canAnswer = true;
        if (eqNums[0].Equals("_"))
            canAnswer = false;
        if (!eqNums[0].Equals("_"))
            answer = int.Parse(eqNums[0]);
        if (!eqNums[1].Equals("_") && !eqOper[0].Equals("_"))
        {
            switch (eqOper[0])
            {
                case "+":
                    answer += int.Parse(eqNums[1]);
                    break;
                case "-":
                    answer -= int.Parse(eqNums[1]);
                    break;
                case "×":
                    answer *= int.Parse(eqNums[1]);
                    break;
                case "÷":
                    if (answer % int.Parse(eqNums[1]) == 0)
                        answer /= int.Parse(eqNums[1]);
                    else
                    {
                        eqNums[1] = "_";
                        valid = false;
                    }
                    break;
            }
        }
        if (!eqNums[2].Equals("_") && !eqOper[1].Equals("_"))
        {
            switch (eqOper[1])
            {
                case "+":
                    answer += int.Parse(eqNums[2]);
                    break;
                case "-":
                    answer -= int.Parse(eqNums[2]);
                    break;
                case "×":
                    answer *= int.Parse(eqNums[2]);
                    break;
                case "÷":
                    if (answer % int.Parse(eqNums[2]) == 0)
                        answer /= int.Parse(eqNums[2]);
                    else
                    {
                        eqNums[2] = "_";
                        valid = false;
                    }
                    break;
            }
        }

        Equation.text = "( " + eqNums[0] + " " + eqOper[0] + " " + eqNums[1] + " ) " + eqOper[1] + " " + eqNums[2] + " = " + (canAnswer ? answer : "?");
        UpdateEquationTracker();

        if (valid && canAnswer && !eqNums[2].Equals("_"))
        {
            PlayAndReset();
        }
        return valid;
    }


    // Track what you are allowed to do on your turn
    void TrackActions()
    {
        if (actionTracker[agentIndex] && !actionTracker[4])
        {
            actionTracker[4] = true;
            Color c = Actions[4].color;
            c.a = 0.1f;
            Actions[4].color = c;
        }
        else if (!actionTracker[agentIndex])
        {
            actionTracker[agentIndex] = true;
            Color c = Actions[agentIndex].color;
            c.a = 0.1f;
            Actions[agentIndex].color = c;
        }
        else
        {
            Debug.Log("Error: Action impossible.");
        }
    }

    // Apply player attack and start enemy turn
    void PlayAndReset()
    {
        foreach (Enemy e in Enemies)
        {
            if (e != null)
            {
                e.Damage(answer);
                if (Mathf.Abs(e.ID - answer) < 5)
                {
                    SFXAttackImpact.Play();
                }
            }
        }
        RemoveSelectionHighlight();
        StartCoroutine(EnemyAttackPhase());
    }

    // Move the arrow indicating next blank to fill
    void UpdateEquationTracker()
    {
        string eq = Equation.text;

        int targetIndex = eq.IndexOf('_');

        if (targetIndex == -1)
        {
            EquationTracker.text = "";
            return;
        }

        char[] tracker = new char[eq.Length];
        for (int i = 0; i < tracker.Length; i++)
            tracker[i] = ' ';

        tracker[targetIndex] = '↓';

        EquationTracker.text = new string(tracker);
    }

    // Each enemy makes an attack
    private IEnumerator EnemyAttackPhase()
    {
        foreach (Enemy enemy in Enemies)
        {
            if (enemy == null) continue;
            if (enemy.GetCurrentHealth() > 0)
            {
                yield return new WaitForSeconds(0.8f);
                SFXAttackImpact.Play();
                enemy.Attack();
                TakeDamage(enemy.AttackDamage);
            }
        }

        if (AllEnemiesDefeated())
        {
            StartCoroutine(WinSequence());
            yield break;
        }

        ResetPlayerTurn();
    }


    // Reset player state when turn started
    private void ResetPlayerTurn()
    {
        agentIndex = 0;
        RemoveSelectionHighlight();
        Agents[agentIndex].Find("Highlight").gameObject.SetActive(true);
        menuIndex = 0;
        inMenu = false;
        turn = 0;

        eqNums[0] = "_";
        eqNums[1] = "_";
        eqNums[2] = "_";
        eqOper[0] = "_";
        eqOper[1] = "_";
        answer = -999;

        SetEquation();
        UpdateEquationTracker();

        for (int i = 0; i < 4; i++)
            Agents[i].Find("Menu").gameObject.SetActive(false);

        for (int i = 0; i < actionTracker.Length; i++)
        {
            Color c = Actions[i].color;
            c.a = 1f;
            Actions[i].color = c;
            actionTracker[i] = false;
        }

        RefactorMenuData();

        backSelected = false;
        BackButton.text = "Back";
    }

    // Reduce player health and apply to UI
    public void TakeDamage(int amount)
    {
        currHealth -= amount;
        currHealth = Mathf.Max(0, currHealth);

        if (healthText != null)
            healthText.text = currHealth.ToString();

        float healthPercent = (float)currHealth / MaxHealth;

        if (healthOv1 != null)
        {
            Vector3 s = healthOv1.transform.localScale;
            s.y = 1-healthPercent;
            healthOv1.transform.localScale = s;
        }
        if (healthOv2 != null)
        {
            Vector3 s = healthOv2.transform.localScale;
            s.y = 1-healthPercent;
            healthOv2.transform.localScale = s;
        }
        if (healthText != null)
        {
            if (healthPercent <= 0.11f)
            {
                healthText.transform.localPosition = new Vector3(-640f, 0f, 0f);
                healthText.color = Color.white;
            }
            else
            {
                healthText.transform.localPosition = new Vector3(-595f, 0f, 0f); 
                healthText.color = Color.black; 
            }
        }

        if (currHealth <= 0)
            PartyDeath();
    }

    // Player death
    private void PartyDeath()
    {
        inGameOver = true;
        GameOver.SetActive(true);
        GameOverText.text = "";
        GameOverButtons.text = "";
        StartCoroutine(GameOverSequence());
    }

    // Animate game over sequence and display menu
    private IEnumerator GameOverSequence()
    {
        string line1 = "Game Over";
        string line2 = "Title Screen\nQuit";

        for (int i = 0; i < line1.Length; i++)
        {
            GameOverText.text = line1.Substring(0, i + 1);
            yield return new WaitForSeconds(0.02f);
        }

        yield return new WaitForSeconds(0.3f);

        for (int i = 0; i < line2.Length; i++)
        {
            GameOverButtons.text = line2.Substring(0, i + 1);
            yield return new WaitForSeconds(0.02f);
        }

        yield return new WaitForSeconds(0.1f);

        gameOverSelection = 0;
        UpdateGameOverCursor();
        GameOverButtons.text = ">Title Screen\nQuit";

        gameOverFinished = true;
    }

    // Navigate game over menu
    private void UpdateGameOverCursor()
    {
        if (!gameOverFinished) return;

        if (gameOverSelection == 0)
            GameOverButtons.text = ">Title Screen\nQuit";
        else
            GameOverButtons.text = "Title Screen\n>Quit";
    }

    // Display error messages
    private Coroutine errorRoutine;
    public void DisplayError(string message)
    {
        if (errorRoutine != null)
            StopCoroutine(errorRoutine);

        errorRoutine = StartCoroutine(AnimateError(message));
    }
    // Animate displayed error messages
    private IEnumerator AnimateError(string message)
    {
        ErrorMessage.text = "";
        ErrorMessage.gameObject.SetActive(true);

        for (int i = 0; i < message.Length; i++)
        {
            ErrorMessage.text = message.Substring(0, i + 1);
            yield return new WaitForSeconds(0.03f);
        }

        yield return new WaitForSeconds(2f);

        for (int i = message.Length; i > 0; i--)
        {
            ErrorMessage.text = message.Substring(0, i - 1);
            yield return new WaitForSeconds(0.03f);
        }

        ErrorMessage.gameObject.SetActive(false);
        ErrorMessage.text = "";
        errorRoutine = null;
    }

    // Check if there are enemies
    private bool AllEnemiesDefeated()
    {
        Enemies.RemoveAll(e => e == null);

        return Enemies.Count == 0;
    }


    // Prevent division-related softlocking
    private bool IsDivisionPossible()
    {
        int current = 0;
        bool hasValidStart = false;

        if (!eqNums[0].Equals("_"))
        {
            current = int.Parse(eqNums[0]);
            hasValidStart = true;
        }

        if (hasValidStart && !eqNums[1].Equals("_") && !eqOper[0].Equals("_"))
            current = ApplyToDivisionCalc(current, int.Parse(eqNums[1]), eqOper[0]);

        if (hasValidStart && !eqNums[2].Equals("_") && !eqOper[1].Equals("_"))
            current = ApplyToDivisionCalc(current, int.Parse(eqNums[2]), eqOper[1]);

        for (int agent = 0; agent < 4; agent++)
        {
            if (actionTracker[agent] && actionTracker[4])
                continue;

            for (int i = 0; i < menuNums.GetLength(1); i++)
            {
                int n = menuNums[agent, i];

                if (n == 0)
                    continue;

                if (current % n == 0)
                    return true;
            }
        }

        return false;
    }

    // Apply operator to division calculation
    private int ApplyToDivisionCalc(int a, int b, string op)
    {
        switch (op)
        {
            case "+": return a + b;
            case "-": return a - b;
            case "×": return a * b;
            case "÷": return (b != 0 && a % b == 0) ? a / b : a;
        }
        return a;
    }

    // Enemy death
    private void HandleEnemyDeath(Enemy e)
    {
        deadEnemies++;

        Enemies.Remove(e);

        if (Enemies.Count == 0)
            StartCoroutine(WinSequence());
    }

    // Animate win sequence and unlock level for level list
    private IEnumerator WinSequence()
    {
        inGameOver = true;
        WinText.gameObject.SetActive(true);
        WinText.text = "";

        LevelDatabaseManager.Instance.UnlockLevel(levelID);

        string message = "YOU WIN!";

        for (int i = 0; i < message.Length; i++)
        {
            WinText.text = message.Substring(0, i + 1);
            yield return new WaitForSeconds(0.04f);
        }

        yield return new WaitForSeconds(1.0f);

        SceneManager.LoadScene("WorldMap");
    }
}
