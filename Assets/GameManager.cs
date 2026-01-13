using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public GameObject endGamePanel;           // 結束畫面 Panel
    public TextMeshProUGUI endGameText;       // 顯示結果的文字

    // 呼叫結束畫面
    public void EndGame(string result)
    {
        endGamePanel.SetActive(true);         // 顯示 Panel
        endGameText.text = result;            // 顯示 "Victory!" 或 "Game Over!"
        Time.timeScale = 0f;                  // 暫停遊戲
        Debug.Log("已顯示結束畫面：" + result);
    }

    // 重新開始遊戲
    public void RestartGame()
    {
        Time.timeScale = 1f;                  // 恢復時間
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // 重載場景
    }
}