using UnityEngine;

public class PackageManager : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] GameObject babyCar; // Arraste o carro "Baby" aqui
    [SerializeField] LineRenderer lineRenderer; // Arraste o RouteLine aqui (com LineRenderer)
    [Header("Status de entrega")]
    public GameObject currentTargetPackage;
    public GameObject currentTargetCustomer;

    GameObject[] allPackages;
    GameObject[] allCustomers;

    bool playerHasPackage = false;

    void Start()
    {
        if (!babyCar)
        {
            Debug.LogError("Carro Baby não atribuído no PackageManager!");
            return;
        }

        if (!lineRenderer)
        {
            Debug.LogError("LineRenderer não atribuído no PackageManager!");
            return;
        }

        AtualizarPackageMaisProximo();
    }

    void Update()
    {
        AtualizarRotaVisual();

        if (!playerHasPackage && currentTargetPackage == null)
        {
            AtualizarPackageMaisProximo();
        }
    }

    void AtualizarPackageMaisProximo()
    {
        allPackages = GameObject.FindGameObjectsWithTag("Package");

        float menorDistancia = Mathf.Infinity;
        GameObject maisProximo = null;

        foreach (GameObject pacote in allPackages)
        {
            float distancia = Vector3.Distance(pacote.transform.position, babyCar.transform.position);
            if (distancia < menorDistancia)
            {
                menorDistancia = distancia;
                maisProximo = pacote;
            }
        }

        currentTargetPackage = maisProximo;
        DestacarObjeto(currentTargetPackage, true);
    }

    public void OnPackagePickedUp()
    {
        playerHasPackage = true;

        DestacarObjeto(currentTargetPackage, false);
        currentTargetPackage = null;

        allCustomers = GameObject.FindGameObjectsWithTag("Customer");
        int sorteado = Random.Range(0, allCustomers.Length);
        currentTargetCustomer = allCustomers[sorteado];

        DestacarObjeto(currentTargetCustomer, true);
    }

    public void OnPackageDelivered()
    {
        playerHasPackage = false;

        DestacarObjeto(currentTargetCustomer, false);
        currentTargetCustomer = null;
    }

    void DestacarObjeto(GameObject obj, bool destacar)
    {
        if (obj == null) return;

        SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = destacar ? Color.yellow : Color.white;
        }
    }

    void AtualizarRotaVisual()
    {
        if (lineRenderer == null || babyCar == null)
        {
            return;
        }

        Vector3 origem = babyCar.transform.position + Vector3.back; // Z = -1
        Vector3 destino = Vector3.zero;

        if (!playerHasPackage && currentTargetPackage != null)
        {
            destino = currentTargetPackage.transform.position + Vector3.back;
        }
        else if (playerHasPackage && currentTargetCustomer != null)
        {
            destino = currentTargetCustomer.transform.position + Vector3.back;
        }
        else
        {
            lineRenderer.positionCount = 0;
            return;
        }

        lineRenderer.positionCount = 2;
        lineRenderer.SetPosition(0, origem);
        lineRenderer.SetPosition(1, destino);
    }
}