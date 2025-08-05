using UnityEngine;
using TowerDefense.Projeteis;
using TowerDefense.Core;

namespace TowerDefense.Torres
{
    /// <summary>
    /// Torre de flecha - atira rapidamente com projéteis de baixo dano
    /// </summary>
    public class TorreFlecha : TorreBase
    {
        [Header("Configurações Específicas da Flecha")]
        [SerializeField] private int flechasPorRajada = 1;
        [SerializeField] private float intervaloEntreFlecha = 0.1f;
        [SerializeField] private float precisao = 0.95f; // 0 = impreciso, 1 = perfeito
        [SerializeField] private Transform[] pontosDisparo;
        
        private int flechasDisparadas = 0;
        private bool disparandoRajada = false;
        private Animator animator;

        protected override void Awake()
        {
            base.Awake();
            animator = GetComponent<Animator>();
            
            // Se não há pontos de disparo configurados, usa o ponto padrão
            if (pontosDisparo == null || pontosDisparo.Length == 0)
            {
                pontosDisparo = new Transform[] { pontoDisparo };
            }
        }

        protected override void Start()
        {
            base.Start();
            
            // Configurações específicas da torre de flecha
            if (config != null)
            {
                // Torres de flecha podem ter rajadas configuradas
                flechasPorRajada = Mathf.Max(1, flechasPorRajada);
            }
        }

        protected override void Update()
        {
            base.Update();
            
            // Atualiza animação
            if (animator != null)
            {
                animator.SetBool("DisparandoRajada", disparandoRajada);
                animator.SetBool("TemAlvo", alvoAtual != null);
                animator.SetFloat("TaxaDisparo", TaxaDisparo);
            }
        }

        protected override void Atirar()
        {
            if (disparandoRajada) return;
            
            IniciarRajada();
        }

        private void IniciarRajada()
        {
            disparandoRajada = true;
            flechasDisparadas = 0;
            DispararProximaFlecha();
        }

        private void DispararProximaFlecha()
        {
            if (flechasDisparadas >= flechasPorRajada || alvoAtual == null)
            {
                FinalizarRajada();
                return;
            }

            // Seleciona ponto de disparo (rotaciona entre os pontos disponíveis)
            Transform pontoAtual = pontosDisparo[flechasDisparadas % pontosDisparo.Length];
            
            // Rotaciona para o alvo
            RotacionarParaAlvo();

            // Cria o projétil
            CriarProjetilFlecha(pontoAtual);

            // Reproduz som de disparo
            ReproducirSomDisparo();

            flechasDisparadas++;

            // Agenda próxima flecha se necessário
            if (flechasDisparadas < flechasPorRajada)
            {
                Invoke(nameof(DispararProximaFlecha), intervaloEntreFlecha);
            }
            else
            {
                FinalizarRajada();
            }
        }

        private void CriarProjetilFlecha(Transform pontoDisparoAtual)
        {
            if (config.prefabProjetil == null || alvoAtual == null) return;

            // Calcula posição com imprecisão
            Vector3 posicaoAlvo = CalcularPosicaoComImprecisao(alvoAtual.transform.position);
            
            // Calcula rotação para o alvo
            Vector3 direcao = (posicaoAlvo - pontoDisparoAtual.position).normalized;
            Quaternion rotacao = Quaternion.LookRotation(Vector3.forward, direcao);

            GameObject projetil = Instantiate(config.prefabProjetil, pontoDisparoAtual.position, rotacao);
            ConfigurarProjetil(projetil);
        }

        protected override void ConfigurarProjetil(GameObject projetil)
        {
            // Configura o projétil de flecha
            ProjetilFlecha projetilFlecha = projetil.GetComponent<ProjetilFlecha>();
            if (projetilFlecha != null)
            {
                Vector3 posicaoAlvo = alvoAtual != null ? 
                    CalcularPosicaoComImprecisao(alvoAtual.transform.position) : 
                    transform.position + transform.right;

                projetilFlecha.InicializarProjetil(
                    posicaoAlvo,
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

        private Vector3 CalcularPosicaoComImprecisao(Vector3 posicaoOriginal)
        {
            if (precisao >= 1f) return posicaoOriginal;

            // Adiciona imprecisão baseada na distância e precisão
            float distancia = Utils.CalcularDistancia(transform.position, posicaoOriginal);
            float imprecisaoMaxima = distancia * (1f - precisao) * 0.5f;
            
            Vector3 offset = new Vector3(
                Random.Range(-imprecisaoMaxima, imprecisaoMaxima),
                Random.Range(-imprecisaoMaxima, imprecisaoMaxima),
                0f
            );

            return posicaoOriginal + offset;
        }

        private void FinalizarRajada()
        {
            disparandoRajada = false;
            proximoDisparo = Time.time + config.IntervaloDisparo;
            OnDisparoRealizado();
        }

        protected override bool PodeAtirar()
        {
            return base.PodeAtirar() && !disparandoRajada;
        }

        protected override void RotacionarParaAlvo()
        {
            if (alvoAtual != null)
            {
                // Rotação mais rápida para torres de flecha
                Vector3 direcao = (alvoAtual.transform.position - transform.position).normalized;
                float angulo = Mathf.Atan2(direcao.y, direcao.x) * Mathf.Rad2Deg;
                
                Quaternion rotacaoAlvo = Quaternion.AngleAxis(angulo, Vector3.forward);
                transform.rotation = Quaternion.Slerp(transform.rotation, rotacaoAlvo, Time.deltaTime * 10f);
            }
        }

        protected override void OnAlvoDetectado(GameObject alvo)
        {
            base.OnAlvoDetectado(alvo);
            
            if (mostrarDebugInfo)
            {
                Debug.Log($"Torre de Flecha {gameObject.name} detectou alvo: {alvo.name}");
            }
        }

        protected override void OnDisparoRealizado()
        {
            base.OnDisparoRealizado();
            
            // Efeitos específicos da torre de flecha
            if (mostrarDebugInfo)
            {
                Debug.Log($"Torre de Flecha disparou rajada de {flechasPorRajada} flechas");
            }
        }

        // Método para upgrade da torre
        public void AplicarUpgrade(float multiplicadorDano, float multiplicadorTaxaDisparo, int flechasAdicionais = 0)
        {
            if (config != null)
            {
                config.dano *= multiplicadorDano;
                config.taxaDisparo *= multiplicadorTaxaDisparo;
                flechasPorRajada += flechasAdicionais;
                flechasPorRajada = Mathf.Max(1, flechasPorRajada);
            }
        }

        // Método para melhorar precisão
        public void MelhorarPrecisao(float incremento)
        {
            precisao = Mathf.Clamp01(precisao + incremento);
        }

        // Método para obter informações da torre
        public string ObterInformacoes()
        {
            if (config == null) return "Configuração não encontrada";
            
            return $"Torre de Flecha\n" +
                   $"Dano: {config.dano:F1}\n" +
                   $"Alcance: {config.alcance:F1}\n" +
                   $"Taxa de Disparo: {config.taxaDisparo:F1}/s\n" +
                   $"Flechas por Rajada: {flechasPorRajada}\n" +
                   $"Precisão: {precisao * 100:F0}%\n" +
                   $"Status: {(disparandoRajada ? "Disparando" : "Pronto")}";
        }

        protected override void OnDrawGizmosSelected()
        {
            base.OnDrawGizmosSelected();
            
            // Desenha pontos de disparo
            if (pontosDisparo != null)
            {
                Gizmos.color = Color.green;
                foreach (Transform ponto in pontosDisparo)
                {
                    if (ponto != null)
                    {
                        Gizmos.DrawWireSphere(ponto.position, 0.1f);
                    }
                }
            }

            // Desenha cone de imprecisão
            if (mostrarDebugInfo && alvoAtual != null)
            {
                float distancia = Utils.CalcularDistancia(transform.position, alvoAtual.transform.position);
                float imprecisaoMaxima = distancia * (1f - precisao) * 0.5f;
                
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(alvoAtual.transform.position, imprecisaoMaxima);
            }
        }
    }
}

