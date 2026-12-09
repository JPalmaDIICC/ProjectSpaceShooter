
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BossHUD : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BossManager bossManager;

    [Header("UI")]
    [SerializeField] private Slider bossHealthBar;
    [SerializeField] private TMP_Text txtBossName;
    [SerializeField] private TMP_Text txtWaveStatus;

    private void Start()
    {
        bossHealthBar.gameObject.SetActive(false);
        txtBossName.gameObject.SetActive(false);
    }

    private void LateUpdate()
    {
        if (bossManager == null)
            return;

        BossEnemy boss = bossManager.ActiveBoss;

        bool bossActive =
            boss != null && !boss.IsDefeated;

        bossHealthBar.gameObject.SetActive(bossActive);
        txtBossName.gameObject.SetActive(bossActive);

        if (bossActive)
        {
            bossHealthBar.maxValue = boss.MaxHealth;
            bossHealthBar.value = boss.CurrentHealth;

            txtBossName.text =
                "GALACTIC OVERLORD - FASE " +
                boss.CurrentPhase;

            txtWaveStatus.text = "JEFE FINAL";
        }
        else if (bossManager.BossDefeated)
        {
            txtWaveStatus.text = "VICTORIA";
        }
    }
}
