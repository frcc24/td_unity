using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TowerDefense.Core;
using TowerDefense.Data;
using TowerDefense.Inimigos;

namespace TowerDefense.Game
{
    /// <summary>
    /// Controlador responsável por spawnar inimigos em ondas
    /// </summary>
    public class SpawnerInimigos : MonoBehaviour
    {
        [Header("Configuração")]
        [SerializeField] private List<WaveConfig> ondas = new List<WaveConfig>();
        [SerializeField] private Transform pontoSpawn;
        [SerializeField] private List<Transform> caminho = new List<Transform>();
        
        [Header("Configurações de Spawn")]
        [SerializeField] private bool iniciarAutomaticamente = false;
        [SerializeField] private bool loopInfinito = false;
        [SerializeField] private float multiplicadorDificuldadeLoop = 1.2f;
        
        [Header("Debug")]
        [SerializeField] private bool mostrarDebugInfo = false;
        [SerializeField] private bool mostrarCaminho = true;

        // Eventos
        public System.Action<WaveConfig> OnWaveIniciada;
        public System.Action<WaveConfig> OnWaveCompletada;
        public System.Action<GameObject> OnInimigoSpawnado;
        public System.Action OnTodasWavesCompletadas;

        // Propriedades públicas
        public int WaveAtual => waveAtualIndex;
        public bool EstaSpawnando => estaSpawnando;
        public bool WavesCompletadas => waveAtualIndex >= ondas.Count && !loopInfinito;
        public int TotalWaves => ondas.Count;
        public WaveConfig WaveAtualConfig => waveAtualIndex < ondas.Count ? ondas[waveAtualIndex] : null;

        // Variáveis de controle
        private int waveAtualIndex = 0;
        private bool estaSpawnando = false;
        private bool pausado = false;
        private List<GameObject> inimigosAtivos = new List<GameObject>();
        private Coroutine corotinaWaveAtual;
        private int loopAtual = 0;

        // Componentes
        private AudioSource audioSource;

        private void Awake()
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
                audioSource = gameObject.AddComponent<AudioSource>();

            ValidarConfiguracao();
        }

        private void Start()
        {
            InicializarCaminho();
            
            if (iniciarAutomaticamente)
            {
                IniciarWaves();
            }
        }

        private void Update()
        {
            LimparInimigosInativos();
            
            if (mostrarDebugInfo)
            {
                AtualizarDebugInfo();
            }
        }

        /// <summary>
        /// Inicia o sistema de waves
        /// </summary>
        public void IniciarWaves()
        {
            if (estaSpawnando || ondas.Count == 0) return;

            waveAtualIndex = 0;
            loopAtual = 0;
            IniciarProximaWave();
        }

        /// <summary>
        /// Inicia a próxima wave
        /// </summary>
        public void IniciarProximaWave()
        {
            if (pausado) return;

            // Verifica se todas as waves foram completadas
            if (waveAtualIndex >= ondas.Count)
            {
                if (loopInfinito)
                {
                    // Reinicia com dificuldade aumentada
                    waveAtualIndex = 0;
                    loopAtual++;
                    
                    if (mostrarDebugInfo)
                    {
                        Debug.Log($"Iniciando loop {loopAtual + 1} com dificuldade {GetMultiplicadorDificuldadeAtual():F2}x");
                    }
                }
                else
                {
                    // Todas as waves completadas
                    OnTodasWavesCompletadas?.Invoke();
                    return;
                }
            }

            WaveConfig waveConfig = ondas[waveAtualIndex];
            if (waveConfig == null)
            {
                Debug.LogError($"WaveConfig nula no índice {waveAtualIndex}");
                return;
            }

            // Aplica multiplicadores de loop se necessário
            if (loopAtual > 0)
            {
                float multiplicador = GetMultiplicadorDificuldadeAtual();
                waveConfig = waveConfig.CriarCopiaComMultiplicadores(multiplicador, 1f, multiplicador);
            }

            corotinaWaveAtual = StartCoroutine(ExecutarWave(waveConfig));
        }

        /// <summary>
        /// Para a wave atual
        /// </summary>
        public void PararWaveAtual()
        {
            if (corotinaWaveAtual != null)
            {
                StopCoroutine(corotinaWaveAtual);
                corotinaWaveAtual = null;
            }
            
            estaSpawnando = false;
        }

        /// <summary>
        /// Pausa ou despausa o spawner
        /// </summary>
        public void DefinirPausado(bool pausar)
        {
            pausado = pausar;
            
            // Pausa todos os inimigos ativos
            foreach (GameObject inimigo in inimigosAtivos)
            {
                if (inimigo != null)
                {
                    InimigoBase inimigoScript = inimigo.GetComponent<InimigoBase>();
                    if (inimigoScript != null)
                    {
                        inimigoScript.DefinirPausado(pausar);
                    }
                }
            }
        }

        /// <summary>
        /// Executa uma wave completa
        /// </summary>
        private IEnumerator ExecutarWave(WaveConfig waveConfig)
        {
            estaSpawnando = true;
            OnWaveIniciada?.Invoke(waveConfig);
            
            // Reproduz som de início da wave
            if (audioSource != null && waveConfig.somInicioWave != null)
            {
                audioSource.PlayOneShot(waveConfig.somInicioWave);
            }
            
            // Tempo de preparação
            if (waveConfig.tempoPreparacao > 0)
            {
                yield return new WaitForSeconds(waveConfig.tempoPreparacao);
            }
            
            // Spawna todos os grupos de inimigos
            List<Coroutine> corrotinasSpawn = new List<Coroutine>();
            
            foreach (var inimigoWave in waveConfig.inimigos)
            {
                if (inimigoWave.inimigoConfig != null)
                {
                    Coroutine corrotina = StartCoroutine(SpawnarGrupoInimigos(inimigoWave));
                    corrotinasSpawn.Add(corrotina);
                }
            }
            
            // Spawna boss se aplicável
            if (waveConfig.ondaBoss && waveConfig.bossConfig != null)
            {
                yield return new WaitForSeconds(2f); // Delay antes do boss
                SpawnarInimigo(waveConfig.bossConfig, 1f, 1f, 1f);
            }
            
            // Aguarda todos os spawns terminarem
            foreach (Coroutine corrotina in corrotinasSpawn)
            {
                yield return corrotina;
            }
            
            // Aguarda todos os inimigos serem eliminados ou chegarem ao fim
            yield return new WaitUntil(() => TodosInimigosEliminados());
            
            // Wave completada
            OnWaveCompletada?.Invoke(waveConfig);
            estaSpawnando = false;
            waveAtualIndex++;
            
            // Concede bonus de completar wave
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AdicionarMoedas(waveConfig.bonusCompletarWave);
            }
            
            // Aguarda intervalo entre waves
            if (waveConfig.intervaloEntreOndas > 0 && waveAtualIndex < ondas.Count)
            {
                yield return new WaitForSeconds(waveConfig.intervaloEntreOndas);
            }
            
            // Inicia próxima wave automaticamente
            if (waveAtualIndex < ondas.Count || loopInfinito)
            {
                IniciarProximaWave();
            }
        }

        /// <summary>
        /// Spawna um grupo específico de inimigos
        /// </summary>
        private IEnumerator SpawnarGrupoInimigos(InimigoWave inimigoWave)
        {
            // Delay inicial do grupo
            if (inimigoWave.delaySpawn > 0)
            {
                yield return new WaitForSeconds(inimigoWave.delaySpawn);
            }
            
            // Spawna inimigos individuais
            for (int i = 0; i < inimigoWave.quantidade; i++)
            {
                if (pausado)
                {
                    yield return new WaitUntil(() => !pausado);
                }
                
                SpawnarInimigo(
                    inimigoWave.inimigoConfig,
                    inimigoWave.multiplicadorVida,
                    inimigoWave.multiplicadorVelocidade,
                    inimigoWave.multiplicadorRecompensa
                );
                
                // Intervalo entre spawns
                if (i < inimigoWave.quantidade - 1 && inimigoWave.intervaloSpawn > 0)
                {
                    yield return new WaitForSeconds(inimigoWave.intervaloSpawn);
                }
            }
        }

        /// <summary>
        /// Spawna um inimigo individual
        /// </summary>
        private void SpawnarInimigo(InimigoConfig config, float multVida, float multVelocidade, float multRecompensa)
        {
            if (config == null || config.prefabInimigo == null) return;
            
            Vector3 posicaoSpawn = pontoSpawn != null ? pontoSpawn.position : transform.position;
            GameObject inimigo = Instantiate(config.prefabInimigo, posicaoSpawn, Quaternion.identity);
            
            // Configura o inimigo
            InimigoBase inimigoScript = inimigo.GetComponent<InimigoBase>();
            if (inimigoScript != null)
            {
                // Define caminho
                inimigoScript.DefinirCaminho(caminho);
                
                // Aplica multiplicadores
                if (inimigoScript.Config != null)
                {
                    inimigoScript.Config.vidaMaxima *= multVida;
                    inimigoScript.Config.velocidade *= multVelocidade;
                    inimigoScript.Config.recompensa = Mathf.RoundToInt(inimigoScript.Config.recompensa * multRecompensa);
                }
            }
            
            // Adiciona à lista de inimigos ativos
            inimigosAtivos.Add(inimigo);
            OnInimigoSpawnado?.Invoke(inimigo);
            
            if (mostrarDebugInfo)
            {
                Debug.Log($"Inimigo spawnado: {config.nomeInimigo} (Vida: {config.vidaMaxima * multVida:F0})");
            }
        }

        /// <summary>
        /// Verifica se todos os inimigos foram eliminados
        /// </summary>
        private bool TodosInimigosEliminados()
        {
            LimparInimigosInativos();
            return inimigosAtivos.Count == 0;
        }

        /// <summary>
        /// Remove inimigos inativos da lista
        /// </summary>
        private void LimparInimigosInativos()
        {
            inimigosAtivos.RemoveAll(inimigo => inimigo == null);
        }

        /// <summary>
        /// Obtém o multiplicador de dificuldade atual baseado no loop
        /// </summary>
        private float GetMultiplicadorDificuldadeAtual()
        {
            return Mathf.Pow(multiplicadorDificuldadeLoop, loopAtual);
        }

        /// <summary>
        /// Inicializa o caminho dos inimigos
        /// </summary>
        private void InicializarCaminho()
        {
            if (caminho.Count == 0)
            {
                // Tenta encontrar caminho automaticamente
                GameObject caminhoObj = GameObject.FindGameObjectWithTag("Caminho");
                if (caminhoObj != null)
                {
                    caminho.Clear();
                    foreach (Transform child in caminhoObj.transform)
                    {
                        caminho.Add(child);
                    }
                }
            }
            
            if (pontoSpawn == null && caminho.Count > 0)
            {
                pontoSpawn = caminho[0];
            }
        }

        /// <summary>
        /// Valida a configuração do spawner
        /// </summary>
        private void ValidarConfiguracao()
        {
            if (ondas.Count == 0)
            {
                Debug.LogWarning($"Nenhuma onda configurada em {gameObject.name}");
            }
            
            foreach (var onda in ondas)
            {
                if (onda != null && !onda.ConfiguracaoValida())
                {
                    Debug.LogError($"Configuração inválida na onda {onda.name}");
                }
            }
        }

        /// <summary>
        /// Atualiza informações de debug
        /// </summary>
        private void AtualizarDebugInfo()
        {
            // Implementação de debug em tempo real
        }

        /// <summary>
        /// Adiciona uma onda à lista
        /// </summary>
        public void AdicionarWave(WaveConfig wave)
        {
            if (wave != null)
            {
                ondas.Add(wave);
            }
        }

        /// <summary>
        /// Remove uma onda da lista
        /// </summary>
        public bool RemoverWave(int indice)
        {
            if (indice >= 0 && indice < ondas.Count)
            {
                ondas.RemoveAt(indice);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Obtém informações do spawner
        /// </summary>
        public string ObterInformacoes()
        {
            return $"Spawner de Inimigos\n" +
                   $"Wave Atual: {waveAtualIndex + 1}/{ondas.Count}\n" +
                   $"Inimigos Ativos: {inimigosAtivos.Count}\n" +
                   $"Spawnando: {(estaSpawnando ? "Sim" : "Não")}\n" +
                   $"Pausado: {(pausado ? "Sim" : "Não")}\n" +
                   $"Loop: {loopAtual + 1}\n" +
                   $"Dificuldade: {GetMultiplicadorDificuldadeAtual():F2}x";
        }

        // Desenha informações de debug
        private void OnDrawGizmosSelected()
        {
            // Desenha ponto de spawn
            if (pontoSpawn != null)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawWireSphere(pontoSpawn.position, 0.5f);
                Gizmos.DrawIcon(pontoSpawn.position, "spawn_icon");
            }
            
            // Desenha caminho
            if (mostrarCaminho && caminho.Count > 1)
            {
                Gizmos.color = Color.blue;
                for (int i = 0; i < caminho.Count - 1; i++)
                {
                    if (caminho[i] != null && caminho[i + 1] != null)
                    {
                        Gizmos.DrawLine(caminho[i].position, caminho[i + 1].position);
                        Gizmos.DrawWireSphere(caminho[i].position, 0.2f);
                    }
                }
                
                // Último waypoint
                if (caminho[caminho.Count - 1] != null)
                {
                    Gizmos.color = Color.red;
                    Gizmos.DrawWireSphere(caminho[caminho.Count - 1].position, 0.3f);
                }
            }
            
            // Desenha inimigos ativos
            if (mostrarDebugInfo)
            {
                Gizmos.color = Color.yellow;
                foreach (GameObject inimigo in inimigosAtivos)
                {
                    if (inimigo != null)
                    {
                        Gizmos.DrawWireCube(inimigo.transform.position, Vector3.one * 0.3f);
                    }
                }
            }
        }
    }
}

