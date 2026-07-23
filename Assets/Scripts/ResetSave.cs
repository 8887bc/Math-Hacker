using UnityEngine;

public class ResetSave : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            LevelDatabaseManager.Instance.ResetAllLevels();
            Debug.Log("All levels locked.");
        }

        if (Input.GetKeyDown(KeyCode.U))
        {
            LevelDatabaseManager.Instance.UnlockAllLevels();
            Debug.Log("All levels unlocked.");
        }
    }
}