using UnityEngine;

public class ErrorMessages : MonoBehaviour, ILogHandler
{
    private ILogHandler defaultLogHandler;
    public Party party;

    void Awake()
    {
        defaultLogHandler = Debug.unityLogger.logHandler;
        Debug.unityLogger.logHandler = this;
    }

    public void LogFormat(LogType logType, Object context, string format, params object[] args)
    {
        string msg = string.Format(format, args);

        if (msg.Contains("Error") && party != null) // Show error message if "Error" is in Debug.Log
        {
            party.DisplayError(msg);
        }

        defaultLogHandler.LogFormat(logType, context, format, args);
    }

    public void LogException(System.Exception exception, Object context)
    {
        defaultLogHandler.LogException(exception, context);
    }
}