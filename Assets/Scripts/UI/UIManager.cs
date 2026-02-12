using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Player 1 HUD")]
    public Slider P1_HealthBar;
    public Text P1_HealthText;
    public Text P1_AmmoText;
    public Text P1_ScoreText;
    public Image P1_WeaponIcon; // Optional placeholder

    [Header("Player 2 HUD")]
    public Slider P2_HealthBar;
    public Text P2_HealthText;
    public Text P2_AmmoText;
    public Text P2_ScoreText;
    public Image P2_WeaponIcon;

    [Header("General")]
    public Text TimerText;
    public Text WinText;
    public GameObject WinScreen;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    private void Update()
    {
        if (GameManager.Instance)
        {
            float time = GameManager.Instance.TimeRemaining;
            int minutes = Mathf.FloorToInt(time / 60);
            int seconds = Mathf.FloorToInt(time % 60);
            TimerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);

            P1_ScoreText.text = "Score: " + GameManager.Instance.P1Score;
            P2_ScoreText.text = "Score: " + GameManager.Instance.P2Score;
        }
    }

    public void UpdateHealthUI(int playerID, float currentHealth)
    {
        if (playerID == 1)
        {
            if (P1_HealthBar) P1_HealthBar.value = currentHealth;
            if (P1_HealthText) P1_HealthText.text = currentHealth.ToString("0");
        }
        else
        {
            if (P2_HealthBar) P2_HealthBar.value = currentHealth;
            if (P2_HealthText) P2_HealthText.text = currentHealth.ToString("0");
        }
    }

    public void UpdateWeaponUI(int playerID, WeaponBase weapon)
    {
        string ammoStr = weapon.CurrentAmmo + "/" + weapon.MaxAmmo;
        string nameStr = weapon.WeaponName;

        if (playerID == 1)
        {
            if (P1_AmmoText) P1_AmmoText.text = nameStr + "\n" + ammoStr;
        }
        else
        {
            if (P2_AmmoText) P2_AmmoText.text = nameStr + "\n" + ammoStr;
        }
    }
}
