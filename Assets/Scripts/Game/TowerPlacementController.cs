using UnityEngine;
using System.Collections.Generic;
using TowerDefense.Core;
using TowerDefense.Data;
using TowerDefense.Torres;

namespace TowerDefense.Game
{
    /// <summary>
    /// Controlador para colocação e gerenciamento de torres
    /// </summary>
    public class TowerPlacementController : MonoBehaviour
    {
        [Header("Configurações")]
        [SerializeField] private LayerMask layerTerrenoValido = 1 << 7; // Layer do terreno
        [SerializeField] private LayerMask layerObstaculos = 1 << 8; // Layer de obstáculos
        [SerializeField] private float raioVerificacao = 0.5f;
        [SerializeField] private bool mostrarPreview = true;
        [SerializeField] private bool mostrarAlcance = true;
        
        [Header("Configurações de Torres")]
        [SerializeField] private List<TorreConfig> configsTorres = new List<TorreConfig>();
        
        [Header("Visual")]
        [SerializeField] private Material materialPreviewValido;
        [SerializeField] private Material materialPreviewInvalido;
        [SerializeField] private GameObject prefabIndicadorAlcance;
        [SerializeField] private Color corAlcanceValido = Color.green;
        [SerializeField] private Color corAlcanceInvalido = Color.red;
        
        [Header("Audio")]
        [SerializeField] private AudioClip somColocarTorre;
        [SerializeField] private AudioClip somVenderTorre;
        [SerializeField] private AudioClip somUpgrade;
        [SerializeField] private AudioClip somErro;

        // Eventos
        public System.Action<TorreBase> OnTorreColocada;
        public System.Action<TorreBase> OnTorreVendida;
        public System.Action<TorreBase> OnTorreSelecionada;
        public System.Action OnSelecaoCancelada;

        // Propriedades públicas
        public bool EstaColocandoTorre => torreAtualConfig != null;
        public TorreBase TorreSelecionada => torreSelecionada;
        public TipoTorre? TipoSelecionado => torreAtualConfig?.tipoTorre;

        // Variáveis de controle
        private TorreConfig torreAtualConfig;
        private GameObject previewTorre;
        private GameObject indicadorAlcance;
        private TorreBase torreSelecionada;
        private Camera cameraPrincipal;
        private AudioSource audioSource;
        
        // Lista de torres colocadas
        private List<TorreBase> torresColocadas = new List<TorreBase>();

        private void Awake()
        {
            cameraPrincipal = Camera.main;
            audioSource = GetComponent<AudioSource>();
            
            if (audioSource == null)
                audioSource = gameObject.AddComponent<AudioSource>();
        }

        private void Start()
        {
            ValidarConfiguracao();
        }

        private void Update()
        {
            if (EstaColocandoTorre)
            {
                AtualizarPreviewTorre();
                ProcessarInputColocacao();
            }
            else
            {
                ProcessarInputSelecao();
            }
        }

        /// <summary>
        /// Seleciona um tipo de torre para colocação
        /// </summary>
        public void SelecionarTorre(TipoTorre tipo)
        {
            TorreConfig config = ObterConfigTorre(tipo);
            if (config == null)
            {
                Debug.LogError($"Configuração não encontrada para torre tipo {tipo}");
                ReproducirSom(somErro);
                return;
            }

            // Verifica se o jogador tem moedas suficientes
            if (GameManager.Instance != null && GameManager.Instance.Moedas < config.custo)
            {
                Debug.Log($"Moedas insuficientes para torre {tipo}. Necessário: {config.custo}, Disponível: {GameManager.Instance.Moedas}");
                ReproducirSom(somErro);
                return;
            }

            torreAtualConfig = config;
            CriarPreviewTorre();
            DeselecionarTorre();
        }

        /// <summary>
        /// Cancela a seleção atual
        /// </summary>
        public void CancelarSelecao()
        {
            if (EstaColocandoTorre)
            {
                DestruirPreview();
                torreAtualConfig = null;
            }
            
            DeselecionarTorre();
            OnSelecaoCancelada?.Invoke();
        }

        /// <summary>
        /// Tenta colocar uma torre na posição especificada
        /// </summary>
        public bool TentarColocarTorre(Vector3 posicao)
        {
            if (!EstaColocandoTorre) return false;

            if (PosicaoValidaParaTorre(posicao))
            {
                ColocarTorre(posicao);
                return true;
            }
            else
            {
                ReproducirSom(somErro);
                return false;
            }
        }

        /// <summary>
        /// Coloca uma torre na posição especificada
        /// </summary>
        private void ColocarTorre(Vector3 posicao)
        {
            if (torreAtualConfig == null || torreAtualConfig.prefabTorre == null) return;

            // Instancia a torre
            GameObject torrePrefab = Instantiate(torreAtualConfig.prefabTorre, posicao, Quaternion.identity);
            TorreBase torreScript = torrePrefab.GetComponent<TorreBase>();

            if (torreScript != null)
            {
                // Adiciona à lista de torres
                torresColocadas.Add(torreScript);
                
                // Notifica o GameManager
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.RegistrarTorreColocada(torreAtualConfig.custo);
                }

                // Reproduz som e efeitos
                ReproducirSom(somColocarTorre);
                CriarEfeitoColocacao(posicao);

                // Eventos
                OnTorreColocada?.Invoke(torreScript);
            }

            // Limpa seleção
            DestruirPreview();
            torreAtualConfig = null;
        }

        /// <summary>
        /// Seleciona uma torre existente
        /// </summary>
        public void SelecionarTorreExistente(TorreBase torre)
        {
            if (torre == null) return;

            DeselecionarTorre();
            torreSelecionada = torre;
            
            // Mostra indicador de seleção
            MostrarIndicadorSelecao(torre);
            
            OnTorreSelecionada?.Invoke(torre);
        }

        /// <summary>
        /// Deseleciona a torre atual
        /// </summary>
        public void DeselecionarTorre()
        {
            if (torreSelecionada != null)
            {
                EsconderIndicadorSelecao();
                torreSelecionada = null;
            }
        }

        /// <summary>
        /// Vende a torre selecionada
        /// </summary>
        public bool VenderTorreSelecionada()
        {
            if (torreSelecionada == null) return false;

            TorreConfig config = torreSelecionada.Config;
            if (config == null) return false;

            // Adiciona moedas de volta
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AdicionarMoedas(config.valorVenda);
            }

            // Remove da lista
            torresColocadas.Remove(torreSelecionada);

            // Efeitos
            ReproducirSom(somVenderTorre);
            CriarEfeitoVenda(torreSelecionada.transform.position);

            // Eventos
            OnTorreVendida?.Invoke(torreSelecionada);

            // Destrói a torre
            Destroy(torreSelecionada.gameObject);
            torreSelecionada = null;

            return true;
        }

        /// <summary>
        /// Faz upgrade da torre selecionada
        /// </summary>
        public bool UpgradeTorreSelecionada()
        {
            if (torreSelecionada == null) return false;

            // Implementação básica de upgrade
            int custoUpgrade = CalcularCustoUpgrade(torreSelecionada);
            
            if (GameManager.Instance != null && GameManager.Instance.Moedas >= custoUpgrade)
            {
                GameManager.Instance.RemoverMoedas(custoUpgrade);
                AplicarUpgrade(torreSelecionada);
                
                ReproducirSom(somUpgrade);
                CriarEfeitoUpgrade(torreSelecionada.transform.position);
                
                return true;
            }
            else
            {
                ReproducirSom(somErro);
                return false;
            }
        }

        /// <summary>
        /// Atualiza o preview da torre
        /// </summary>
        private void AtualizarPreviewTorre()
        {
            if (previewTorre == null || cameraPrincipal == null) return;

            Vector3 posicaoMouse = Input.mousePosition;
            Vector3 posicaoMundo = cameraPrincipal.ScreenToWorldPoint(new Vector3(posicaoMouse.x, posicaoMouse.y, cameraPrincipal.nearClipPlane));
            posicaoMundo.z = 0f;

            previewTorre.transform.position = posicaoMundo;

            // Atualiza visual baseado na validade da posição
            bool posicaoValida = PosicaoValidaParaTorre(posicaoMundo);
            AtualizarVisualPreview(posicaoValida);
            AtualizarIndicadorAlcance(posicaoMundo, posicaoValida);
        }

        /// <summary>
        /// Processa input para colocação de torres
        /// </summary>
        private void ProcessarInputColocacao()
        {
            if (Input.GetMouseButtonDown(0))
            {
                Vector3 posicaoMouse = Input.mousePosition;
                Vector3 posicaoMundo = cameraPrincipal.ScreenToWorldPoint(new Vector3(posicaoMouse.x, posicaoMouse.y, cameraPrincipal.nearClipPlane));
                posicaoMundo.z = 0f;

                TentarColocarTorre(posicaoMundo);
            }

            if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape))
            {
                CancelarSelecao();
            }
        }

        /// <summary>
        /// Processa input para seleção de torres
        /// </summary>
        private void ProcessarInputSelecao()
        {
            if (Input.GetMouseButtonDown(0))
            {
                Vector3 posicaoMouse = Input.mousePosition;
                Vector3 posicaoMundo = cameraPrincipal.ScreenToWorldPoint(new Vector3(posicaoMouse.x, posicaoMouse.y, cameraPrincipal.nearClipPlane));
                posicaoMundo.z = 0f;

                // Tenta selecionar torre na posição
                TorreBase torre = EncontrarTorreNaPosicao(posicaoMundo);
                if (torre != null)
                {
                    SelecionarTorreExistente(torre);
                }
                else
                {
                    DeselecionarTorre();
                }
            }
        }

        /// <summary>
        /// Verifica se a posição é válida para colocar uma torre
        /// </summary>
        private bool PosicaoValidaParaTorre(Vector3 posicao)
        {
            // Verifica se está em terreno válido
            Collider2D terreno = Physics2D.OverlapCircle(posicao, raioVerificacao, layerTerrenoValido);
            if (terreno == null) return false;

            // Verifica se não há obstáculos
            Collider2D obstaculo = Physics2D.OverlapCircle(posicao, raioVerificacao, layerObstaculos);
            if (obstaculo != null) return false;

            // Verifica se não há outras torres
            foreach (TorreBase torre in torresColocadas)
            {
                if (torre != null && Vector3.Distance(torre.transform.position, posicao) < raioVerificacao * 2f)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Encontra uma torre na posição especificada
        /// </summary>
        private TorreBase EncontrarTorreNaPosicao(Vector3 posicao)
        {
            foreach (TorreBase torre in torresColocadas)
            {
                if (torre != null && Vector3.Distance(torre.transform.position, posicao) <= raioVerificacao)
                {
                    return torre;
                }
            }
            return null;
        }

        /// <summary>
        /// Cria o preview da torre
        /// </summary>
        private void CriarPreviewTorre()
        {
            if (torreAtualConfig == null || torreAtualConfig.prefabTorre == null) return;

            DestruirPreview();
            
            previewTorre = Instantiate(torreAtualConfig.prefabTorre);
            
            // Remove componentes desnecessários do preview
            TorreBase torreScript = previewTorre.GetComponent<TorreBase>();
            if (torreScript != null)
            {
                torreScript.enabled = false;
            }

            Collider2D col = previewTorre.GetComponent<Collider2D>();
            if (col != null)
            {
                col.enabled = false;
            }

            // Torna semi-transparente
            SpriteRenderer[] renderers = previewTorre.GetComponentsInChildren<SpriteRenderer>();
            foreach (SpriteRenderer renderer in renderers)
            {
                Color cor = renderer.color;
                cor.a = 0.7f;
                renderer.color = cor;
            }

            CriarIndicadorAlcance();
        }

        /// <summary>
        /// Destrói o preview atual
        /// </summary>
        private void DestruirPreview()
        {
            if (previewTorre != null)
            {
                Destroy(previewTorre);
                previewTorre = null;
            }

            if (indicadorAlcance != null)
            {
                Destroy(indicadorAlcance);
                indicadorAlcance = null;
            }
        }

        /// <summary>
        /// Atualiza visual do preview
        /// </summary>
        private void AtualizarVisualPreview(bool posicaoValida)
        {
            if (previewTorre == null) return;

            Material material = posicaoValida ? materialPreviewValido : materialPreviewInvalido;
            
            SpriteRenderer[] renderers = previewTorre.GetComponentsInChildren<SpriteRenderer>();
            foreach (SpriteRenderer renderer in renderers)
            {
                if (material != null)
                {
                    renderer.material = material;
                }
                
                Color cor = posicaoValida ? Color.green : Color.red;
                cor.a = 0.7f;
                renderer.color = cor;
            }
        }

        /// <summary>
        /// Cria indicador de alcance
        /// </summary>
        private void CriarIndicadorAlcance()
        {
            if (!mostrarAlcance || torreAtualConfig == null) return;

            if (prefabIndicadorAlcance != null)
            {
                indicadorAlcance = Instantiate(prefabIndicadorAlcance);
            }
            else
            {
                // Cria indicador simples
                indicadorAlcance = new GameObject("Indicador Alcance");
                LineRenderer lr = indicadorAlcance.AddComponent<LineRenderer>();
                lr.material = new Material(Shader.Find("Sprites/Default"));
                lr.startWidth = 0.05f;
                lr.endWidth = 0.05f;
                lr.useWorldSpace = false;
                
                // Cria círculo
                int segmentos = 64;
                lr.positionCount = segmentos + 1;
                
                for (int i = 0; i <= segmentos; i++)
                {
                    float angulo = i * 2f * Mathf.PI / segmentos;
                    float x = Mathf.Cos(angulo) * torreAtualConfig.alcance;
                    float y = Mathf.Sin(angulo) * torreAtualConfig.alcance;
                    lr.SetPosition(i, new Vector3(x, y, 0));
                }
            }
        }

        /// <summary>
        /// Atualiza indicador de alcance
        /// </summary>
        private void AtualizarIndicadorAlcance(Vector3 posicao, bool posicaoValida)
        {
            if (indicadorAlcance == null) return;

            indicadorAlcance.transform.position = posicao;
            
            LineRenderer lr = indicadorAlcance.GetComponent<LineRenderer>();
            if (lr != null)
            {
                lr.endColor = posicaoValida ? corAlcanceValido : corAlcanceInvalido;
            }
        }

        /// <summary>
        /// Mostra indicador de seleção
        /// </summary>
        private void MostrarIndicadorSelecao(TorreBase torre)
        {
            // Implementação de indicador visual de seleção
        }

        /// <summary>
        /// Esconde indicador de seleção
        /// </summary>
        private void EsconderIndicadorSelecao()
        {
            // Implementação para esconder indicador
        }

        /// <summary>
        /// Calcula custo de upgrade
        /// </summary>
        private int CalcularCustoUpgrade(TorreBase torre)
        {
            if (torre.Config == null) return 0;
            return torre.Config.custo / 2; // 50% do custo original
        }

        /// <summary>
        /// Aplica upgrade na torre
        /// </summary>
        private void AplicarUpgrade(TorreBase torre)
        {
            // Implementação básica de upgrade
            if (torre is TorreCanhao canhao)
            {
                canhao.AplicarUpgrade(1.5f, 1.2f);
            }
            else if (torre is TorreFlecha flecha)
            {
                flecha.AplicarUpgrade(1.3f, 1.4f, 1);
            }
        }

        /// <summary>
        /// Obtém configuração de torre por tipo
        /// </summary>
        public TorreConfig ObterConfigTorre(TipoTorre tipo)
        {
            return configsTorres.Find(config => config.tipoTorre == tipo);
        }

        /// <summary>
        /// Cria efeito de colocação
        /// </summary>
        private void CriarEfeitoColocacao(Vector3 posicao)
        {
            // Implementação de efeito visual
        }

        /// <summary>
        /// Cria efeito de venda
        /// </summary>
        private void CriarEfeitoVenda(Vector3 posicao)
        {
            // Implementação de efeito visual
        }

        /// <summary>
        /// Cria efeito de upgrade
        /// </summary>
        private void CriarEfeitoUpgrade(Vector3 posicao)
        {
            // Implementação de efeito visual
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
        /// Valida configuração
        /// </summary>
        private void ValidarConfiguracao()
        {
            if (configsTorres.Count == 0)
            {
                Debug.LogWarning("Nenhuma configuração de torre definida");
            }

            foreach (var config in configsTorres)
            {
                if (config != null && !config.ConfiguracaoValida())
                {
                    Debug.LogError($"Configuração inválida para torre {config.name}");
                }
            }
        }

        /// <summary>
        /// Obtém informações do controlador
        /// </summary>
        public string ObterInformacoes()
        {
            return $"Tower Placement Controller\n" +
                   $"Torres Colocadas: {torresColocadas.Count}\n" +
                   $"Colocando Torre: {(EstaColocandoTorre ? "Sim" : "Não")}\n" +
                   $"Torre Selecionada: {(torreSelecionada != null ? torreSelecionada.name : "Nenhuma")}\n" +
                   $"Tipo Selecionado: {(TipoSelecionado?.ToString() ?? "Nenhum")}";
        }

        private void OnDrawGizmosSelected()
        {
            // Desenha raio de verificação
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, raioVerificacao);

            // Desenha torres colocadas
            Gizmos.color = Color.blue;
            foreach (TorreBase torre in torresColocadas)
            {
                if (torre != null)
                {
                    Gizmos.DrawWireCube(torre.transform.position, Vector3.one * 0.5f);
                }
            }

            // Destaca torre selecionada
            if (torreSelecionada != null)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawWireCube(torreSelecionada.transform.position, Vector3.one * 0.7f);
            }
        }
    }
}

