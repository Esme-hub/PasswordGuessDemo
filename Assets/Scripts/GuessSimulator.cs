// Assets/Scripts/GuessSimulator.cs
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class GuessSimulator : MonoBehaviour
{
    [Header("Local secret (for demo only)")]
    [Tooltip("Set the 5-digit secret here (e.g., 04237). This must be 5 digits.")]
    public string secret = "04237";

    [Header("UI (optional)")]
    public Text statusText;
    public Button startButton;

    private volatile bool found = false;
    private string foundGuess = null;

    void Start()
    {
        if (startButton != null) startButton.onClick.AddListener(StartBruteForce);
        ValidateSecret();
        UpdateStatus("Ready. Press Start to run local simulation.");
    }

    void ValidateSecret()
    {
        if (secret == null || secret.Length != 5 || !int.TryParse(secret, out _))
        {
            Debug.LogWarning("Secret should be a 5-digit number. Resetting to 00000.");
            secret = "00000";
        }
    }

    public void StartBruteForce()
    {
        if (startButton != null) startButton.interactable = false;
        UpdateStatus("Starting brute force (local)...");
        found = false;
        foundGuess = null;
        Task.Run(() => BruteForceLoop());
    }

    private void BruteForceLoop()
    {
        var sw = Stopwatch.StartNew();
        for (int i = 0; i <= 99999; i++)
        {
            string candidate = i.ToString("D5");
            if (candidate == secret)
            {
                sw.Stop();
                found = true;
                foundGuess = candidate;
                UnityEngine.Debug.Log($"Found! secret = {foundGuess} after {i + 1} attempts; time = {sw.ElapsedMilliseconds} ms");
                return;
            }
            if (found) return;
        }
        sw.Stop();
        UnityEngine.Debug.Log($"Not found after full search. Time = {sw.ElapsedMilliseconds} ms");
    }

    void Update()
    {
        if (found)
        {
            UpdateStatus($"Found secret: {foundGuess}");
            if (startButton != null) startButton.interactable = true;
            found = false;
        }
    }

    private void UpdateStatus(string s)
    {
        Debug.Log(s);
        if (statusText != null) statusText.text = s;
    }
}
