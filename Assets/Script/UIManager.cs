using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class UIManager : MonoBehaviour
{
    public Image healthBar;
    private PlayerHealth playerHealth;
    [SerializeField]private GameObject resultScreen;
    [SerializeField]private TextMeshProUGUI enemyKilledText;
    [SerializeField]private TextMeshProUGUI enemyCountText;
    private int enemyKilledCount;
    public static UIManager Instance;
    void Start()
    {
        Instance=this;
    }
    private void OnEnable()
    {
        playerHealth = FindAnyObjectByType<PlayerHealth>();
        if (playerHealth !=null)
        {
            playerHealth.OnHealthChanged += UpdateHealthBar;
        }
    }
    private void OnDisable()
    {
        playerHealth = FindAnyObjectByType<PlayerHealth>();
        if (playerHealth !=null)
        {
            playerHealth.OnHealthChanged -= UpdateHealthBar;
        }
    }
    void UpdateHealthBar(float currentHealth, float maxHealth)
    {
        healthBar.fillAmount = currentHealth/ maxHealth;
        if (playerHealth.isPlayerDead)
        {
            ShowResultScreen(false);
        }
    }
    public void ShowResultScreen(bool isWon)
    {
        resultScreen.SetActive(true);
        resultScreen.GetComponent<ResultScreen>().ShowResult(isWon);
    }
    public void UpdateEnemyKilledCount()
    {
        enemyKilledCount++;
        if (enemyKilledText != null)
            enemyKilledText.text = "Killed: " + enemyKilledCount;
    }
    public void UpdateEnemyCount(int enemyCount)
    {
        if (enemyCountText != null)
            enemyCountText.text = "Enemies: " + enemyCount;
    }
}