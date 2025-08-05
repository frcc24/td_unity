using UnityEngine;
using UnityEngine.UI;
using TMPro;
using TowerDefense.Core;
using TowerDefense.Game;
using TowerDefense.Data;

namespace TowerDefense.UI
{
    /// <summary>
    /// Gerenciador da interface do usuário
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [Header("HUD Principal")]
        [SerializeField] private TextMeshProUGUI textoVidas;
        [SerializeField] private TextMeshProUGUI textoMoedas;
        [SerializeField] private TextMeshProUGUI textoWave;
        [SerializeField] private TextMeshProUGUI textoPontuacao;
        [SerializeField] private Slider barraVidaBase;
        
        [Header("Controles de Jogo")]
        [SerializeField] private Button botaoPausar;
        [SerializeField] private Button botaoVelocidade1x;
        [SerializeField] private Button botaoVelocidade2x;
        [SerializeField] private Button botaoVelocidade3x;
        [SerializeField] private Button botaoProximaWave;
        
        [Header("Menu de Torres")]
        [SerializeField] private GameObject painelTorres;
        [SerializeField] private Button botaoTorreCanhao;
        [SerializeField] private Button botaoTorreFlecha;
        [SerializeField] private TextMeshProUGUI textoCustoTorreCanhao;
        [SerializeField] private TextMeshProUGUI textoCustoTorreFlecha;
        
        [Header("Painéis")]
        [SerializeField] private GameObject painelMenu;
        [SerializeField] private GameObject painelJogo;
        [SerializeField] private GameObject painelPausa;
        [SerializeField] private GameObject painelGameOver;
        [SerializeField] private GameObject painelVitoria;
        [SerializeField] private GameObject painelEstatisticas;
        
        [Header("Menu Principal")]
        [SerializeField] private Button botaoIniciarJogo;
        [SerializeField] private Button botaoEstatisticas;
        [SerializeField] private Button botaoSair;
        
        [Header("Pausa")]
        [SerializeField] private Button botaoRetomar;
        [SerializeField] private Button botaoReiniciar;
        [SerializeField] private Button botaoMenuPrincipal;
        
        [Header("Game Over")]
        [SerializeField] private TextMeshProUGUI textoPontuacaoFinal;
        [SerializeField] private TextMeshProUGUI textoMelhorPontuacao;
        [SerializeField] private Button botaoReiniciarGameOver;
        [SerializeField] private Button botaoMenuGameOver;
        
        [Header("Vitória")]
        [SerializeField] private TextMeshProUGUI textoPontuacaoVitoria;
        [SerializeField] private TextMeshProUGUI textoTempoVitoria;
        [SerializeField] private Button botaoProximaFase;
        [SerializeField] private Button botaoMenuVitoria;
        
        [Header("Informações da Torre")]
        [SerializeField] private GameObject painelInfoTorre;
        [SerializeField] private TextMeshProUGUI textoInfoTorre;
        [SerializeField] private Button botaoVenderTorre;
        [SerializeField] private Button botaoUpgradeTorre;
        
        [Header("Notificações")]
        [SerializeField] private GameObject painelNotificacao;
        [SerializeField] private TextMeshProUGUI textoNotificacao;
        [SerializeField] private float tempoNotificacao = 3f;

        // Referências
        private GameManager gameManager;
        private TowerPlacementController towerPlacement;
        
        // Variáveis de controle
        private bool painelTorresAberto = false;
        private Coroutine corotinaNotificacao;

        private void Awake()
        {
            gameManager = FindObjectOfType<GameManager>();
            towerPlacement = FindObjectOfType<TowerPlacementController>();
            
            ConfigurarBotoes();
        }

        private void Start()
        {
            if (gameManager != null)
            {
                InscreveEventos();
            }
            
            AtualizarUI();
        }

        private void Update()
        {
            AtualizarUITempoReal();
            ProcessarInputsUI();
        }

        /// <summary>
        /// Configura os botões da UI
        /// </summary>
        private void ConfigurarBotoes()
        {
            // Botões do menu principal
            if (botaoIniciarJogo != null)
                botaoIniciarJogo.onClick.AddListener(() => gameManager?.IniciarJogo());
            
            if (botaoEstatisticas != null)
                botaoEstatisticas.onClick.AddListener(MostrarEstatisticas);
            
            if (botaoSair != null)
                botaoSair.onClick.AddListener(SairJogo);

            // Botões de controle do jogo
            if (botaoPausar != null)
                botaoPausar.onClick.AddListener(AlternarPausa);
            
            if (botaoVelocidade1x != null)
                botaoVelocidade1x.onClick.AddListener(() => gameManager?.DefinirVelocidadeJogo(1f));
            
            if (botaoVelocidade2x != null)
                botaoVelocidade2x.onClick.AddListener(() => gameManager?.DefinirVelocidadeJogo(2f));
            
            if (botaoVelocidade3x != null)
                botaoVelocidade3x.onClick.AddListener(() => gameManager?.DefinirVelocidadeJogo(3f));

            // Botões de torres
            if (botaoTorreCanhao != null)
                botaoTorreCanhao.onClick.AddListener(() => SelecionarTorre(TipoTorre.Canhao));
            
            if (botaoTorreFlecha != null)
                botaoTorreFlecha.onClick.AddListener(() => SelecionarTorre(TipoTorre.Flecha));

            // Botões de pausa
            if (botaoRetomar != null)
                botaoRetomar.onClick.AddListener(() => gameManager?.RetomarJogo());
            
            if (botaoReiniciar != null)
                botaoReiniciar.onClick.AddListener(() => gameManager?.ReiniciarJogo());
            
            if (botaoMenuPrincipal != null)
                botaoMenuPrincipal.onClick.AddListener(() => gameManager?.VoltarAoMenu());

            // Botões de game over
            if (botaoReiniciarGameOver != null)
                botaoReiniciarGameOver.onClick.AddListener(() => gameManager?.ReiniciarJogo());
            
            if (botaoMenuGameOver != null)
                botaoMenuGameOver.onClick.AddListener(() => gameManager?.VoltarAoMenu());

            // Botões de vitória
            if (botaoMenuVitoria != null)
                botaoMenuVitoria.onClick.AddListener(() => gameManager?.VoltarAoMenu());

            // Botões de informações da torre
            if (botaoVenderTorre != null)
                botaoVenderTorre.onClick.AddListener(VenderTorreSelecionada);
            
            if (botaoUpgradeTorre != null)
                botaoUpgradeTorre.onClick.AddListener(UpgradeTorreSelecionada);
        }

        /// <summary>
        /// Inscreve nos eventos do GameManager
        /// </summary>
        private void InscreveEventos()
        {
            gameManager.OnVidasAlteradas += AtualizarVidas;
            gameManager.OnMoedasAlteradas += AtualizarMoedas;
            gameManager.OnEstadoAlterado += AtualizarEstado;
            gameManager.OnWaveAlterada += AtualizarWave;
            gameManager.OnGameOver += MostrarGameOver;
            gameManager.OnVitoria += MostrarVitoria;
        }

        /// <summary>
        /// Atualiza a UI principal
        /// </summary>
        private void AtualizarUI()
        {
            if (gameManager == null) return;

            AtualizarVidas(gameManager.Vidas);
            AtualizarMoedas(gameManager.Moedas);
            AtualizarWave(gameManager.WaveAtual);
            AtualizarEstado(gameManager.EstadoAtual);
        }

        /// <summary>
        /// Atualiza elementos da UI em tempo real
        /// </summary>
        private void AtualizarUITempoReal()
        {
            if (gameManager == null) return;

            // Atualiza pontuação
            if (textoPontuacao != null)
            {
                textoPontuacao.text = $"Pontos: {gameManager.PontuacaoTotal}";
            }

            // Atualiza botões de velocidade
            AtualizarBotoesVelocidade();
            
            // Atualiza disponibilidade das torres
            AtualizarDisponibilidadeTorres();
        }

        /// <summary>
        /// Processa inputs específicos da UI
        /// </summary>
        private void ProcessarInputsUI()
        {
            // Toggle do painel de torres
            if (Input.GetKeyDown(KeyCode.T))
            {
                AlternarPainelTorres();
            }

            // Seleção rápida de torres
            if (Input.GetKeyDown(KeyCode.Q))
            {
                SelecionarTorre(TipoTorre.Canhao);
            }
            else if (Input.GetKeyDown(KeyCode.W))
            {
                SelecionarTorre(TipoTorre.Flecha);
            }

            // Cancelar seleção
            if (Input.GetKeyDown(KeyCode.Escape) && towerPlacement != null)
            {
                towerPlacement.CancelarSelecao();
            }
        }

        /// <summary>
        /// Atualiza display de vidas
        /// </summary>
        private void AtualizarVidas(int vidas)
        {
            if (textoVidas != null)
            {
                textoVidas.text = $"Vidas: {vidas}";
                
                // Muda cor baseado na quantidade de vidas
                if (vidas <= 5)
                    textoVidas.color = Color.red;
                else if (vidas <= 10)
                    textoVidas.color = Color.yellow;
                else
                    textoVidas.color = Color.white;
            }

            if (barraVidaBase != null)
            {
                barraVidaBase.value = vidas / 20f; // Assumindo 20 vidas máximas
            }
        }

        /// <summary>
        /// Atualiza display de moedas
        /// </summary>
        private void AtualizarMoedas(int moedas)
        {
            if (textoMoedas != null)
            {
                textoMoedas.text = Utils.FormatarMoeda(moedas);
            }
        }

        /// <summary>
        /// Atualiza display da wave
        /// </summary>
        private void AtualizarWave(int wave)
        {
            if (textoWave != null)
            {
                textoWave.text = $"Wave: {wave}";
            }
        }

        /// <summary>
        /// Atualiza estado da UI baseado no estado do jogo
        /// </summary>
        private void AtualizarEstado(EstadoJogo estado)
        {
            // Esconde todos os painéis
            EsconderTodosPaineis();

            // Mostra painel apropriado
            switch (estado)
            {
                case EstadoJogo.Menu:
                    if (painelMenu != null) painelMenu.SetActive(true);
                    break;
                
                case EstadoJogo.Jogando:
                    if (painelJogo != null) painelJogo.SetActive(true);
                    break;
                
                case EstadoJogo.Pausado:
                    if (painelJogo != null) painelJogo.SetActive(true);
                    if (painelPausa != null) painelPausa.SetActive(true);
                    break;
                
                case EstadoJogo.GameOver:
                    MostrarGameOver();
                    break;
                
                case EstadoJogo.Vitoria:
                    MostrarVitoria();
                    break;
            }
        }

        /// <summary>
        /// Atualiza botões de velocidade
        /// </summary>
        private void AtualizarBotoesVelocidade()
        {
            if (gameManager == null) return;

            float velocidade = gameManager.VelocidadeJogo;
            
            // Atualiza visual dos botões baseado na velocidade atual
            if (botaoVelocidade1x != null)
            {
                botaoVelocidade1x.interactable = velocidade != 1f;
            }
            
            if (botaoVelocidade2x != null)
            {
                botaoVelocidade2x.interactable = velocidade != 2f;
            }
            
            if (botaoVelocidade3x != null)
            {
                botaoVelocidade3x.interactable = velocidade != 3f;
            }
        }

        /// <summary>
        /// Atualiza disponibilidade das torres baseado nas moedas
        /// </summary>
        private void AtualizarDisponibilidadeTorres()
        {
            if (gameManager == null || towerPlacement == null) return;

            // Atualiza botões de torres baseado no dinheiro disponível
            var configCanhao = towerPlacement.ObterConfigTorre(TipoTorre.Canhao);
            var configFlecha = towerPlacement.ObterConfigTorre(TipoTorre.Flecha);

            if (botaoTorreCanhao != null && configCanhao != null)
            {
                botaoTorreCanhao.interactable = gameManager.Moedas >= configCanhao.custo;
                if (textoCustoTorreCanhao != null)
                {
                    textoCustoTorreCanhao.text = Utils.FormatarMoeda(configCanhao.custo);
                }
            }

            if (botaoTorreFlecha != null && configFlecha != null)
            {
                botaoTorreFlecha.interactable = gameManager.Moedas >= configFlecha.custo;
                if (textoCustoTorreFlecha != null)
                {
                    textoCustoTorreFlecha.text = Utils.FormatarMoeda(configFlecha.custo);
                }
            }
        }

        /// <summary>
        /// Seleciona um tipo de torre
        /// </summary>
        private void SelecionarTorre(TipoTorre tipo)
        {
            if (towerPlacement != null)
            {
                towerPlacement.SelecionarTorre(tipo);
                MostrarNotificacao($"Torre {tipo} selecionada");
            }
        }

        /// <summary>
        /// Alterna pausa do jogo
        /// </summary>
        private void AlternarPausa()
        {
            if (gameManager == null) return;

            if (gameManager.JogoAtivo)
            {
                gameManager.PausarJogo();
            }
            else if (gameManager.JogoPausado)
            {
                gameManager.RetomarJogo();
            }
        }

        /// <summary>
        /// Alterna visibilidade do painel de torres
        /// </summary>
        private void AlternarPainelTorres()
        {
            painelTorresAberto = !painelTorresAberto;
            if (painelTorres != null)
            {
                painelTorres.SetActive(painelTorresAberto);
            }
        }

        /// <summary>
        /// Mostra tela de game over
        /// </summary>
        private void MostrarGameOver()
        {
            if (painelGameOver != null)
            {
                painelGameOver.SetActive(true);
                
                if (textoPontuacaoFinal != null)
                {
                    textoPontuacaoFinal.text = $"Pontuação: {gameManager.PontuacaoTotal}";
                }
                
                if (textoMelhorPontuacao != null)
                {
                    int melhorPontuacao = PlayerPrefs.GetInt("MelhorPontuacao", 0);
                    textoMelhorPontuacao.text = $"Melhor: {melhorPontuacao}";
                }
            }
        }

        /// <summary>
        /// Mostra tela de vitória
        /// </summary>
        private void MostrarVitoria()
        {
            if (painelVitoria != null)
            {
                painelVitoria.SetActive(true);
                
                if (textoPontuacaoVitoria != null)
                {
                    textoPontuacaoVitoria.text = $"Pontuação: {gameManager.PontuacaoTotal}";
                }
                
                if (textoTempoVitoria != null)
                {
                    textoTempoVitoria.text = $"Tempo: {Utils.FormatarTempo(gameManager.TempoJogo)}";
                }
            }
        }

        /// <summary>
        /// Mostra estatísticas do jogo
        /// </summary>
        private void MostrarEstatisticas()
        {
            if (painelEstatisticas != null)
            {
                painelEstatisticas.SetActive(true);
                // Implementar exibição de estatísticas
            }
        }

        /// <summary>
        /// Vende a torre selecionada
        /// </summary>
        private void VenderTorreSelecionada()
        {
            if (towerPlacement != null)
            {
                towerPlacement.VenderTorreSelecionada();
            }
        }

        /// <summary>
        /// Faz upgrade da torre selecionada
        /// </summary>
        private void UpgradeTorreSelecionada()
        {
            if (towerPlacement != null)
            {
                towerPlacement.UpgradeTorreSelecionada();
            }
        }

        /// <summary>
        /// Mostra uma notificação temporária
        /// </summary>
        public void MostrarNotificacao(string mensagem)
        {
            if (painelNotificacao != null && textoNotificacao != null)
            {
                textoNotificacao.text = mensagem;
                painelNotificacao.SetActive(true);
                
                if (corotinaNotificacao != null)
                {
                    StopCoroutine(corotinaNotificacao);
                }
                
                corotinaNotificacao = StartCoroutine(EsconderNotificacaoAposDelay());
            }
        }

        /// <summary>
        /// Esconde notificação após delay
        /// </summary>
        private System.Collections.IEnumerator EsconderNotificacaoAposDelay()
        {
            yield return new WaitForSeconds(tempoNotificacao);
            
            if (painelNotificacao != null)
            {
                painelNotificacao.SetActive(false);
            }
        }

        /// <summary>
        /// Esconde todos os painéis
        /// </summary>
        private void EsconderTodosPaineis()
        {
            if (painelMenu != null) painelMenu.SetActive(false);
            if (painelJogo != null) painelJogo.SetActive(false);
            if (painelPausa != null) painelPausa.SetActive(false);
            if (painelGameOver != null) painelGameOver.SetActive(false);
            if (painelVitoria != null) painelVitoria.SetActive(false);
            if (painelEstatisticas != null) painelEstatisticas.SetActive(false);
        }

        /// <summary>
        /// Sai do jogo
        /// </summary>
        private void SairJogo()
        {
            #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
            #else
                Application.Quit();
            #endif
        }

        private void OnDestroy()
        {
            // Desinscreve dos eventos
            if (gameManager != null)
            {
                gameManager.OnVidasAlteradas -= AtualizarVidas;
                gameManager.OnMoedasAlteradas -= AtualizarMoedas;
                gameManager.OnEstadoAlterado -= AtualizarEstado;
                gameManager.OnWaveAlterada -= AtualizarWave;
                gameManager.OnGameOver -= MostrarGameOver;
                gameManager.OnVitoria -= MostrarVitoria;
            }
        }
    }
}

