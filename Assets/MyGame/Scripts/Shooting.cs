using UnityEngine;

public class Shooting : MonoBehaviour
{
    public float shootDistance = 200f;
    public GameObject explosionPrefab;
    public AudioClip explosionSound;
    
    // Переменные для тряски камеры
    private Vector3 originalCameraPos;
    private float shakeDuration = 0f;
    private float shakeIntensity = 0.1f;
    
    void Start()
    {
        originalCameraPos = transform.localPosition;
    }
    
    void Update()
    {
        // Тряска камеры
        if (shakeDuration > 0)
        {
            Vector3 shake = Random.insideUnitSphere * shakeIntensity;
            transform.localPosition = originalCameraPos + shake;
            shakeDuration -= Time.deltaTime;
        }
        else
        {
            transform.localPosition = originalCameraPos;
        }
        
        // Стрельба по ЛКМ
        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }
    
    void Shoot()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        
        if (Physics.Raycast(ray, out hit, shootDistance))
        {
            if (hit.collider.CompareTag("Asteroid"))
            {
                // Взрыв
                if (explosionPrefab != null)
                {
                    GameObject explosion = Instantiate(explosionPrefab, hit.point, Quaternion.identity);
                    Destroy(explosion, 1f);
                }
                
                // Звук
                if (explosionSound != null)
                {
                    AudioSource.PlayClipAtPoint(explosionSound, hit.point);
                }
                
                // Тряска камеры
                shakeDuration = 0.15f;
                
                // Уничтожаем астероид
                Destroy(hit.collider.gameObject);
                
                // ДОБАВЛЯЕМ ОЧКИ (это самая важная строка!)
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.AddScore(10);
                }
            }
        }
        else
        {
            // Промах — сбрасываем комбо
            if (GameManager.Instance != null)
            {
                GameManager.Instance.MissedShot();
            }
        }
    }
}