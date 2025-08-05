using UnityEngine;
using System.Collections;
using TowerDefense.Core;

namespace TowerDefense.Inimigos
{
    /// <summary>
    /// Inimigo rápido - vida baixa, velocidade alta
    /// </summary>
    public class InimigoRapido : InimigoBase
    {
        [Header("Configurações Específicas do Inimigo Rápido")]
        [SerializeField] private float multiplicadorVelocidade = 1.5f;
        [SerializeField] private bool podeEsquivar = true;
        [SerializeField] private float chanceEsquiva = 0.15f; // 15% de chance
        [SerializeField] private float duracaoEsquiva = 0.3f;
        [SerializeField] private bool podeDarSaltos = true;
        [SerializeField] private float distanciaSalto = 2f;
        [SerializeField] private float cooldownSalto = 3f;
        
        private bool estaEsquivando = false;
        private bool podeSaltar = true;
        private float proximoSalto = 0f;
        private Vector3 velocidadeOriginal;
        private TrailRenderer rastro;

        protected override void Awake()
        {
            base.Awake();
            rastro = GetComponent<TrailRenderer>();
            if (rastro == null)
            {
                rastro = gameObject.AddComponent<TrailRenderer>();
                ConfigurarRastro();
            }
        }

        protected override void Start()
        {
            base.Start();
            
            // Configurações específicas do inimigo rápido
            if (config != null)
            {
                // Aplica multiplicador de velocidade
                config.velocidade *= multiplicadorVelocidade;
                velocidadeOriginal = Vector3.one * config.velocidade;
            }
            
            proximoSalto = Time.time + cooldownSalto;
        }

        protected override void Update()
        {
            base.Update();
            
            // Verifica se pode dar salto
            if (podeDarSaltos && podeSaltar && Time.time >= proximoSalto)
            {
                TentarSalto();
            }
        }

        protected override void MoverNoCaminho()
        {
            if (estaEsquivando) return;
            
            base.MoverNoCaminho();
            
            // Movimento mais errático para inimigos rápidos
            AdicionarMovimentoErratico();
        }

        /// <summary>
        /// Adiciona movimento errático ao inimigo rápido
        /// </summary>
        private void AdicionarMovimentoErratico()
        {
            if (Random.value < 0.1f) // 10% de chance por frame
            {
                Vector3 movimentoAleatorio = new Vector3(
                    Random.Range(-0.5f, 0.5f),
                    Random.Range(-0.5f, 0.5f),
                    0f
                ) * Time.deltaTime;
                
                transform.position += movimentoAleatorio;
            }
        }

        /// <summary>
        /// Tenta realizar um salto
        /// </summary>
        private void TentarSalto()
        {
            if (waypoints == null || waypointAtual >= waypoints.Count) return;
            
            // Verifica se há espaço para saltar
            Vector3 posicaoSalto = transform.position + direcaoMovimento * distanciaSalto;
            
            if (Utils.PosicaoValidaParaTorre(posicaoSalto, 0.3f, LayerMask.GetMask("Obstaculos")))
            {
                StartCoroutine(ExecutarSalto(posicaoSalto));
                proximoSalto = Time.time + cooldownSalto;
            }
        }

        /// <summary>
        /// Executa o salto do inimigo
        /// </summary>
        private IEnumerator ExecutarSalto(Vector3 destino)
        {
            podeSaltar = false;
            Vector3 posicaoInicial = transform.position;
            float tempoSalto = 0.5f;
            float tempoDecorrido = 0f;
            
            // Efeito visual de preparação
            if (spriteRenderer != null)
            {
                spriteRenderer.color = Color.cyan;
            }
            
            yield return new WaitForSeconds(0.1f);
            
            // Executa o salto
            while (tempoDecorrido < tempoSalto)
            {
                float progresso = tempoDecorrido / tempoSalto;
                
                // Movimento parabólico
                Vector3 posicaoAtual = Vector3.Lerp(posicaoInicial, destino, progresso);
                posicaoAtual.y += Mathf.Sin(progresso * Mathf.PI) * 1f; // Altura do salto
                
                transform.position = posicaoAtual;
                
                tempoDecorrido += Time.deltaTime;
                yield return null;
            }
            
            transform.position = destino;
            
            // Restaura cor original
            if (spriteRenderer != null)
            {
                spriteRenderer.color = Color.white;
            }
            
            podeSaltar = true;
            
            // Efeito de pouso
            CriarEfeitoPouso();
        }

        public override void ReceberDano(float dano)
        {
            // Chance de esquivar do ataque
            if (podeEsquivar && !estaEsquivando && Random.value < chanceEsquiva)
            {
                StartCoroutine(ExecutarEsquiva());
                return; // Não recebe dano
            }
            
            base.ReceberDano(dano);
        }

        /// <summary>
        /// Executa manobra de esquiva
        /// </summary>
        private IEnumerator ExecutarEsquiva()
        {
            estaEsquivando = true;
            
            // Efeito visual de esquiva
            if (spriteRenderer != null)
            {
                spriteRenderer.color = Color.yellow;
            }
            
            Vector3 direcaoEsquiva = Perpendicular2D(direcaoMovimento).normalized;
            if (Mathf.Abs(direcaoMovimento.x) > Mathf.Epsilon || Mathf.Abs(direcaoMovimento.y) > Mathf.Epsilon)
            {
                // Perpendicular no plano XY (2D)
                direcaoEsquiva = new Vector3(-direcaoMovimento.y, direcaoMovimento.x, 0f).normalized;
            }
            else
            {
                // Fallback para perpendicular no plano XZ (3D)
                direcaoEsquiva = Vector3.Cross(direcaoMovimento, Vector3.up).normalized;
            }
            Vector3 posicaoEsquiva = transform.position + direcaoEsquiva * 1f;
            
            float tempoEsquiva = duracaoEsquiva;
            float tempoDecorrido = 0f;
            Vector3 posicaoInicial = transform.position;
            
            while (tempoDecorrido < tempoEsquiva)
            {
                float progresso = tempoDecorrido / tempoEsquiva;
                
                if (progresso < 0.5f)
                {
                    // Primeira metade: move para o lado
                    transform.position = Vector3.Lerp(posicaoInicial, posicaoEsquiva, progresso * 2f);
                }
                else
                {
                    // Segunda metade: volta para a posição original
                    transform.position = Vector3.Lerp(posicaoEsquiva, posicaoInicial, (progresso - 0.5f) * 2f);
                }
                
                tempoDecorrido += Time.deltaTime;
                yield return null;
            }
            
            // Restaura cor e estado
            if (spriteRenderer != null)
            {
                spriteRenderer.color = Color.white;
            }
            
            estaEsquivando = false;
            
            if (mostrarDebugInfo)
            {
                Debug.Log($"Inimigo rápido {gameObject.name} esquivou de um ataque!");
            }
        }

        protected override void OnDanoRecebido(float dano)
        {
            base.OnDanoRecebido(dano);
            
            // Aumenta velocidade temporariamente quando recebe dano
            StartCoroutine(AumentarVelocidadeTemporariamente());
        }

        /// <summary>
        /// Aumenta velocidade temporariamente após receber dano
        /// </summary>
        private IEnumerator AumentarVelocidadeTemporariamente()
        {
            if (config != null)
            {
                float velocidadeOriginal = config.velocidade;
                config.velocidade *= 1.3f; // 30% mais rápido
                
                yield return new WaitForSeconds(2f);
                
                config.velocidade = velocidadeOriginal;
            }
        }

        protected override void OnMorte()
        {
            base.OnMorte();
            
            // Inimigos rápidos podem dividir-se em versões menores
            if (Random.value < 0.2f) // 20% de chance
            {
                CriarVersoesMenores();
            }
        }

        protected override void OnWaypointAlcancado(int indiceWaypoint)
        {
            base.OnWaypointAlcancado(indiceWaypoint);
            
            // Inimigos rápidos aceleram a cada waypoint
            if (config != null)
            {
                config.velocidade *= 1.05f; // 5% mais rápido
            }
        }

        /// <summary>
        /// Cria versões menores do inimigo ao morrer
        /// </summary>
        private void CriarVersoesMenores()
        {
            int quantidade = 2;
            
            for (int i = 0; i < quantidade; i++)
            {
                GameObject miniInimigo = Instantiate(gameObject, transform.position, transform.rotation);
                InimigoRapido miniScript = miniInimigo.GetComponent<InimigoRapido>();
                
                if (miniScript != null && miniScript.config != null)
                {
                    // Reduz atributos das versões menores
                    miniScript.config.vidaMaxima *= 0.3f;
                    miniScript.config.velocidade *= 0.8f;
                    miniScript.config.recompensa = Mathf.RoundToInt(miniScript.config.recompensa * 0.2f);
                    miniScript.transform.localScale *= 0.6f;
                    
                    // Define caminho
                    miniScript.DefinirCaminho(waypoints);
                    miniScript.waypointAtual = waypointAtual;
                    
                    // Adiciona offset na posição
                    Vector3 offset = new Vector3(
                        Random.Range(-0.5f, 0.5f),
                        Random.Range(-0.5f, 0.5f),
                        0f
                    );
                    miniScript.transform.position += offset;
                }
            }
        }

        /// <summary>
        /// Cria efeito de pouso após salto
        /// </summary>
        private void CriarEfeitoPouso()
        {
            // Efeito simples de partículas no pouso
            if (config != null && config.efeitoDano != null)
            {
                GameObject efeito = Instantiate(config.efeitoDano, transform.position, Quaternion.identity);
                Destroy(efeito, 1f);
            }
        }

        /// <summary>
        /// Configura o rastro do inimigo rápido
        /// </summary>
        private void ConfigurarRastro()
        {
            if (rastro != null)
            {
                rastro.time = 0.3f;
                rastro.startWidth = 0.1f;
                rastro.endWidth = 0.05f;
                rastro.material = new Material(Shader.Find("Sprites/Default"));
                rastro.endColor = Color.cyan;
            }
        }

        /// <summary>
        /// Define se o inimigo pode esquivar
        /// </summary>
        public void DefinirEsquiva(bool ativar, float novaChance = 0.15f)
        {
            podeEsquivar = ativar;
            chanceEsquiva = Mathf.Clamp01(novaChance);
        }

        /// <summary>
        /// Define se o inimigo pode dar saltos
        /// </summary>
        public void DefinirSaltos(bool ativar, float novaDistancia = 2f)
        {
            podeDarSaltos = ativar;
            distanciaSalto = Mathf.Max(0f, novaDistancia);
        }

        /// <summary>
        /// Obtém informações do inimigo
        /// </summary>
        public string ObterInformacoes()
        {
            if (config == null) return "Configuração não encontrada";
            
            return $"Inimigo Rápido\n" +
                   $"Vida: {VidaAtual:F0}/{VidaMaxima:F0}\n" +
                   $"Velocidade: {Velocidade:F1}\n" +
                   $"Chance Esquiva: {chanceEsquiva * 100:F0}%\n" +
                   $"Pode Saltar: {(podeDarSaltos ? "Sim" : "Não")}\n" +
                   $"Waypoint: {waypointAtual}/{(waypoints?.Count ?? 0)}";
        }

        protected override void OnDrawGizmosSelected()
        {
            base.OnDrawGizmosSelected();

            // Desenha alcance do salto
            if (mostrarDebugInfo && podeDarSaltos)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawWireSphere(transform.position, distanciaSalto);
            }

            // Desenha direção de esquiva
            if (estaEsquivando)
            {
                Gizmos.color = Color.yellow;
                Vector3 direcaoEsquiva = Perpendicular2D(direcaoMovimento).normalized;
                Gizmos.DrawRay(transform.position, direcaoEsquiva);
            }
        }
        /// <summary>
        /// Retorna um vetor perpendicular no plano XY (2D).
        /// </summary>
        private static Vector3 Perpendicular2D(Vector3 v)
        {
            return new Vector3(-v.y, v.x, 0f);
        }
    }
}

