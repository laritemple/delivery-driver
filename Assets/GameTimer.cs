using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameTimer : MonoBehaviour
{
    [Header("Configuração")]
    public float tempoInicial = 30f;
    public float tempoExtraPorEntrega = 15f;
    public int entregasNecessarias = 10;
    [Header("UI")]
    public Text textoTempo;
    public GameObject painelFinal;
    public Text textoFinal;
    public Text textoMedalha;

    float tempoAtual;
    int entregasRealizadas;
    bool jogoAtivo = true;

    void Start()
    {
        tempoAtual = tempoInicial;
        AtualizarUI();
        painelFinal.SetActive(false);
    }

    void Update()
    {
        if (!jogoAtivo) return;

        tempoAtual -= Time.deltaTime;
        AtualizarUI();

        if (tempoAtual <= 0f)
        {
            tempoAtual = 0f;
            jogoAtivo = false;
            FimDoJogo(false);
        }
    }

    void AtualizarUI()
    {
        textoTempo.text = "Tempo: " + Mathf.CeilToInt(tempoAtual).ToString() + "s";
    }

    public void PacoteEntregue()
    {
        if (!jogoAtivo) return;

        entregasRealizadas++;
        tempoAtual += tempoExtraPorEntrega;

        if (entregasRealizadas >= entregasNecessarias)
        {
            jogoAtivo = false;
            FimDoJogo(true);
        }
    }

    void FimDoJogo(bool sucesso)
    {
        Time.timeScale = 0f;
        painelFinal.SetActive(true);

        if (!sucesso)
        {
            textoFinal.text = "Você não conseguiu entregar todos os pacotes.";
            textoMedalha.text = "Medalha: Sem medalha";
            return;
        }

        textoFinal.text = "Missão completa!";
        int tempoFinal = Mathf.CeilToInt(tempoAtual);

        if (tempoFinal >= 30)
            textoMedalha.text = "Medalha: Ouro";
        else if (tempoFinal >= 15)
            textoMedalha.text = "Medalha: Prata";
        else
            textoMedalha.text = "Medalha: Bronze";
    }

    public void ReiniciarCena()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}