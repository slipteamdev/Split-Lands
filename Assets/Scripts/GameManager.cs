using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private string endSceneName = "EndScene";
    [SerializeField] private float endGameThreshold = 0.9f;
    [SerializeField] private AnimalSpawner animalSpawner;
    [SerializeField] private CooldownSpeedAdjuster cooldownSpeedAdjuster;

    [SerializeField] private AnimalSpawnBoostTiming increasedSpawnSpeedThreshold = AnimalSpawnBoostTiming.LastThird;
    [SerializeField] private float spawnSpeedBonus = 60f;

    private PlayerContext player1;
    private PlayerContext player2;

    private float progress;

    private float actualThreshold;
    private bool speedIncreased = false;

    public void Init(GameObject p1, GameObject p2, GameSettingsData settings)
    {
        player1 = p1.GetComponent<PlayerContext>();
        player2 = p2.GetComponent<PlayerContext>();

        increasedSpawnSpeedThreshold = settings.animalBoostTiming;
        spawnSpeedBonus = settings.animalSpawnBoostPercent;

        switch (increasedSpawnSpeedThreshold)
        {
            case AnimalSpawnBoostTiming.Never:
                actualThreshold = 0f;
                break;

            case AnimalSpawnBoostTiming.HalfTime:
                actualThreshold = settings.matchDurationSeconds / 2;
                break;
            case AnimalSpawnBoostTiming.LastThird:
                actualThreshold += settings.matchDurationSeconds / 3;
                break;
        }
    }

    // Update is called once per frame
    void Update()
    {
        progress = Map.normalicedProgress;

        if (Timer.remainingTime <= 0)
        {
            EndGameWithWinner();
        }
        if (progress >= endGameThreshold || progress <= (1 - endGameThreshold))
        {
            EndGameWithWinner();
        }
        if (Timer.remainingTime <= actualThreshold && speedIncreased == false)
        {
            IncreaseSpawnSpeed();
        }

        if (cooldownSpeedAdjuster != null && player1 != null && player2 != null)
        {
            cooldownSpeedAdjuster.ApplyMapCooldownModifier(player1, progress);
            cooldownSpeedAdjuster.ApplyMapCooldownModifier(player2, 1 - progress);
        }
    }

    private void IncreaseSpawnSpeed()
    {
        if (animalSpawner != null)
        {
            animalSpawner.IncreaseSpawnSpeed(spawnSpeedBonus);
            speedIncreased = true;
        }
    }

    private void EndGameWithWinner()
    {
        GameData.Instance.SetGameResult(progress);
        SceneManager.LoadScene(endSceneName);
    }
}
