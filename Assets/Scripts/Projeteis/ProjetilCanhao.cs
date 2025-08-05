using UnityEngine;
using TowerDefense.Core;
using TowerDefense.Torres;

namespace TowerDefense.Projeteis
{
    /// <summary>
    /// Projétil de canhão - movimento parabólico com dano em área
    /// </summary>
    public class ProjetilCanhao : ProjetilBase
    {
        [Header("Configurações Específicas do Canhão")]
        [SerializeField] private float raioExplosao = 1.5f;
        [SerializeField] private float alturaTrajetoria = 2f;
        [SerializeField] private bool danoEmArea = true;
        [SerializeField] private float multiplicadorDanoArea = 0.7f;
        [SerializeField] private AnimationCurve curvaTrajetoria = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
        
        private Vector3 posicaoInicial;
        private Vector3 posicaoAlvo;
        private float distanciaTotal;
        private float progressoTrajetoria = 0f;
        private bool usandoTrajetoriaParabolica = true;

        protected override void Start()
        {
            base.Start();
            InicializarTrajetoria();
        }

        protected override void AtualizarMovimento()
        {
            if (usandoTrajetoriaParabolica)
            {
                MovimentoParabolico();
            }
            else
            {
                base.AtualizarMovimento();
            }
        }

        /// <summary>
        /// Inicializa a trajetória parabólica
        /// </summary>
        private void InicializarTrajetoria()
        {
            posicaoInicial = transform.position;
            
            if (alvo != null)
            {
                posicaoAlvo = alvo.transform.position;
            }
            else
            {
                // Se não há alvo específico, usa a direção atual
                posicaoAlvo = transform.position + direcaoMovimento * 10f;
                usandoTrajetoriaParabolica = false;
            }
            
            distanciaTotal = Vector3.Distance(posicaoInicial, posicaoAlvo);
            
            // Ajusta velocidade baseada na distância
            if (distanciaTotal > 0)
            {
                float tempoVoo = distanciaTotal / velocidade;
                velocidade = distanciaTotal / tempoVoo;
            }
        }

        /// <summary>
        /// Movimento parabólico do projétil
        /// </summary>
        private void MovimentoParabolico()
        {
            if (distanciaTotal <= 0) return;

            progressoTrajetoria += (velocidade * Time.deltaTime) / distanciaTotal;
            progressoTrajetoria = Mathf.Clamp01(progressoTrajetoria);

            // Posição horizontal (interpolação linear)
            Vector3 posicaoHorizontal = Vector3.Lerp(posicaoInicial, posicaoAlvo, progressoTrajetoria);
            
            // Altura parabólica
            float altura = curvaTrajetoria.Evaluate(progressoTrajetoria) * alturaTrajetoria;
            
            // Posição final
            Vector3 novaPosicao = posicaoHorizontal + Vector3.up * altura;
            
            // Atualiza rotação baseada na direção do movimento
            Vector3 direcaoAtual = (novaPosicao - transform.position).normalized;
            if (direcaoAtual.magnitude > 0.1f)
            {
                float angulo = Mathf.Atan2(direcaoAtual.y, direcaoAtual.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.AngleAxis(angulo, Vector3.forward);
            }
            
            transform.position = novaPosicao;

            // Verifica se chegou ao destino
            if (progressoTrajetoria >= 1f)
            {
                ExplodirNoAlvo();
            }
        }

        /// <summary>
        /// Explode no alvo causando dano em área
        /// </summary>
        private void ExplodirNoAlvo()
        {
            if (danoEmArea)
            {
                CausarDanoEmArea();
            }
            else
            {
                // Dano direto apenas no alvo principal
                if (alvo != null)
                {
                    IDestrutivel destrutivel = alvo.GetComponent<IDestrutivel>();
                    if (destrutivel != null)
                    {
                        AplicarDano(destrutivel);
                    }
                }
            }

            OnImpacto(alvo);
            DestruirProjetil();
        }

        /// <summary>
        /// Causa dano em área de explosão
        /// </summary>
        private void CausarDanoEmArea()
        {
            Collider2D[] alvosNaArea = Physics2D.OverlapCircleAll(transform.position, raioExplosao, layersAlvo);
            
            foreach (Collider2D alvoArea in alvosNaArea)
            {
                IDestrutivel destrutivel = alvoArea.GetComponent<IDestrutivel>();
                if (destrutivel != null && destrutivel.EstaVivo)
                {
                    // Calcula dano baseado na distância
                    float distancia = Vector3.Distance(transform.position, alvoArea.transform.position);
                    float multiplicadorDistancia = 1f - (distancia / raioExplosao);
                    multiplicadorDistancia = Mathf.Clamp01(multiplicadorDistancia);
                    
                    float danoFinal = dano * multiplicadorDanoArea * multiplicadorDistancia;
                    
                    // Dano total para o alvo principal
                    if (alvoArea.gameObject == alvo)
                    {
                        danoFinal = dano;
                    }
                    
                    destrutivel.ReceberDano(danoFinal);
                    
                    if (mostrarDebugInfo)
                    {
                        Debug.Log($"Dano em área: {danoFinal:F1} para {alvoArea.name} (distância: {distancia:F1})");
                    }
                }
            }
        }

        protected override void OnImpacto(GameObject alvoAtingido)
        {
            base.OnImpacto(alvoAtingido);
            
            // Efeito de explosão mais dramático
            CriarEfeitoExplosao();
            
            // Screen shake mais intenso
            CameraShake cameraShake = Camera.main?.GetComponent<CameraShake>();
            if (cameraShake != null)
            {
                cameraShake.Shake(0.3f, 0.5f);
            }
        }

        /// <summary>
        /// Cria efeito de explosão
        /// </summary>
        private void CriarEfeitoExplosao()
        {
            if (efeitoImpacto != null)
            {
                GameObject explosao = Instantiate(efeitoImpacto, transform.position, Quaternion.identity);
                
                // Ajusta escala baseada no raio de explosão
                explosao.transform.localScale = Vector3.one * (raioExplosao / 1.5f);
                
                // Configura partículas se disponível
                ParticleSystem particulas = explosao.GetComponent<ParticleSystem>();
                if (particulas != null)
                {
                    var main = particulas.main;
                    main.startSize = raioExplosao * 0.3f;
                    main.startLifetime = 2f;
                    
                    var shape = particulas.shape;
                    shape.radius = raioExplosao;
                }
                
                Destroy(explosao, 3f);
            }
        }

        protected override void ConfigurarComponentes()
        {
            base.ConfigurarComponentes();
            
            // Configurações específicas do projétil de canhão
            if (rastro != null)
            {
                rastro.time = 1f;
                rastro.startWidth = 0.2f;
                rastro.endWidth = 0.1f;
                rastro.material = new Material(Shader.Find("Sprites/Default"));
                rastro.endColor = Color.orange;
            }
        }

        /// <summary>
        /// Define o raio de explosão
        /// </summary>
        public void DefinirRaioExplosao(float novoRaio)
        {
            raioExplosao = Mathf.Max(0.1f, novoRaio);
        }

        /// <summary>
        /// Define se causa dano em área
        /// </summary>
        public void DefinirDanoEmArea(bool ativar)
        {
            danoEmArea = ativar;
        }

        /// <summary>
        /// Define a altura da trajetória
        /// </summary>
        public void DefinirAlturaTrajetoria(float novaAltura)
        {
            alturaTrajetoria = Mathf.Max(0f, novaAltura);
        }

        /// <summary>
        /// Define o multiplicador de dano em área
        /// </summary>
        public void DefinirMultiplicadorDanoArea(float novoMultiplicador)
        {
            multiplicadorDanoArea = Mathf.Clamp01(novoMultiplicador);
        }

        public override string ObterInformacoes()
        {
            return base.ObterInformacoes() + 
                   $"\nRaio Explosão: {raioExplosao:F1}\n" +
                   $"Altura Trajetória: {alturaTrajetoria:F1}\n" +
                   $"Dano em Área: {(danoEmArea ? "Sim" : "Não")}\n" +
                   $"Progresso: {progressoTrajetoria * 100:F0}%";
        }

        protected override void OnDrawGizmosSelected()
        {
            base.OnDrawGizmosSelected();
            
            // Desenha raio de explosão
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, raioExplosao);
            
            // Desenha trajetória parabólica
            if (mostrarTrajetoria && usandoTrajetoriaParabolica)
            {
                Gizmos.color = Color.yellow;
                Vector3 posicaoAnterior = posicaoInicial;
                
                for (float t = 0.1f; t <= 1f; t += 0.1f)
                {
                    Vector3 posicaoHorizontal = Vector3.Lerp(posicaoInicial, posicaoAlvo, t);
                    float altura = curvaTrajetoria.Evaluate(t) * alturaTrajetoria;
                    Vector3 posicaoTrajetoria = posicaoHorizontal + Vector3.up * altura;
                    
                    Gizmos.DrawLine(posicaoAnterior, posicaoTrajetoria);
                    posicaoAnterior = posicaoTrajetoria;
                }
            }
            
            // Desenha posição alvo
            if (alvo != null)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawWireSphere(posicaoAlvo, 0.3f);
            }
        }
    }
}

