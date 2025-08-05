using UnityEngine;
using TowerDefense.Core;

namespace TowerDefense.Projeteis
{
    /// <summary>
    /// Projétil de flecha - movimento rápido e direto com possibilidade de atravessar inimigos
    /// </summary>
    public class ProjetilFlecha : ProjetilBase
    {
        [Header("Configurações Específicas da Flecha")]
        [SerializeField] private bool podeAtravessar = false;
        [SerializeField] private int maximoAtravessamentos = 2;
        [SerializeField] private float reducaoDanoPorAtravessamento = 0.8f;
        [SerializeField] private bool temRastreamento = true;
        [SerializeField] private float forcaRastreamento = 2f;
        [SerializeField] private float alcanceRastreamento = 3f;
        
        private int atravessamentosRealizados = 0;
        private float danoAtual;
        private bool rastreandoAlvo = false;

        protected override void Start()
        {
            base.Start();
            danoAtual = dano;
            
            // Configurações específicas da flecha
            ConfigurarFlecha();
        }

        protected override void AtualizarMovimento()
        {
            if (temRastreamento && alvo != null && !atingiuAlvo)
            {
                MovimentoComRastreamento();
            }
            else
            {
                base.AtualizarMovimento();
            }
        }

        /// <summary>
        /// Configura propriedades específicas da flecha
        /// </summary>
        private void ConfigurarFlecha()
        {
            // Flechas são mais rápidas e precisas
            velocidade *= 1.2f;
            
            // Configura rastro mais sutil
            if (rastro != null)
            {
                rastro.time = 0.3f;
                rastro.startWidth = 0.05f;
                rastro.endWidth = 0.02f;
                rastro.endColor = Color.white;
            }
        }

        /// <summary>
        /// Movimento com rastreamento do alvo
        /// </summary>
        private void MovimentoComRastreamento()
        {
            if (alvo == null) return;

            float distanciaAlvo = Vector3.Distance(transform.position, alvo.transform.position);
            
            // Só rastreia se estiver dentro do alcance
            if (distanciaAlvo <= alcanceRastreamento)
            {
                rastreandoAlvo = true;
                
                // Calcula nova direção para o alvo
                Vector3 direcaoParaAlvo = (alvo.transform.position - transform.position).normalized;
                
                // Interpola entre direção atual e direção do alvo
                float fatorRastreamento = forcaRastreamento * Time.deltaTime;
                direcaoMovimento = Vector3.Slerp(direcaoMovimento, direcaoParaAlvo, fatorRastreamento).normalized;
                
                // Atualiza rotação
                RotacionarParaDirecao();
            }
            else
            {
                rastreandoAlvo = false;
            }

            // Movimento normal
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

        protected override void OnTriggerEnter2D(Collider2D other)
        {
            if (!EstaAtivo) return;

            // Verifica se colidiu com um alvo válido
            if (((1 << other.gameObject.layer) & layersAlvo) != 0)
            {
                IDestrutivel destrutivel = other.GetComponent<IDestrutivel>();
                if (destrutivel != null && destrutivel.EstaVivo)
                {
                    // Aplica dano atual
                    destrutivel.ReceberDano(danoAtual);
                    OnImpacto(other.gameObject);
                    
                    atravessamentosRealizados++;
                    
                    // Verifica se pode atravessar
                    if (podeAtravessar && atravessamentosRealizados < maximoAtravessamentos)
                    {
                        ProcessarAtravessamento();
                    }
                    else
                    {
                        atingiuAlvo = true;
                        DestruirProjetil();
                    }
                }
            }
        }

        /// <summary>
        /// Processa o atravessamento da flecha
        /// </summary>
        private void ProcessarAtravessamento()
        {
            // Reduz dano para próximos alvos
            danoAtual *= reducaoDanoPorAtravessamento;
            
            // Procura próximo alvo na direção do movimento
            ProcurarProximoAlvo();
            
            // Efeito visual de atravessamento
            CriarEfeitoAtravessamento();
            
            if (mostrarDebugInfo)
            {
                Debug.Log($"Flecha atravessou inimigo. Atravessamentos: {atravessamentosRealizados}/{maximoAtravessamentos}. Dano atual: {danoAtual:F1}");
            }
        }

        /// <summary>
        /// Procura o próximo alvo na direção do movimento
        /// </summary>
        private void ProcurarProximoAlvo()
        {
            // Lança raycast na direção do movimento para encontrar próximo alvo
            RaycastHit2D hit = Physics2D.Raycast(transform.position, direcaoMovimento, alcanceRastreamento, layersAlvo);
            
            if (hit.collider != null)
            {
                IDestrutivel destrutivel = hit.collider.GetComponent<IDestrutivel>();
                if (destrutivel != null && destrutivel.EstaVivo)
                {
                    alvo = hit.collider.gameObject;
                    
                    if (mostrarDebugInfo)
                    {
                        Debug.Log($"Novo alvo encontrado: {alvo.name}");
                    }
                }
            }
            else
            {
                // Se não encontrou alvo, continua em linha reta
                alvo = null;
                temRastreamento = false;
            }
        }

        /// <summary>
        /// Cria efeito visual de atravessamento
        /// </summary>
        private void CriarEfeitoAtravessamento()
        {
            // Efeito de partículas no ponto de atravessamento
            if (efeitoImpacto != null)
            {
                GameObject efeito = Instantiate(efeitoImpacto, transform.position, transform.rotation);
                
                // Reduz escala do efeito para atravessamento
                efeito.transform.localScale *= 0.5f;
                
                // Muda cor para indicar atravessamento
                ParticleSystem particulas = efeito.GetComponent<ParticleSystem>();
                if (particulas != null)
                {
                    var main = particulas.main;
                    main.startColor = Color.cyan;
                }
                
                Destroy(efeito, 1f);
            }
        }

        protected override void OnImpacto(GameObject alvoAtingido)
        {
            base.OnImpacto(alvoAtingido);
            
            // Efeito específico para flechas
            CriarEfeitoImpactoFlecha(alvoAtingido);
        }

        /// <summary>
        /// Cria efeito de impacto específico para flechas
        /// </summary>
        private void CriarEfeitoImpactoFlecha(GameObject alvoAtingido)
        {
            // Efeito de sangue ou faíscas
            if (efeitoImpacto != null)
            {
                GameObject efeito = Instantiate(efeitoImpacto, transform.position, transform.rotation);
                
                // Orienta o efeito na direção do impacto
                Vector3 direcaoImpacto = (alvoAtingido.transform.position - transform.position).normalized;
                efeito.transform.rotation = Quaternion.LookRotation(Vector3.forward, direcaoImpacto);
                
                Destroy(efeito, 1.5f);
            }
        }

        protected override void ConfigurarComponentes()
        {
            base.ConfigurarComponentes();
            
            // Configurações específicas do projétil de flecha
            if (col != null)
            {
                // Collider menor e mais preciso para flechas
                CircleCollider2D circleCol = col as CircleCollider2D;
                if (circleCol != null)
                {
                    circleCol.radius = 0.1f;
                }
            }
        }

        /// <summary>
        /// Define se a flecha pode atravessar inimigos
        /// </summary>
        public void DefinirAtravessamento(bool ativar, int maxAtravessamentos = 2)
        {
            podeAtravessar = ativar;
            maximoAtravessamentos = Mathf.Max(1, maxAtravessamentos);
        }

        /// <summary>
        /// Define a redução de dano por atravessamento
        /// </summary>
        public void DefinirReducaoDano(float reducao)
        {
            reducaoDanoPorAtravessamento = Mathf.Clamp01(reducao);
        }

        /// <summary>
        /// Define configurações de rastreamento
        /// </summary>
        public void DefinirRastreamento(bool ativar, float forca = 2f, float alcance = 3f)
        {
            temRastreamento = ativar;
            forcaRastreamento = Mathf.Max(0f, forca);
            alcanceRastreamento = Mathf.Max(0f, alcance);
        }

        public override string ObterInformacoes()
        {
            return base.ObterInformacoes() + 
                   $"\nAtravessamentos: {atravessamentosRealizados}/{maximoAtravessamentos}\n" +
                   $"Dano Atual: {danoAtual:F1}\n" +
                   $"Rastreamento: {(temRastreamento ? "Ativo" : "Inativo")}\n" +
                   $"Rastreando: {(rastreandoAlvo ? "Sim" : "Não")}";
        }

        protected override void OnDrawGizmosSelected()
        {
            base.OnDrawGizmosSelected();
            
            // Desenha alcance de rastreamento
            if (temRastreamento)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawWireSphere(transform.position, alcanceRastreamento);
            }
            
            // Desenha linha de atravessamento
            if (podeAtravessar && atravessamentosRealizados > 0)
            {
                Gizmos.color = Color.magenta;
                Gizmos.DrawRay(transform.position, direcaoMovimento * 2f);
            }
            
            // Indica se está rastreando
            if (rastreandoAlvo && alvo != null)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawLine(transform.position, alvo.transform.position);
            }
        }
    }
}

