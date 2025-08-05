using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TowerDefense.Core;
using TowerDefense.Data;
using TowerDefense.Game;

namespace TowerDefense.Inimigos
{
    /// <summary>
    /// Classe base para todos os inimigos do jogo
    /// </summary>
    public abstract class InimigoBase : MonoBehaviour, IDestrutivel
    {
        [Header("Configuração")]
        [SerializeField] protected InimigoConfig config;
        
        [Header("Caminho")]
        [SerializeField] protected List<Transform> waypoints;
        [SerializeField] protected int waypointAtual = 0;
        
        [Header("UI")]
        [SerializeField] protected Canvas canvasBarraVida;
        [SerializeField] protected Slider barraVida;
        [SerializeField] protected Image preenchimentoBarraVida;

        [Header("Debug")]
        [SerializeField] protected bool mostrarDebugInfo = false;
        [SerializeField] protected bool mostrarCaminho = true;

        // Propriedades públicas
        public float VidaAtual { get; protected set; }
        public float VidaMaxima => config != null ? config.vidaMaxima : 100f;
        public bool EstaVivo { get; protected set; } = true;
        public float Velocidade => config != null ? config.velocidade : 2f;
        public InimigoConfig Config => config;

        // Componentes
        protected Rigidbody2D rb;
        protected SpriteRenderer spriteRenderer;
        protected Animator animator;
        protected AudioSource audioSource;

        // Variáveis de controle
        protected bool chegouAoFim = false;
        protected bool pausado = false;
        protected Vector3 direcaoMovimento;

        protected virtual void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            animator = GetComponent<Animator>();
            audioSource = GetComponent<AudioSource>();

            if (audioSource == null)
                audioSource = gameObject.AddComponent<AudioSource>();

            InicializarBarraVida();
        }

        protected virtual void Start()
        {
            ValidarConfiguracao();
            InicializarInimigo();
            InicializarCaminho();
        }

        protected virtual void Update()
        {
            if (!EstaVivo || pausado || chegouAoFim) return;

            MoverNoCaminho();
            AtualizarAnimacao();
            AtualizarBarraVida();
        }

        /// <summary>
        /// Inicializa o inimigo com suas configurações
        /// </summary>
        protected virtual void InicializarInimigo()
        {
            if (config == null) return;

            VidaAtual = VidaMaxima;
            transform.localScale = Vector3.one * config.escala;

            if (spriteRenderer != null && config.sprite != null)
            {
                spriteRenderer.sprite = config.sprite;
            }

            if (config.material != null && spriteRenderer != null)
            {
                spriteRenderer.material = config.material;
            }

            // Configura física
            if (rb != null)
            {
                rb.gravityScale = 0f;
                rb.freezeRotation = !config.podeVoar; // Permite rotação se pode voar
            }
        }

        /// <summary>
        /// Inicializa o sistema de caminho
        /// </summary>
        protected virtual void InicializarCaminho()
        {
            if (waypoints == null || waypoints.Count == 0)
            {
                // Tenta encontrar waypoints automaticamente
                GameObject caminhoObj = GameObject.FindGameObjectWithTag("Caminho");
                if (caminhoObj != null)
                {
                    waypoints = new List<Transform>();
                    foreach (Transform child in caminhoObj.transform)
                    {
                        waypoints.Add(child);
                    }
                }
            }

            if (waypoints != null && waypoints.Count > 0)
            {
                transform.position = waypoints[0].position;
                waypointAtual = 0;
            }
        }

        /// <summary>
        /// Move o inimigo ao longo do caminho
        /// </summary>
        protected virtual void MoverNoCaminho()
        {
            if (waypoints == null || waypoints.Count == 0) return;

            if (waypointAtual >= waypoints.Count)
            {
                ChegouAoFim();
                return;
            }

            Transform alvo = waypoints[waypointAtual];
            if (alvo == null)
            {
                waypointAtual++;
                return;
            }

            // Calcula direção e movimento
            Vector3 direcao = (alvo.position - transform.position).normalized;
            direcaoMovimento = direcao;

            // Move o inimigo
            Vector3 movimento = direcao * Velocidade * Time.deltaTime;
            
            if (rb != null)
            {
                rb.MovePosition(transform.position + movimento);
            }
            else
            {
                transform.position += movimento;
            }

            // Rotaciona o inimigo na direção do movimento
            RotacionarParaDirecao(direcao);

            // Verifica se chegou ao waypoint
            float distancia = Vector3.Distance(transform.position, alvo.position);
            if (distancia <= config.distanciaWaypoint)
            {
                waypointAtual++;
                OnWaypointAlcancado(waypointAtual - 1);
            }
        }

        /// <summary>
        /// Rotaciona o inimigo na direção do movimento
        /// </summary>
        protected virtual void RotacionarParaDirecao(Vector3 direcao)
        {
            if (config == null) return;

            float angulo = Mathf.Atan2(direcao.y, direcao.x) * Mathf.Rad2Deg;
            Quaternion rotacaoAlvo = Quaternion.AngleAxis(angulo, Vector3.forward);
            
            float velocidadeRotacao = config.velocidadeRotacao * Time.deltaTime;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, rotacaoAlvo, velocidadeRotacao);
        }

        /// <summary>
        /// Recebe dano (implementação da interface IDestrutivel)
        /// </summary>
        public virtual void ReceberDano(float dano)
        {
            if (!EstaVivo) return;

            float danoReal = config != null ? config.CalcularDanoReal(dano) : dano;
            VidaAtual -= danoReal;

            OnDanoRecebido(danoReal);

            if (VidaAtual <= 0)
            {
                Morrer();
            }
        }

        /// <summary>
        /// Mata o inimigo (implementação da interface IDestrutivel)
        /// </summary>
        public virtual void Morrer()
        {
            if (!EstaVivo) return;

            EstaVivo = false;
            OnMorte();

            // Concede recompensa ao jogador
            if (config != null && GameManager.Instance != null)
            {
                GameManager.Instance.AdicionarMoedas(config.recompensa);
            }

            // Reproduz efeitos
            ReproducirEfeitoMorte();
            ReproducirSomMorte();

            // Destrói o objeto
            Destroy(gameObject, 0.1f);
        }

        /// <summary>
        /// Chamado quando o inimigo chega ao fim do caminho
        /// </summary>
        protected virtual void ChegouAoFim()
        {
            if (chegouAoFim) return;

            chegouAoFim = true;
            OnChegadaAoFim();

            // Causa dano ao jogador
            if (config != null && GameManager.Instance != null)
            {
                GameManager.Instance.PerderVida(config.danoAoJogador);
            }

            // Remove o inimigo
            Destroy(gameObject);
        }

        /// <summary>
        /// Pausa ou despausa o inimigo
        /// </summary>
        public virtual void DefinirPausado(bool pausar)
        {
            pausado = pausar;
            
            if (rb != null)
            {
                rb.simulated = !pausar;
            }

            if (animator != null)
            {
                animator.speed = pausar ? 0f : 1f;
            }
        }

        /// <summary>
        /// Define o caminho que o inimigo deve seguir
        /// </summary>
        public virtual void DefinirCaminho(List<Transform> novoCaminho)
        {
            waypoints = novoCaminho;
            waypointAtual = 0;
            
            if (waypoints != null && waypoints.Count > 0)
            {
                transform.position = waypoints[0].position;
            }
        }

        /// <summary>
        /// Inicializa a barra de vida
        /// </summary>
        protected virtual void InicializarBarraVida()
        {
            if (canvasBarraVida == null)
            {
                // Cria canvas da barra de vida automaticamente
                GameObject canvasObj = new GameObject("Canvas Barra Vida");
                canvasObj.transform.SetParent(transform);
                canvasObj.transform.localPosition = Vector3.up * 0.5f;

                canvasBarraVida = canvasObj.AddComponent<Canvas>();
                canvasBarraVida.renderMode = RenderMode.WorldSpace;
                canvasBarraVida.sortingOrder = 10;

                // Cria barra de vida
                GameObject barraObj = new GameObject("Barra Vida");
                barraObj.transform.SetParent(canvasObj.transform);
                
                barraVida = barraObj.AddComponent<Slider>();
                barraVida.minValue = 0f;
                barraVida.maxValue = 1f;
                barraVida.value = 1f;

                // Configura visual da barra
                RectTransform rectTransform = barraObj.GetComponent<RectTransform>();
                rectTransform.sizeDelta = new Vector2(1f, 0.1f);
                rectTransform.localPosition = Vector3.zero;
                rectTransform.localScale = Vector3.one;
            }

            AtualizarBarraVida();
        }

        /// <summary>
        /// Atualiza a barra de vida
        /// </summary>
        protected virtual void AtualizarBarraVida()
        {
            if (barraVida != null)
            {
                float percentualVida = VidaMaxima > 0 ? VidaAtual / VidaMaxima : 0f;
                barraVida.value = percentualVida;

                // Atualiza cor da barra
                if (preenchimentoBarraVida != null && config != null)
                {
                    preenchimentoBarraVida.color = config.corBarraVida;
                }

                // Esconde barra se vida estiver cheia
                canvasBarraVida.gameObject.SetActive(percentualVida < 1f && EstaVivo);
            }
        }

        /// <summary>
        /// Atualiza animações
        /// </summary>
        protected virtual void AtualizarAnimacao()
        {
            if (animator != null)
            {
                animator.SetBool("EstaMovendo", direcaoMovimento.magnitude > 0.1f);
                animator.SetFloat("VelocidadeX", direcaoMovimento.x);
                animator.SetFloat("VelocidadeY", direcaoMovimento.y);
                animator.SetFloat("PercentualVida", VidaAtual / VidaMaxima);
            }
        }

        /// <summary>
        /// Reproduz efeito de morte
        /// </summary>
        protected virtual void ReproducirEfeitoMorte()
        {
            if (config != null && config.efeitoMorte != null)
            {
                Instantiate(config.efeitoMorte, transform.position, Quaternion.identity);
            }
        }

        /// <summary>
        /// Reproduz som de morte
        /// </summary>
        protected virtual void ReproducirSomMorte()
        {
            if (audioSource != null && config != null && config.somMorte != null)
            {
                audioSource.PlayOneShot(config.somMorte);
            }
        }

        /// <summary>
        /// Valida a configuração do inimigo
        /// </summary>
        protected virtual void ValidarConfiguracao()
        {
            if (config == null)
            {
                Debug.LogError($"InimigoConfig não configurado para {gameObject.name}");
                return;
            }

            if (!config.ConfiguracaoValida())
            {
                Debug.LogError($"Configuração inválida para {gameObject.name}");
            }
        }

        // Callbacks virtuais para classes filhas
        protected virtual void OnDanoRecebido(float dano) { }
        protected virtual void OnMorte() { }
        protected virtual void OnChegadaAoFim() { }
        protected virtual void OnWaypointAlcancado(int indiceWaypoint) { }

        // Desenha informações de debug
        protected virtual void OnDrawGizmosSelected()
        {
            if (mostrarCaminho && waypoints != null)
            {
                Gizmos.color = Color.blue;
                for (int i = 0; i < waypoints.Count - 1; i++)
                {
                    if (waypoints[i] != null && waypoints[i + 1] != null)
                    {
                        Gizmos.DrawLine(waypoints[i].position, waypoints[i + 1].position);
                    }
                }

                // Destaca waypoint atual
                if (waypointAtual < waypoints.Count && waypoints[waypointAtual] != null)
                {
                    Gizmos.color = Color.red;
                    Gizmos.DrawWireSphere(waypoints[waypointAtual].position, 0.3f);
                }
            }

            if (mostrarDebugInfo)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawWireSphere(transform.position, 0.5f);
                
                if (direcaoMovimento.magnitude > 0.1f)
                {
                    Gizmos.color = Color.yellow;
                    Gizmos.DrawRay(transform.position, direcaoMovimento);
                }
            }
        }
    }
}

