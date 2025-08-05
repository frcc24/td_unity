using UnityEngine;
using TowerDefense.Projeteis;

namespace TowerDefense.Torres
{
    /// <summary>
    /// Torre de canhão - atira lentamente projéteis que causam alto dano
    /// </summary>
    public class TorreCanhao : TorreBase
    {
        [Header("Configurações Específicas do Canhão")]
        [SerializeField] private float tempoRecarga = 2f;
        [SerializeField] private ParticleSystem efeitoDisparo;
        [SerializeField] private Transform cano;
        
        private Animator animator;
        private bool estaRecarregando = false;

        protected override void Awake()
        {
            base.Awake();
            animator = GetComponent<Animator>();
        }

        protected override void Start()
        {
            base.Start();
            
            // Configurações específicas do canhão
            if (config != null)
            {
                tempoRecarga = config.IntervaloDisparo;
            }
        }

        protected override void Update()
        {
            base.Update();
            
            // Atualiza animação de recarga
            if (animator != null)
            {
                animator.SetBool("EstaRecarregando", estaRecarregando);
                animator.SetBool("TemAlvo", alvoAtual != null);
            }
        }

        protected override void ConfigurarProjetil(GameObject projetil)
        {
            // Configura o projétil de canhão
            ProjetilCanhao projetilCanhao = projetil.GetComponent<ProjetilCanhao>();
            if (projetilCanhao != null)
            {
                projetilCanhao.InicializarProjetil(
                    alvoAtual,
                    Dano,
                    config.velocidadeProjetil,
                    this
                );
            }
            else
            {
                // Fallback para projétil base
                ProjetilBase projetilBase = projetil.GetComponent<ProjetilBase>();
                if (projetilBase != null)
                {
                    projetilBase.InicializarProjetil(
                        alvoAtual,
                        Dano,
                        config.velocidadeProjetil,
                        this
                    );
                }
            }
        }

        protected override void Atirar()
        {
            if (estaRecarregando) return;
            
            base.Atirar();
            IniciarRecarga();
        }

        protected override bool PodeAtirar()
        {
            return base.PodeAtirar() && !estaRecarregando;
        }

        protected override void RotacionarParaAlvo()
        {
            if (alvoAtual != null)
            {
                // Rotaciona apenas o cano se disponível, senão rotaciona a torre toda
                Transform alvoRotacao = cano != null ? cano : transform;
                
                Vector3 direcao = (alvoAtual.transform.position - alvoRotacao.position).normalized;
                float angulo = Mathf.Atan2(direcao.y, direcao.x) * Mathf.Rad2Deg;
                
                // Rotação suave
                Quaternion rotacaoAlvo = Quaternion.AngleAxis(angulo, Vector3.forward);
                alvoRotacao.rotation = Quaternion.Slerp(alvoRotacao.rotation, rotacaoAlvo, Time.deltaTime * 5f);
            }
        }

        private void IniciarRecarga()
        {
            estaRecarregando = true;
            Invoke(nameof(FinalizarRecarga), tempoRecarga);
        }

        private void FinalizarRecarga()
        {
            estaRecarregando = false;
        }

        protected override void OnDisparoRealizado()
        {
            base.OnDisparoRealizado();
            
            // Ativa efeito de partículas
            if (efeitoDisparo != null)
            {
                efeitoDisparo.Play();
            }

            // Adiciona screen shake se disponível
            CameraShake cameraShake = Camera.main?.GetComponent<CameraShake>();
            if (cameraShake != null)
            {
                cameraShake.Shake(0.1f, 0.2f);
            }
        }

        protected override void OnAlvoDetectado(GameObject alvo)
        {
            base.OnAlvoDetectado(alvo);
            
            // Lógica específica quando detecta um alvo
            if (mostrarDebugInfo)
            {
                Debug.Log($"Canhão {gameObject.name} detectou alvo: {alvo.name}");
            }
        }

        // Método para upgrade da torre
        public void AplicarUpgrade(float multiplicadorDano, float multiplicadorTaxaDisparo)
        {
            if (config != null)
            {
                config.dano *= multiplicadorDano;
                config.taxaDisparo *= multiplicadorTaxaDisparo;
                tempoRecarga = config.IntervaloDisparo;
            }
        }

        // Método para obter informações da torre
        public string ObterInformacoes()
        {
            if (config == null) return "Configuração não encontrada";
            
            return $"Torre Canhão\n" +
                   $"Dano: {config.dano:F1}\n" +
                   $"Alcance: {config.alcance:F1}\n" +
                   $"Taxa de Disparo: {config.taxaDisparo:F1}/s\n" +
                   $"Status: {(estaRecarregando ? "Recarregando" : "Pronto")}";
        }

        protected override void OnDrawGizmosSelected()
        {
            base.OnDrawGizmosSelected();
            
            // Desenha informações específicas do canhão
            if (mostrarDebugInfo && cano != null)
            {
                Gizmos.color = Color.blue;
                Gizmos.DrawWireSphere(cano.position, 0.2f);
            }
        }
    }
}

