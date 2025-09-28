using UnityEngine;

public class Delivery : MonoBehaviour
{
    [SerializeField] Color32 hasPackageColor = new Color32(1, 1, 1, 1);
    [SerializeField] Color32 noPackageColor = new Color32(1, 0, 0, 1);
    [SerializeField] float destroyDelay = 0.5f;
    bool hasPackage;
    SpriteRenderer spriteRenderer;

    PackageCounterUI counter;
    PackageManager packageManager;
    GameTimer gameTimer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        counter = FindObjectOfType<PackageCounterUI>();
        packageManager = FindObjectOfType<PackageManager>();
        gameTimer = FindObjectOfType<GameTimer>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Só pega o pacote se for o mais próximo
        if (other.CompareTag("Package") && !hasPackage && other.gameObject == packageManager.currentTargetPackage)
        {
            Debug.Log("Package picked up");
            hasPackage = true;
            spriteRenderer.color = hasPackageColor;

            Destroy(other.gameObject, destroyDelay);
            packageManager.OnPackagePickedUp();
        }

        // Só entrega se for o cliente for o random escolhido
        if (other.CompareTag("Customer") && hasPackage && other.gameObject == packageManager.currentTargetCustomer)
        {
            Debug.Log("Package delivered!");
            hasPackage = false;
            spriteRenderer.color = noPackageColor;

            packageManager.OnPackageDelivered();

            if (counter != null)
            {
                counter.DecreasePackageCount();
            }

            // ✅ Avisa ao GameTimer que um pacote foi entregue
            if (gameTimer != null)
            {
                gameTimer.PacoteEntregue();
            }
        }
    }

}