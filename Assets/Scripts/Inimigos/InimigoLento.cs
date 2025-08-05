using UnityEngine;
using TowerDefense.Core;

namespace TowerDefense.Inimigos
{
    /// <summary>
    /// Inimigo lento - vida alta, velocidade baixa
    /// </summary>
    public class InimigoLento : InimigoBase
    {
        [Header("Configurações Específicas do Inimigo Lento")]
        [SerializeField] private float multiplicadorResistencia = 1.2f;
        [SerializeField] private bool regeneraVida = false;
        [SerializeField] private float taxaRegeneracao = 2f;
        [SerializeField] private float tempoParaRegenerar = 3f;
        
        private float ultimoDano = 0f;
        private ParticleSystem efeitoRegeneracao;
        private int layerInimigos;

        protected override void Awake()
        {
            base.Awake();
            efeitoRegeneracao = GetComponentInChildren<ParticleSystem>();
        }

        protected override void Start()
        {
            base.Start();
            
            // Configurações específicas do inimigo lento
            if (config != null)
            {
                // Aplica multiplicador de resistência adicional
                config.resistencia = Mathf.Clamp01(config.resistencia * multiplicadorResistencia);
            }
        }

        protected override void Update()
        {
            base.Update();
            
            // Sistema de regeneração
            if (regeneraVida && EstaVivo)
            {
                ProcessarRegeneracao();
            }
        }

        protected override void MoverNoCaminho()
        {
            base.MoverNoCaminho();
            
            // Inimigos lentos podem empurrar outros inimigos
            VerificarColisaoComOutrosInimigos();
        }

        /// <summary>
        /// Processa a regeneração de vida
        /// </summary>
        private void ProcessarRegeneracao()
        {
            if (Time.time - ultimoDano >= tempoParaRegenerar && VidaAtual < VidaMaxima)
            {
                float vidaRegenerada = taxaRegeneracao * Time.deltaTime;
                VidaAtual = Mathf.Min(VidaAtual + vidaRegenerada, VidaMaxima);
                
                // Ativa efeito de regeneração
                if (efeitoRegeneracao != null && !efeitoRegeneracao.isPlaying)
                {
                    efeitoRegeneracao.Play();
                }
            }
            else if (efeitoRegeneracao != null && efeitoRegeneracao.isPlaying)
            {
                efeitoRegeneracao.Stop();
            }
        }

        /// <summary>
        /// Verifica colisão com outros inimigos e os empurra
        /// </summary>
        private void VerificarColisaoComOutrosInimigos()
        {
            Collider2D[] inimigosProximos = Physics2D.OverlapCircleAll(transform.position, 0.5f, layerInimigos);
            
            foreach (Collider2D outroInimigo in inimigosProximos)
            {
                if (outroInimigo.gameObject != gameObject)
                {
                    InimigoBase outroInimigoScript = outroInimigo.GetComponent<InimigoBase>();
                    if (outroInimigoScript != null && outroInimigoScript.Config.tipoInimigo == TipoInimigo.Rapido)
                    {
                        // Empurra inimigos rápidos para o lado
                        Vector3 direcaoEmpurrao = (outroInimigo.transform.position - transform.position).normalized;
                        outroInimigo.transform.position += direcaoEmpurrao * 0.1f;
                    }
                }
            }
        }

        public override void ReceberDano(float dano)
        {
            ultimoDano = Time.time;
            
            // Para a regeneração quando recebe dano
            if (efeitoRegeneracao != null && efeitoRegeneracao.isPlaying)
            {
                efeitoRegeneracao.Stop();
            }
            
            base.ReceberDano(dano);
        }

        protected override void OnDanoRecebido(float dano)
        {
            base.OnDanoRecebido(dano);
            
            // Efeito visual específico para inimigo lento
            if (spriteRenderer != null)
            {
                StartCoroutine(EfeitoDano());
            }
            
            // Som específico de dano
            if (audioSource != null && config != null && config.somDano != null)
            {
                audioSource.pitch = Random.Range(0.8f, 1.2f);
                audioSource.PlayOneShot(config.somDano);
            }
        }

        protected override void OnMorte()
        {
            base.OnMorte();
            
            // Inimigos lentos podem causar dano em área ao morrer
            CausarDanoEmArea();
            
            // Efeito de morte mais dramático
            if (config != null && config.efeitoMorte != null)
            {
                GameObject efeito = Instantiate(config.efeitoMorte, transform.position, Quaternion.identity);
                
                // Aumenta a escala do efeito
                ParticleSystem particulas = efeito.GetComponent<ParticleSystem>();
                if (particulas != null)
                {
                    var main = particulas.main;
                    main.startSize = main.startSize.constant * 1.5f;
                }
            }
        }

        protected override void OnWaypointAlcancado(int indiceWaypoint)
        {
            base.OnWaypointAlcancado(indiceWaypoint);
            
            // Inimigos lentos podem pausar brevemente em waypoints
            if (Random.value < 0.3f) // 30% de chance
            {
                StartCoroutine(PausarBrevemente(0.5f));
            }
        }

        /// <summary>
        /// Causa dano em área quando o inimigo morre
        /// </summary>
        private void CausarDanoEmArea()
        {
            float raioExplosao = 1.5f;
            float danoExplosao = config != null ? config.vidaMaxima * 0.1f : 10f;
            
            Collider2D[] inimigosProximos = Physics2D.OverlapCircleAll(transform.position, raioExplosao, layerInimigos);
            
            foreach (Collider2D inimigo in inimigosProximos)
            {
                if (inimigo.gameObject != gameObject)
                {
                    InimigoBase inimigoScript = inimigo.GetComponent<InimigoBase>();
                    if (inimigoScript != null)
                    {
                        inimigoScript.ReceberDano(danoExplosao);
                    }
                }
            }
            
            // Efeito visual da explosão
            if (mostrarDebugInfo)
            {
                Debug.Log($"Inimigo lento {gameObject.name} causou {danoExplosao} de dano em área");
            }
        }

        /// <summary>
        /// Efeito visual de dano
        /// </summary>
        private System.Collections.IEnumerator EfeitoDano()
        {
            Color corOriginal = spriteRenderer.color;
            spriteRenderer.color = Color.red;
            
            yield return new WaitForSeconds(0.1f);
            
            spriteRenderer.color = corOriginal;
        }

        /// <summary>
        /// Pausa o inimigo brevemente
        /// </summary>
        private System.Collections.IEnumerator PausarBrevemente(float duracao)
        {
            bool pausadoOriginal = pausado;
            DefinirPausado(true);
            
            yield return new WaitForSeconds(duracao);
            
            DefinirPausado(pausadoOriginal);
        }

        /// <summary>
        /// Ativa ou desativa regeneração
        /// </summary>
        public void DefinirRegeneracao(bool ativar)
        {
            regeneraVida = ativar;
        }

        /// <summary>
        /// Define a taxa de regeneração
        /// </summary>
        public void DefinirTaxaRegeneracao(float novaTaxa)
        {
            taxaRegeneracao = Mathf.Max(0f, novaTaxa);
        }

        /// <summary>
        /// Obtém informações do inimigo
        /// </summary>
        public string ObterInformacoes()
        {
            if (config == null) return "Configuração não encontrada";
            
            return $"Inimigo Lento\n" +
                   $"Vida: {VidaAtual:F0}/{VidaMaxima:F0}\n" +
                   $"Velocidade: {Velocidade:F1}\n" +
                   $"Resistência: {config.resistencia * 100:F0}%\n" +
                   $"Regeneração: {(regeneraVida ? "Ativa" : "Inativa")}\n" +
                   $"Waypoint: {waypointAtual}/{(waypoints?.Count ?? 0)}";
        }

        protected override void OnDrawGizmosSelected()
        {
            base.OnDrawGizmosSelected();
            
            // Desenha raio de explosão ao morrer
            if (mostrarDebugInfo)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(transform.position, 1.5f);
            }
            
            // Desenha raio de detecção de outros inimigos
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, 0.5f);
        }
    }
}

