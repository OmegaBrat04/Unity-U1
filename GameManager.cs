using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
public class GameManager : MonoBehaviour
{
 public static GameManager Instance;
 public TextMeshProUGUI scoreText;
 public GameObject gameOverPanel;
 int score;
 bool gameOver;
 void Awake() { Instance = this; }
 void Start()
 {
 score = 0;
 gameOverPanel.SetActive(false);
 UpdateUI();
 }
 public void AddScore(int value)
 {
 if (gameOver) return;
 score += value;
 UpdateUI();
 }
 void UpdateUI()
 {
 scoreText.text = score.ToString();
 }
 public void GameOver()
 {
 gameOver = true;
 gameOverPanel.SetActive(true);
 }
 void Update()
 {
 if (gameOver && Input.GetKeyDown(KeyCode.R))
 SceneManager.LoadScene(SceneManager.GetActiveScene().name);
 }
}