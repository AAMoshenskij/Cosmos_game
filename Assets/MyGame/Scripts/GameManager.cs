using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    
    private int score = 0;
    private int combo = 0;
    private int wave = 1;
    private int asteroidsDestroyedInWave = 0;
    private int hitsCount = 0;          // Счётчик попаданий по станции
    private bool isGameOver = false;     // Флаг окончания игры
    
    public int asteroidsPerWave = 5;
    public int maxHits = 5;              // Максимум попаданий до поражения
    
    private Text scoreText;
    private Text comboText;
    private Text waveText;
    private Text hitsText;               // Новый текст для счётчика попаданий
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        CreateUI();
    }
    
    void CreateUI()
    {
        // Создаём Canvas
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("Canvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();
        }
        
        // ScoreText
        GameObject scoreObj = new GameObject("ScoreText");
        scoreObj.transform.SetParent(canvas.transform);
        scoreText = scoreObj.AddComponent<Text>();
        scoreText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        scoreText.fontSize = 36;
        scoreText.color = Color.white;
        scoreText.text = "Score: 0";
        SetRectTransform(scoreObj, 100, -50);
        
        // ComboText
        GameObject comboObj = new GameObject("ComboText");
        comboObj.transform.SetParent(canvas.transform);
        comboText = comboObj.AddComponent<Text>();
        comboText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        comboText.fontSize = 30;
        comboText.color = Color.yellow;
        comboText.text = "Combo: x0";
        SetRectTransform(comboObj, 100, -100);
        
        // WaveText
        GameObject waveObj = new GameObject("WaveText");
        waveObj.transform.SetParent(canvas.transform);
        waveText = waveObj.AddComponent<Text>();
        waveText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        waveText.fontSize = 30;
        waveText.color = Color.cyan;
        waveText.text = "Wave: 1";
        SetRectTransform(waveObj, 100, -150);
        
        // HitsText (счётчик попаданий по станции)
        GameObject hitsObj = new GameObject("HitsText");
        hitsObj.transform.SetParent(canvas.transform);
        hitsText = hitsObj.AddComponent<Text>();
        hitsText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        hitsText.fontSize = 30;
        hitsText.color = Color.red;
        hitsText.text = "Hits: 0/" + maxHits;
        SetRectTransform(hitsObj, 100, -200);
        
        // GameOverText (по центру)
        GameObject gameOverObj = new GameObject("GameOverText");
        gameOverObj.transform.SetParent(canvas.transform);
        Text gameOverText = gameOverObj.AddComponent<Text>();
        gameOverText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        gameOverText.fontSize = 60;
        gameOverText.color = Color.red;
        gameOverText.text = "GAME OVER";
        gameOverText.alignment = TextAnchor.MiddleCenter;
        gameOverText.gameObject.SetActive(false);
        
        RectTransform rectGO = gameOverObj.GetComponent<RectTransform>();
        rectGO.anchorMin = new Vector2(0.5f, 0.5f);
        rectGO.anchorMax = new Vector2(0.5f, 0.5f);
        rectGO.pivot = new Vector2(0.5f, 0.5f);
        rectGO.anchoredPosition = new Vector2(0, 0);
        rectGO.sizeDelta = new Vector2(400, 100);
        
        // Сохраняем GameOverText для доступа
        if (gameOverText != null) gameOverText.gameObject.SetActive(false);
        // Будем хранить в отдельной переменной, добавим поле в класс:
        Text goText = gameOverText;
        
        Debug.Log("UI создан!");
    }
    
    void SetRectTransform(GameObject obj, float x, float y)
    {
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0, 1);
        rect.anchorMax = new Vector2(0, 1);
        rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = new Vector2(x, y);
        rect.sizeDelta = new Vector2(250, 50);
    }
    
    public void AddScore(int basePoints)
    {
        if (isGameOver) return;
        
        int multiplier = 1 + (combo / 10);
        int pointsToAdd = basePoints * multiplier;
        score += pointsToAdd;
        combo++;
        asteroidsDestroyedInWave++;
        
        UpdateUI();
        
        Debug.Log($"Очки: {score}, Комбо: {combo}");
        
        if (asteroidsDestroyedInWave >= asteroidsPerWave)
        {
            NextWave();
        }
    }
    
    public void MissedShot()
    {
        if (isGameOver) return;
        
        combo = 0;
        UpdateUI();
        Debug.Log("Промах!");
    }
    
    public void AsteroidHitStation()
    {
        if (isGameOver) return;
        
        combo = 0;
        hitsCount++;
        UpdateUI();
        
        Debug.Log($"Астероид достиг станции! Попаданий: {hitsCount}/{maxHits}");
        
        if (hitsCount >= maxHits)
        {
            GameOver();
        }
    }
    
    void NextWave()
    {
        wave++;
        asteroidsDestroyedInWave = 0;
        asteroidsPerWave += 2;
        
        UpdateUI();
        
        Spawner spawner = FindFirstObjectByType<Spawner>();
        if (spawner != null)
        {
            spawner.IncreaseDifficulty();
        }
        
        Debug.Log($"ВОЛНА {wave}! Астероидов в волне: {asteroidsPerWave}");
    }
    
    void GameOver()
    {
        isGameOver = true;
        Time.timeScale = 0f;
        Debug.Log("GAME OVER! Станция уничтожена");
        
        // Показываем GameOver текст
        Text goText = FindObjectOfType<Canvas>()?.GetComponentInChildren<Text>();
        if (goText != null && goText.text == "GAME OVER")
        {
            goText.gameObject.SetActive(true);
        }
    }
    
    void UpdateUI()
    {
        if (scoreText != null) scoreText.text = "Score: " + score;
        if (comboText != null) comboText.text = "Combo: x" + combo;
        if (waveText != null) waveText.text = "Wave: " + wave;
        if (hitsText != null) hitsText.text = "Hits: " + hitsCount + "/" + maxHits;
    }
    
    public bool IsGameOver() { return isGameOver; }
}