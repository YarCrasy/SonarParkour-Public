using UnityEngine;

public class Goal : MonoBehaviour
{
    bool completed;

    void OnTriggerEnter(Collider col)
    {
        if (completed || !col.gameObject.CompareTag("Player"))
            return;

        completed = true;
        RunTimerService.CompleteRun();
        ScenesManager.LoadScene("GameOverScene");
    }
}
