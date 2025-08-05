using UnityEngine;
using TowerDefense.Core;
using TowerDefense.Torres;

namespace TowerDefense.Projeteis
{
    /// <summary>
    /// Classe base para todos os projéteis do jogo
    /// </summary>
    public abstract class ProjetilBase : MonoBehaviour, IDano
    {
        [Header("Configuração")]
        [SerializeField] protected float dano = 10f;
        [SerializeField] protected float velocidade = 5f;
        [SerializeField] protected float tempoVida = 5f;
        [SerializeField] protected LayerMask layersAlvo = 1 << 6; // Layer dos inimigos

        [Header("Efeitos")]
        [SerializeField] protected GameObject efeitoImpacto;
        [SerializeField] protected GameObject efeitoRastro;
        [SerializeField] protected AudioClip somImpacto;
        [SerializeField] protected AudioClip somVoo;

        [Header("Debug")]
        [SerializeField] protected bool mostrarDebugInfo = false;
        [SerializeField] protected bool mostrarTrajetoria = true;

        // Propriedades públicas
        public float Dano => dano;
        public float Velocidade => velocidade;
        public bool EstaAtivo { get; protected set; } = true;

        // Variáveis de controle
        protected GameObject alvo;
        protected Vector3 direcaoMovimento;
        protected TorreBase torreOrigem;
        protected bool atingiuAlvo = false;
        protected float tempoVidaRestante;

        // Componentes
        protected Rigidbody2D rb;
        protected SpriteRenderer spriteRenderer;
        protected Collider2D col;
        protected AudioSource audioSource;
        protected TrailRenderer rastro;

        protected virtual void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            col = GetComponent<Collider2D>();
            audioSource = GetComponent<AudioSource>();
            rastro = GetComponent<TrailRenderer>();

            if (audioSource == null)
                audioSource = gameObject.AddComponent<AudioSource>();

            if (col == null)
                col = gameObject.AddComponent<CircleCollider2D>();

            ConfigurarComponentes();
        }

        protected virtual void Start()
        {
            tempoVidaRestante = tempoVida;
            IniciarMovimento();
            ReproducirSomVoo();
        }

        protected virtual void Update()
        {
            if (!EstaAtivo) return;

            AtualizarMovimento();
            VerificarTempoVida();
            AtualizarEfeitos();
        }

        /// <summary>
        /// Inicializa o projétil com alvo, dano, velocidade e torre de origem
        /// </summary>
        public virtual void InicializarProjetil(GameObject novoAlvo, float novoDano, float novaVelocidade, TorreBase origem)
        {
            alvo = novoAlvo;
            dano = novoDano;
            velocidade = novaVelocidade;
            torreOrigem = origem;

            if (alvo != null)
            {
                CalcularDirecaoParaAlvo();
            }
        }

        /// <summary>
        /// Inicializa o projétil com posição alvo específica
        /// </summary>
        public virtual void InicializarProjetil(Vector3 posicaoAlvo, float novoDano, float novaVelocidade, TorreBase origem)
        {
            dano = novoDano;
            velocidade = novaVelocidade;
            torreOrigem = origem;
            
            direcaoMovimento = (posicaoAlvo - transform.position).normalized;
            RotacionarParaDirecao();
        }

        /// <summary>
        /// Configura os componentes do projétil
        /// </summary>
        protected virtual void ConfigurarComponentes()
        {
            if (rb != null)
            {
                rb.gravityScale = 0f;
                rb.freezeRotation = true;
            }

            if (col != null)
            {
                col.isTrigger = true;
            }

            if (rastro != null)
            {
                rastro.time = 0.5f;
                rastro.startWidth = 0.1f;
                rastro.endWidth = 0.05f;
            }
        }

        /// <summary>
        /// Inicia o movimento do projétil
        /// </summary>
        protected virtual void IniciarMovimento()
        {
            if (alvo != null)
            {
                CalcularDirecaoParaAlvo();
            }

            RotacionarParaDirecao();
        }

        /// <summary>
        /// Atualiza o movimento do projétil
        /// </summary>
        protected virtual void AtualizarMovimento()
        {
            // Implementação base - movimento linear
            Vector3 movimento = direcaoMovimento * velocidade * Time.deltaTime;
            
            if (rb != null)
            {
                rb.MovePosition(transform.position + movimento);
            }
            else
            {
                transform.position += movimento;
            }
        }

        /// <summary>
        /// Calcula a direção para o alvo
        /// </summary>
        protected virtual void CalcularDirecaoParaAlvo()
        {
            if (alvo != null)
            {
                direcaoMovimento = (alvo.transform.position - transform.position).normalized;
            }
        }

        /// <summary>
        /// Rotaciona o projétil na direção do movimento
        /// </summary>
        protected virtual void RotacionarParaDirecao()
        {
            if (direcaoMovimento.magnitude > 0.1f)
            {
                float angulo = Mathf.Atan2(direcaoMovimento.y, direcaoMovimento.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.AngleAxis(angulo, Vector3.forward);
            }
        }

        /// <summary>
        /// Verifica o tempo de vida do projétil
        /// </summary>
        protected virtual void VerificarTempoVida()
        {
            tempoVidaRestante -= Time.deltaTime;
            
            if (tempoVidaRestante <= 0f)
            {
                DestruirProjetil();
            }
        }

        /// <summary>
        /// Atualiza efeitos visuais
        /// </summary>
        protected virtual void AtualizarEfeitos()
        {
            // Implementação base - pode ser sobrescrita
        }

        /// <summary>
        /// Detecta colisão com alvos
        /// </summary>
        protected virtual void OnTriggerEnter2D(Collider2D other)
        {
            if (!EstaAtivo || atingiuAlvo) return;

            // Verifica se colidiu com um alvo válido
            if (((1 << other.gameObject.layer) & layersAlvo) != 0)
            {
                IDestrutivel destrutivel = other.GetComponent<IDestrutivel>();
                if (destrutivel != null && destrutivel.EstaVivo)
                {
                    AplicarDano(destrutivel);
                    OnImpacto(other.gameObject);
                    DestruirProjetil();
                }
            }
        }

        /// <summary>
        /// Aplica dano ao alvo (implementação da interface IDano)
        /// </summary>
        public virtual void AplicarDano(IDestrutivel alvo)
        {
            if (alvo != null)
            {
                alvo.ReceberDano(dano);
                atingiuAlvo = true;
            }
        }

        /// <summary>
        /// Chamado quando o projétil atinge um alvo
        /// </summary>
        protected virtual void OnImpacto(GameObject alvoAtingido)
        {
            ReproducirEfeitoImpacto();
            ReproducirSomImpacto();
            
            if (mostrarDebugInfo)
            {
                Debug.Log($"Projétil {gameObject.name} atingiu {alvoAtingido.name} causando {dano} de dano");
            }
        }

        /// <summary>
        /// Destrói o projétil
        /// </summary>
        protected virtual void DestruirProjetil()
        {
            EstaAtivo = false;
            
            // Para efeitos de rastro
            if (rastro != null)
            {
                rastro.emitting = false;
            }
            
            Destroy(gameObject, 0.1f);
        }

        /// <summary>
        /// Reproduz efeito de impacto
        /// </summary>
        protected virtual void ReproducirEfeitoImpacto()
        {
            if (efeitoImpacto != null)
            {
                GameObject efeito = Instantiate(efeitoImpacto, transform.position, transform.rotation);
                Destroy(efeito, 2f);
            }
        }

        /// <summary>
        /// Reproduz som de impacto
        /// </summary>
        protected virtual void ReproducirSomImpacto()
        {
            if (audioSource != null && somImpacto != null)
            {
                audioSource.PlayOneShot(somImpacto);
            }
        }

        /// <summary>
        /// Reproduz som de voo
        /// </summary>
        protected virtual void ReproducirSomVoo()
        {
            if (audioSource != null && somVoo != null)
            {
                audioSource.clip = somVoo;
                audioSource.loop = true;
                audioSource.Play();
            }
        }

        /// <summary>
        /// Define a velocidade do projétil
        /// </summary>
        public virtual void DefinirVelocidade(float novaVelocidade)
        {
            velocidade = Mathf.Max(0f, novaVelocidade);
        }

        /// <summary>
        /// Define o dano do projétil
        /// </summary>
        public virtual void DefinirDano(float novoDano)
        {
            dano = Mathf.Max(0f, novoDano);
        }

        /// <summary>
        /// Define o tempo de vida do projétil
        /// </summary>
        public virtual void DefinirTempoVida(float novoTempoVida)
        {
            tempoVida = Mathf.Max(0.1f, novoTempoVida);
            tempoVidaRestante = tempoVida;
        }

        /// <summary>
        /// Obtém informações do projétil
        /// </summary>
        public virtual string ObterInformacoes()
        {
            return $"Projétil\n" +
                   $"Dano: {dano:F1}\n" +
                   $"Velocidade: {velocidade:F1}\n" +
                   $"Tempo Restante: {tempoVidaRestante:F1}s\n" +
                   $"Alvo: {(alvo != null ? alvo.name : "Nenhum")}\n" +
                   $"Status: {(EstaAtivo ? "Ativo" : "Inativo")}";
        }

        // Desenha informações de debug
        protected virtual void OnDrawGizmosSelected()
        {
            if (mostrarTrajetoria && direcaoMovimento.magnitude > 0.1f)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawRay(transform.position, direcaoMovimento * 2f);
            }

            if (mostrarDebugInfo)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(transform.position, 0.2f);
                
                if (alvo != null)
                {
                    Gizmos.color = Color.green;
                    Gizmos.DrawLine(transform.position, alvo.transform.position);
                }
            }
        }
    }
}

