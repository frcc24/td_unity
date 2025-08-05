using UnityEngine;
using UnityEngine.SceneManagement;
using TowerDefense.Core;
using TowerDefense.Data;
using TowerDefense.UI;

namespace TowerDefense.Game
{
    /// <summary>
    /// Gerenciador principal do jogo - controla estado, recursos e fluxo do jogo
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        [Header("Configurações Iniciais")]
        [SerializeField] private int vidasIniciais = 20;
        [SerializeField] private int moedasIniciais = 100;
        [SerializeField] private EstadoJogo estadoInicial = EstadoJogo.Menu;
        
        [Header("Configurações de Jogo")]
        [SerializeField] private bool pausarQuandoPerderFoco = true;
        [SerializeField] private bool salvarProgresso = true;
        [SerializeField] private float velocidadeJogo = 1f;
        
        [Header("Referências")]
        [SerializeField] private SpawnerInimigos spawner;
        [SerializeField] private UIManager uiManager;
        [SerializeField] private TowerPlacementController towerPlacement;
        
        [Header("Audio")]
        [SerializeField] private AudioClip musicaMenu;
        [SerializeField] private AudioClip musicaJogo;
        [SerializeField] private AudioClip somVitoria;
        [SerializeField] private AudioClip somDerrota;
        [SerializeField] private AudioClip somPerderVida;

        // Singleton
        public static GameManager Instance { get; private set; }

        // Eventos
        public System.Action<int> OnVidasAlteradas;
        public System.Action<int> OnMoedasAlteradas;
        public System.Action<EstadoJogo> OnEstadoAlterado;
        public System.Action<int> OnWaveAlterada;
        public System.Action OnJogoIniciado;
        public System.Action OnJogoPausado;
        public System.Action OnJogoRetomado;
        public System.Action OnGameOver;
        public System.Action OnVitoria;

        // Propriedades públicas
        public int Vidas { get; private set; }
        public int Moedas { get; private set; }
        public EstadoJogo EstadoAtual { get; private set; }
        public int WaveAtual => spawner != null ? spawner.WaveAtual : 0;
        public bool JogoPausado => EstadoAtual == EstadoJogo.Pausado;
        public bool JogoAtivo => EstadoAtual == EstadoJogo.Jogando;
        public float VelocidadeJogo => velocidadeJogo;

        // Estatísticas do jogo
        public int InimigosDerrotados { get; private set; }
        public int TorresColocadas { get; private set; }
        public int TotalDanoCausado { get; private set; }
        public float TempoJogo { get; private set; }
        public int PontuacaoTotal { get; private set; }

        // Componentes
        private AudioSource audioSource;

        private void Awake()
        {
            // Implementa Singleton
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InicializarGameManager();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            InicializarJogo();
        }

        private void Update()
        {
            if (JogoAtivo)
            {
                TempoJogo += Time.deltaTime;
                VerificarCondicoesVitoria();
            }

            ProcessarInputs();
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (pausarQuandoPerderFoco && JogoAtivo && !hasFocus)
            {
                PausarJogo();
            }
        }

        /// <summary>
        /// Inicializa o GameManager
        /// </summary>
        private void InicializarGameManager()
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
                audioSource = gameObject.AddComponent<AudioSource>();

            // Configura Time Scale
            Time.timeScale = 1f;
            
            // Carrega configurações salvas
            if (salvarProgresso)
            {
                CarregarProgresso();
            }
        }

        /// <summary>
        /// Inicializa o jogo
        /// </summary>
        private void InicializarJogo()
        {
            // Define valores iniciais
            Vidas = vidasIniciais;
            Moedas = moedasIniciais;
            InimigosDerrotados = 0;
            TorresColocadas = 0;
            TotalDanoCausado = 0;
            TempoJogo = 0f;
            PontuacaoTotal = 0;

            // Define estado inicial
            AlterarEstado(estadoInicial);

            // Configura eventos do spawner
            if (spawner != null)
            {
                spawner.OnWaveIniciada += OnWaveIniciada;
                spawner.OnWaveCompletada += OnWaveCompletada;
                spawner.OnInimigoSpawnado += OnInimigoSpawnado;
                spawner.OnTodasWavesCompletadas += OnTodasWavesCompletadas;
            }

            // Notifica UI
            OnVidasAlteradas?.Invoke(Vidas);
            OnMoedasAlteradas?.Invoke(Moedas);
        }

        /// <summary>
        /// Inicia o jogo
        /// </summary>
        public void IniciarJogo()
        {
            AlterarEstado(EstadoJogo.Jogando);
            
            if (spawner != null)
            {
                spawner.IniciarWaves();
            }

            ReproducirMusica(musicaJogo);
            OnJogoIniciado?.Invoke();
        }

        /// <summary>
        /// Pausa o jogo
        /// </summary>
        public void PausarJogo()
        {
            if (EstadoAtual == EstadoJogo.Jogando)
            {
                AlterarEstado(EstadoJogo.Pausado);
                Time.timeScale = 0f;
                
                if (spawner != null)
                {
                    spawner.DefinirPausado(true);
                }

                OnJogoPausado?.Invoke();
            }
        }

        /// <summary>
        /// Retoma o jogo
        /// </summary>
        public void RetomarJogo()
        {
            if (EstadoAtual == EstadoJogo.Pausado)
            {
                AlterarEstado(EstadoJogo.Jogando);
                Time.timeScale = velocidadeJogo;
                
                if (spawner != null)
                {
                    spawner.DefinirPausado(false);
                }

                OnJogoRetomado?.Invoke();
            }
        }

        /// <summary>
        /// Termina o jogo (Game Over)
        /// </summary>
        public void TerminarJogo()
        {
            AlterarEstado(EstadoJogo.GameOver);
            Time.timeScale = 0f;
            
            if (spawner != null)
            {
                spawner.PararWaveAtual();
            }

            ReproducirSom(somDerrota);
            CalcularPontuacaoFinal();
            
            if (salvarProgresso)
            {
                SalvarProgresso();
            }

            OnGameOver?.Invoke();
        }

        /// <summary>
        /// Jogo completado com sucesso
        /// </summary>
        public void JogoCompletado()
        {
            AlterarEstado(EstadoJogo.Vitoria);
            
            ReproducirSom(somVitoria);
            CalcularPontuacaoFinal();
            
            // Bonus por completar o jogo
            AdicionarMoedas(1000);
            
            if (salvarProgresso)
            {
                SalvarProgresso();
            }

            OnVitoria?.Invoke();
        }

        /// <summary>
        /// Reinicia o jogo
        /// </summary>
        public void ReiniciarJogo()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        /// <summary>
        /// Volta ao menu principal
        /// </summary>
        public void VoltarAoMenu()
        {
            Time.timeScale = 1f;
            AlterarEstado(EstadoJogo.Menu);
            ReproducirMusica(musicaMenu);
        }

        /// <summary>
        /// Adiciona moedas ao jogador
        /// </summary>
        public void AdicionarMoedas(int quantidade)
        {
            Moedas += quantidade;
            OnMoedasAlteradas?.Invoke(Moedas);
        }

        /// <summary>
        /// Remove moedas do jogador
        /// </summary>
        public bool RemoverMoedas(int quantidade)
        {
            if (Moedas >= quantidade)
            {
                Moedas -= quantidade;
                OnMoedasAlteradas?.Invoke(Moedas);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Remove vidas do jogador
        /// </summary>
        public void PerderVida(int quantidade = 1)
        {
            Vidas -= quantidade;
            Vidas = Mathf.Max(0, Vidas);
            
            ReproducirSom(somPerderVida);
            OnVidasAlteradas?.Invoke(Vidas);

            if (Vidas <= 0)
            {
                TerminarJogo();
            }
        }

        /// <summary>
        /// Adiciona vidas ao jogador
        /// </summary>
        public void AdicionarVida(int quantidade = 1)
        {
            Vidas += quantidade;
            OnVidasAlteradas?.Invoke(Vidas);
        }

        /// <summary>
        /// Registra que um inimigo foi derrotado
        /// </summary>
        public void RegistrarInimigoDerrota(int recompensa, int dano)
        {
            InimigosDerrotados++;
            TotalDanoCausado += dano;
            AdicionarMoedas(recompensa);
            
            // Calcula pontuação
            int pontos = recompensa * 10 + dano;
            PontuacaoTotal += pontos;
        }

        /// <summary>
        /// Registra que uma torre foi colocada
        /// </summary>
        public void RegistrarTorreColocada(int custo)
        {
            TorresColocadas++;
            RemoverMoedas(custo);
        }

        /// <summary>
        /// Define a velocidade do jogo
        /// </summary>
        public void DefinirVelocidadeJogo(float novaVelocidade)
        {
            velocidadeJogo = Mathf.Clamp(novaVelocidade, 0.1f, 3f);
            
            if (JogoAtivo)
            {
                Time.timeScale = velocidadeJogo;
            }
        }

        /// <summary>
        /// Altera o estado do jogo
        /// </summary>
        private void AlterarEstado(EstadoJogo novoEstado)
        {
            EstadoAtual = novoEstado;
            OnEstadoAlterado?.Invoke(novoEstado);
        }

        /// <summary>
        /// Processa inputs do jogador
        /// </summary>
        private void ProcessarInputs()
        {
            // ESC para pausar/retomar
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (JogoAtivo)
                {
                    PausarJogo();
                }
                else if (JogoPausado)
                {
                    RetomarJogo();
                }
            }

            // Teclas de velocidade
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                DefinirVelocidadeJogo(1f);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                DefinirVelocidadeJogo(2f);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                DefinirVelocidadeJogo(3f);
            }
        }

        /// <summary>
        /// Verifica condições de vitória
        /// </summary>
        private void VerificarCondicoesVitoria()
        {
            if (spawner != null && spawner.WavesCompletadas && Vidas > 0)
            {
                JogoCompletado();
            }
        }

        /// <summary>
        /// Calcula pontuação final
        /// </summary>
        private void CalcularPontuacaoFinal()
        {
            // Bonus por vidas restantes
            PontuacaoTotal += Vidas * 100;
            
            // Bonus por moedas restantes
            PontuacaoTotal += Moedas * 5;
            
            // Bonus por tempo (menos tempo = mais pontos)
            int bonusTempo = Mathf.Max(0, 3600 - Mathf.RoundToInt(TempoJogo)) * 2;
            PontuacaoTotal += bonusTempo;
        }

        /// <summary>
        /// Reproduz música
        /// </summary>
        private void ReproducirMusica(AudioClip musica)
        {
            if (audioSource != null && musica != null)
            {
                audioSource.clip = musica;
                audioSource.loop = true;
                audioSource.Play();
            }
        }

        /// <summary>
        /// Reproduz som
        /// </summary>
        private void ReproducirSom(AudioClip som)
        {
            if (audioSource != null && som != null)
            {
                audioSource.PlayOneShot(som);
            }
        }

        /// <summary>
        /// Salva o progresso do jogo
        /// </summary>
        private void SalvarProgresso()
        {
            PlayerPrefs.SetInt("MelhorPontuacao", Mathf.Max(PlayerPrefs.GetInt("MelhorPontuacao", 0), PontuacaoTotal));
            PlayerPrefs.SetInt("TotalInimigosDerrotados", PlayerPrefs.GetInt("TotalInimigosDerrotados", 0) + InimigosDerrotados);
            PlayerPrefs.SetInt("TotalTorresColocadas", PlayerPrefs.GetInt("TotalTorresColocadas", 0) + TorresColocadas);
            PlayerPrefs.Save();
        }

        /// <summary>
        /// Carrega o progresso salvo
        /// </summary>
        private void CarregarProgresso()
        {
            // Implementação de carregamento de progresso
        }

        // Callbacks do Spawner
        private void OnWaveIniciada(WaveConfig wave)
        {
            OnWaveAlterada?.Invoke(wave.numeroWave);
        }

        private void OnWaveCompletada(WaveConfig wave)
        {
            // Lógica adicional quando wave é completada
        }

        private void OnInimigoSpawnado(GameObject inimigo)
        {
            // Lógica adicional quando inimigo é spawnado
        }

        private void OnTodasWavesCompletadas()
        {
            JogoCompletado();
        }

        /// <summary>
        /// Obtém estatísticas do jogo
        /// </summary>
        public string ObterEstatisticas()
        {
            return $"Estatísticas do Jogo\n" +
                   $"Vidas: {Vidas}\n" +
                   $"Moedas: {Moedas}\n" +
                   $"Wave: {WaveAtual}\n" +
                   $"Inimigos Derrotados: {InimigosDerrotados}\n" +
                   $"Torres Colocadas: {TorresColocadas}\n" +
                   $"Dano Total: {TotalDanoCausado}\n" +
                   $"Tempo: {Utils.FormatarTempo(TempoJogo)}\n" +
                   $"Pontuação: {PontuacaoTotal}";
        }

        private void OnDestroy()
        {
            // Limpa eventos
            if (spawner != null)
            {
                spawner.OnWaveIniciada -= OnWaveIniciada;
                spawner.OnWaveCompletada -= OnWaveCompletada;
                spawner.OnInimigoSpawnado -= OnInimigoSpawnado;
                spawner.OnTodasWavesCompletadas -= OnTodasWavesCompletadas;
            }
        }
    }
}

