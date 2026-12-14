using UnityEngine;

public class ValidationScorer : MonoBehaviour
{
    public int ProcessedCount { get; private set; }
    public int CorrectCount { get; private set; }
    public int IncorrectCount { get; private set; }

    public float AccuracyRatio => ProcessedCount > 0 ? (float)CorrectCount / ProcessedCount : 1f;

    public void ResetDailyStats()
    {
        ProcessedCount = 0;
        CorrectCount = 0;
        IncorrectCount = 0;
    }

    /// <summary>
    /// Mengembalikan true jika keputusan pemain benar, false jika salah.
    /// </summary>
    public bool Evaluate(MessageInstance message, bool choseReport)
    {
        if (message == null || message.isProcessed) return false;

        message.isProcessed = true;
        message.wasReported = choseReport;
        ProcessedCount++;

        bool isCorrect = (message.isPhishing && choseReport) || (!message.isPhishing && !choseReport);
        if (isCorrect) CorrectCount++;
        else IncorrectCount++;

        string action = choseReport ? "Reported" : "Released";
        string actual = message.isPhishing ? "Phising" : "Safe";
        Debug.Log($"[Score] {(isCorrect ? "BENAR" : "SALAH")} | Aksi: {action} | Asli: {actual} | Total: {CorrectCount}/{ProcessedCount} (Akurasi: {AccuracyRatio * 100f:0}%)");

        return isCorrect;
    }
}