using UnityEngine;
using TowerDefense.Core;
using TowerDefense.Data;

namespace TowerDefense.Torres
{
    /// <summary>
    /// Classe base para todas as torres do jogo
    /// </summary>
    public abstract class TorreBase : MonoBehaviour, IDano
    {
        [Header("Configuração")]
        [SerializeField] protected TorreConfig config;
        
        [Header("Detecção")]
        [SerializeField] protected LayerMask layerInimigos = 1 << 6; // Layer dos inimigos
        [SerializeField] protected Transform pontoDisparo;

        [Header("Debug")]
        [SerializeField] protected bool mostrarAlcance = true;
        [SerializeField] protected bool mostrarDebugInfo = false;

        // Propriedades públicas
        public float Dano => config != null ? config.dano : 0f;
        public float Alcance => config != null ? config.alcance : 0f;
        public float TaxaDisparo => config != null ? config.taxaDisparo : 1f;
        public TorreConfig Config => config;

        // Variáveis de controle
        protected GameObject alvoAtual;
        protected float proximoDisparo;
        protected bool podeAtirar = true;

        // Componentes
        protected AudioSource audioSource;

        protected virtual void Awake()
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
                audioSource = gameObject.AddComponent<AudioSource>();

            if (pontoDisparo == null)
                pontoDisparo = transform;
        }

        protected virtual void Start()
        {
            ValidarConfiguracao();
        }

        protected virtual void Update()
        {
            if (!podeAtirar) return;

            AtualizarCooldown();
            DetectarInimigo();
            
            if (alvoAtual != null && PodeAtirar())
            {
                Atirar();
            }
        }

        /// <summary>
        /// Detecta inimigos dentro do alcance da torre
        /// </summary>
        protected virtual void DetectarInimigo()
        {
            // Verifica se o alvo atual ainda é válido
            if (alvoAtual != null)
            {
                if (!AlvoValido(alvoAtual))
                {
                    alvoAtual = null;
                }
                else
                {
                    return; // Mantém o alvo atual se ainda for válido
                }
            }

            // Procura por novos alvos
            GameObject novoAlvo = Utils.EncontrarInimigoMaisProximo(transform.position, Alcance, layerInimigos);
            
            if (novoAlvo != null && AlvoValido(novoAlvo))
            {
                alvoAtual = novoAlvo;
                OnAlvoDetectado(alvoAtual);
            }
        }

        /// <summary>
        /// Verifica se um alvo é válido
        /// </summary>
        protected virtual bool AlvoValido(GameObject alvo)
        {
            if (alvo == null) return false;
            
            IDestrutivel destrutivel = alvo.GetComponent<IDestrutivel>();
            if (destrutivel == null || !destrutivel.EstaVivo) return false;

            float distancia = Utils.CalcularDistancia(transform.position, alvo.transform.position);
            return distancia <= Alcance;
        }

        /// <summary>
        /// Executa o disparo da torre
        /// </summary>
        protected virtual void Atirar()
        {
            if (alvoAtual == null || !PodeAtirar()) return;

            // Rotaciona para o alvo
            RotacionarParaAlvo();

            // Cria o projétil
            CriarProjetil();

            // Reproduz som de disparo
            ReproducirSomDisparo();

            // Atualiza cooldown
            proximoDisparo = Time.time + config.IntervaloDisparo;

            // Callback para classes filhas
            OnDisparoRealizado();
        }

        /// <summary>
        /// Cria e configura o projétil
        /// </summary>
        protected virtual void CriarProjetil()
        {
            if (config.prefabProjetil == null)
            {
                Debug.LogError($"Prefab do projétil não configurado para {gameObject.name}");
                return;
            }

            GameObject projetil = Instantiate(config.prefabProjetil, pontoDisparo.position, pontoDisparo.rotation);
            ConfigurarProjetil(projetil);
        }

        /// <summary>
        /// Configura o projétil criado (implementado pelas classes filhas)
        /// </summary>
        protected abstract void ConfigurarProjetil(GameObject projetil);

        /// <summary>
        /// Rotaciona a torre para mirar no alvo
        /// </summary>
        protected virtual void RotacionarParaAlvo()
        {
            if (alvoAtual != null)
            {
                Utils.RotacionarPara(transform, alvoAtual.transform.position);
            }
        }

        /// <summary>
        /// Atualiza o cooldown de disparo
        /// </summary>
        protected virtual void AtualizarCooldown()
        {
            // Implementação base - pode ser sobrescrita
        }

        /// <summary>
        /// Verifica se a torre pode atirar
        /// </summary>
        protected virtual bool PodeAtirar()
        {
            return Time.time >= proximoDisparo && alvoAtual != null;
        }

        /// <summary>
        /// Aplica dano a um alvo (implementação da interface IDano)
        /// </summary>
        public virtual void AplicarDano(IDestrutivel alvo)
        {
            if (alvo != null)
            {
                alvo.ReceberDano(Dano);
            }
        }

        /// <summary>
        /// Ativa ou desativa a torre
        /// </summary>
        public virtual void DefinirAtivo(bool ativo)
        {
            podeAtirar = ativo;
            enabled = ativo;
        }

        /// <summary>
        /// Valida a configuração da torre
        /// </summary>
        protected virtual void ValidarConfiguracao()
        {
            if (config == null)
            {
                Debug.LogError($"TorreConfig não configurado para {gameObject.name}");
                return;
            }

            if (!config.ConfiguracaoValida())
            {
                Debug.LogError($"Configuração inválida para {gameObject.name}");
            }
        }

        /// <summary>
        /// Reproduz o som de disparo
        /// </summary>
        protected virtual void ReproducirSomDisparo()
        {
            if (audioSource != null && config.somDisparo != null)
            {
                audioSource.PlayOneShot(config.somDisparo);
            }
        }

        // Callbacks virtuais para classes filhas
        protected virtual void OnAlvoDetectado(GameObject alvo) { }
        protected virtual void OnDisparoRealizado() { }

        // Desenha o alcance da torre no editor
        protected virtual void OnDrawGizmosSelected()
        {
            if (mostrarAlcance)
            {
                Gizmos.color = config != null ? config.corAlcance : Color.white;
                Gizmos.DrawWireSphere(transform.position, Alcance);
            }

            if (mostrarDebugInfo && alvoAtual != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawLine(transform.position, alvoAtual.transform.position);
            }
        }
    }
}

