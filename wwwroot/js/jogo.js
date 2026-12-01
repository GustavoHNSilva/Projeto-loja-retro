// ============================================================================
// jogo.js - a "gamificação" da LojaRetro (JavaScript puro, sem bibliotecas)
//
//   1. Som 8 bits (opcional, começa DESLIGADO)
//   2. Barra de XP que enche conforme a página rola
//   3. Barra de HP: perde vida quando a tela mostra erros
//   4. Pontos (1UP) e contador de moedas do carrinho
//   5. Moeda que voa até o contador ao adicionar ao carrinho
//   6. Texto "digitando" (diálogo de RPG)
//   7. Código Konami (modo secreto)
//   8. Tela de "CARREGANDO..." ao trocar de página
//   9. Parallax das montanhas
//
// Quem prefere menos movimento (prefers-reduced-motion) não vê as animações.
// ============================================================================
(function () {
    "use strict";

    var reduzirMovimento = window.matchMedia && window.matchMedia("(prefers-reduced-motion: reduce)").matches;

    // Guardar/ler no navegador, sem quebrar se o armazenamento estiver bloqueado.
    function lerLocal(chave) { try { return window.localStorage.getItem(chave); } catch (e) { return null; } }
    function gravarLocal(chave, valor) { try { window.localStorage.setItem(chave, valor); } catch (e) { /* ignora */ } }
    function lerSessao(chave) { try { return window.sessionStorage.getItem(chave); } catch (e) { return null; } }
    function gravarSessao(chave, valor) { try { window.sessionStorage.setItem(chave, valor); } catch (e) { /* ignora */ } }

    function $(seletor, raiz) { return (raiz || document).querySelector(seletor); }
    function $$(seletor, raiz) { return Array.prototype.slice.call((raiz || document).querySelectorAll(seletor)); }
    function zeros(numero, tamanho) { var t = String(numero); while (t.length < tamanho) { t = "0" + t; } return t; }

    // ------------------------------------------------------------------------
    // 1. SOM 8 BITS
    // Os sons são "sintetizados" na hora com ondas quadradas (o timbre dos consoles
    // antigos): não precisa de nenhum arquivo de áudio.
    // O navegador só libera som depois de um clique da pessoa; por isso o som
    // começa desligado e liga pelo botão "SOM" do topo.
    // ------------------------------------------------------------------------
    var Som = (function () {
        var contexto = null;
        var ligado = lerLocal("lr-som") === "1";

        // Cada efeito é uma lista de notas: [frequência em Hz, início em s, duração em s]
        var efeitos = {
            clique: [[660, 0, 0.05]],
            moeda: [[988, 0, 0.07], [1319, 0.07, 0.22]],
            subir: [[523, 0, 0.1], [659, 0.1, 0.1], [784, 0.2, 0.1], [1047, 0.3, 0.3]],
            erro: [[196, 0, 0.12], [147, 0.12, 0.25]],
            ligar: [[784, 0, 0.06], [1047, 0.06, 0.14]],
            konami: [[523, 0, 0.08], [659, 0.08, 0.08], [784, 0.16, 0.08], [1047, 0.24, 0.08], [784, 0.32, 0.08], [1047, 0.4, 0.35]]
        };

        function obterContexto() {
            if (!contexto) {
                var Classe = window.AudioContext || window.webkitAudioContext;
                if (!Classe) { return null; }
                contexto = new Classe();
            }
            if (contexto.state === "suspended") { contexto.resume(); }
            return contexto;
        }

        function nota(frequencia, inicio, duracao) {
            var c = contexto;
            var oscilador = c.createOscillator();
            var volume = c.createGain();
            oscilador.type = "square";
            oscilador.frequency.setValueAtTime(frequencia, c.currentTime + inicio);
            volume.gain.setValueAtTime(0.05, c.currentTime + inicio);
            // O volume cai até quase zero: dá o "plim" curto característico.
            volume.gain.exponentialRampToValueAtTime(0.0001, c.currentTime + inicio + duracao);
            oscilador.connect(volume);
            volume.connect(c.destination);
            oscilador.start(c.currentTime + inicio);
            oscilador.stop(c.currentTime + inicio + duracao + 0.02);
        }

        function tocar(nome) {
            if (!ligado || !efeitos[nome] || !obterContexto()) { return; }
            efeitos[nome].forEach(function (n) { nota(n[0], n[1], n[2]); });
        }

        function atualizarBotao() {
            var botao = $("#som-botao");
            if (!botao) { return; }
            botao.textContent = ligado ? "SOM: ON" : "SOM: OFF";
            botao.setAttribute("aria-pressed", ligado ? "true" : "false");
            botao.setAttribute("aria-label", ligado ? "Desligar efeitos sonoros" : "Ligar efeitos sonoros");
            botao.classList.toggle("ligado", ligado);
        }

        function alternar() {
            ligado = !ligado;
            gravarLocal("lr-som", ligado ? "1" : "0");
            atualizarBotao();
            if (ligado) { obterContexto(); tocar("ligar"); }
        }

        return { tocar: tocar, alternar: alternar, atualizarBotao: atualizarBotao };
    })();
    window.LojaSom = Som; // usado também por outras telas (ex.: Game Over)

    // ------------------------------------------------------------------------
    // Pontuação do topo (1UP). Fica guardada na sessão (some ao fechar o navegador).
    // ------------------------------------------------------------------------
    var pontos = parseInt(lerSessao("lr-pontos") || "0", 10) || 0;
    function mostrarPontos() {
        var visor = $("#hud-pontos");
        if (visor) { visor.textContent = zeros(pontos, 6); }
    }
    function somarPontos(quantos) {
        pontos += quantos;
        gravarSessao("lr-pontos", String(pontos));
        mostrarPontos();
    }

    document.addEventListener("DOMContentLoaded", function () {
        // ---- Botão de som ----
        Som.atualizarBotao();
        var botaoSom = $("#som-botao");
        if (botaoSom) { botaoSom.addEventListener("click", Som.alternar); }

        // ---- Pontos: +5 a cada página aberta ----
        somarPontos(5);

        // ---- Som de clique nos botões e cartões ----
        document.addEventListener("click", function (e) {
            if (e.target.closest && e.target.closest(".btn, .nav-link, .console-cartao, .fase, .produto-cartao, .menu-titulo a")) {
                Som.tocar("clique");
            }
        });

        // ---- Sons pedidos pela página (ex.: "FASE COMPLETA!" toca "subir") ----
        $$("[data-som]").forEach(function (el) {
            setTimeout(function () { Som.tocar(el.getAttribute("data-som")); }, 300);
        });

        iniciarBarraXp();
        iniciarBarraHp();
        iniciarMoedas();
        iniciarDigitando();
        iniciarCarregando();
    });

    // ------------------------------------------------------------------------
    // 2 e 9. Barra de XP (progresso da rolagem) e parallax das montanhas
    // ------------------------------------------------------------------------
    function iniciarBarraXp() {
        var barra = $(".xp i");
        var nivel = $(".xp span");
        var camadas = $$("[data-parallax]");
        var esperando = false;

        function atualizar() {
            esperando = false;
            var rolagem = window.pageYOffset || document.documentElement.scrollTop || 0;
            var total = document.documentElement.scrollHeight - window.innerHeight;
            var pct = total > 0 ? Math.min(1, rolagem / total) : 0;

            if (barra) { barra.style.width = (pct * 100).toFixed(1) + "%"; }
            // O nível vai de 1 a 99 conforme você chega ao fim da página.
            if (nivel) { nivel.textContent = "LV " + zeros(1 + Math.floor(pct * 98), 2); }

            // Parallax: cada camada desliza para o lado numa velocidade diferente.
            if (!reduzirMovimento) {
                camadas.forEach(function (camada) {
                    var fator = parseFloat(camada.getAttribute("data-parallax")) || 0;
                    camada.style.backgroundPositionX = (-rolagem * fator).toFixed(1) + "px";
                });
            }
        }

        window.addEventListener("scroll", function () {
            // requestAnimationFrame: no máximo uma atualização por quadro (rolagem mais leve).
            if (!esperando) { esperando = true; window.requestAnimationFrame(atualizar); }
        }, { passive: true });
        window.addEventListener("resize", atualizar);
        atualizar();
    }

    // ------------------------------------------------------------------------
    // 3. Barra de HP: cada erro na tela custa vida (mínimo de 10%)
    // ------------------------------------------------------------------------
    function iniciarBarraHp() {
        var barra = $("#hud-hp");
        if (!barra) { return; }
        var erros = $$(".alert-danger, .field-validation-error, .validation-summary-errors li").length;
        var vida = Math.max(10, 100 - erros * 25);
        barra.style.width = vida + "%";
        if (erros > 0) {
            barra.parentNode.classList.add("dano");
            Som.tocar("erro");
        }
    }

    // ------------------------------------------------------------------------
    // 4 e 5. Contador de moedas (itens do carrinho) e a moeda que voa até ele
    // ------------------------------------------------------------------------
    function iniciarMoedas() {
        var contador = $("#hud-moedas");
        if (contador) {
            var atual = parseInt(contador.textContent, 10) || 0;
            var anterior = parseInt(lerSessao("lr-moedas") || String(atual), 10) || 0;
            gravarSessao("lr-moedas", String(atual));

            // Se o carrinho cresceu desde a última página: o contador "pula" e toca o som da moeda.
            if (atual > anterior && !reduzirMovimento) {
                contador.classList.add("pulo");
                Som.tocar("moeda");
                setTimeout(function () { contador.classList.remove("pulo"); }, 900);
            } else if (atual > anterior) {
                Som.tocar("moeda");
            }
        }

        // "Adicionar ao carrinho": uma moeda voa do botão até o contador e SÓ DEPOIS o formulário é enviado.
        $$('form[action$="/Carrinho/Adicionar"]').forEach(function (formulario) {
            formulario.addEventListener("submit", function (e) {
                var alvo = $("#hud-moeda");
                var botao = formulario.querySelector('[type="submit"]');
                if (reduzirMovimento || !alvo || !botao) { return; } // sem animação: envia normal

                e.preventDefault();
                somarPontos(100);
                Som.tocar("moeda");
                voarMoeda(botao, alvo, function () {
                    mostrarCarregando();
                    formulario.submit(); // submit() direto não dispara este evento de novo
                });
            });
        });
    }

    function voarMoeda(origem, destino, aoTerminar) {
        var de = origem.getBoundingClientRect();
        var para = destino.getBoundingClientRect();
        var moeda = document.createElement("i");
        moeda.className = "sprite sprite-moeda moeda-voando";
        moeda.setAttribute("aria-hidden", "true");
        // Começa no centro do botão...
        moeda.style.left = (de.left + de.width / 2) + "px";
        moeda.style.top = (de.top + de.height / 2) + "px";
        document.body.appendChild(moeda);

        // ...e, no quadro seguinte, vai para o contador (a transição do CSS faz o movimento).
        window.requestAnimationFrame(function () {
            window.requestAnimationFrame(function () {
                moeda.style.left = (para.left + para.width / 2) + "px";
                moeda.style.top = (para.top + para.height / 2) + "px";
                moeda.style.transform = "translate(-50%, -50%) scale(.5)";
            });
        });

        setTimeout(function () {
            moeda.remove();
            aoTerminar();
        }, 650);
    }

    // ------------------------------------------------------------------------
    // 6. Texto "digitando": escreve letra por letra (elementos com data-digitar)
    // ------------------------------------------------------------------------
    function iniciarDigitando() {
        if (reduzirMovimento) { return; }

        $$("[data-digitar]").forEach(function (el) {
            var texto = el.textContent.replace(/\s+/g, " ").trim();
            // Reserva a altura final para a página não "pular" enquanto o texto aparece.
            el.style.minHeight = el.offsetHeight + "px";
            el.setAttribute("aria-label", texto); // leitores de tela leem o texto inteiro de uma vez
            el.textContent = "";
            el.classList.add("digitando");

            var i = 0;
            var relogio = setInterval(function () {
                i++;
                el.textContent = texto.slice(0, i);
                if (i >= texto.length) {
                    clearInterval(relogio);
                    setTimeout(function () { el.classList.remove("digitando"); }, 1200); // some o cursor
                }
            }, 28);
        });
    }

    // ------------------------------------------------------------------------
    // 7. Código Konami: ↑ ↑ ↓ ↓ ← → ← → B A
    // ------------------------------------------------------------------------
    (function () {
        var sequencia = ["arrowup", "arrowup", "arrowdown", "arrowdown", "arrowleft", "arrowright", "arrowleft", "arrowright", "b", "a"];
        var posicao = 0;

        document.addEventListener("keydown", function (e) {
            // Ignora quando a pessoa está digitando num campo.
            var alvo = e.target && e.target.tagName;
            if (alvo === "INPUT" || alvo === "TEXTAREA" || alvo === "SELECT") { return; }

            var tecla = (e.key || "").toLowerCase();
            if (tecla === sequencia[posicao]) {
                posicao++;
                if (posicao === sequencia.length) {
                    posicao = 0;
                    modoSecreto();
                }
            } else {
                posicao = tecla === sequencia[0] ? 1 : 0;
            }
        });

        function modoSecreto() {
            Som.tocar("konami");
            somarPontos(30000);
            document.body.classList.add("modo-secreto");
            avisar("CÓDIGO SECRETO!  +30 VIDAS");

            if (!reduzirMovimento) {
                // Chuva de moedas: 36 moedas caindo, cada uma com posição e atraso diferentes.
                for (var i = 0; i < 36; i++) {
                    var moeda = document.createElement("i");
                    moeda.className = "sprite sprite-moeda moeda-chuva";
                    moeda.setAttribute("aria-hidden", "true");
                    moeda.style.left = (Math.random() * 98) + "vw";
                    moeda.style.animationDelay = (Math.random() * 1.8) + "s";
                    moeda.style.animationDuration = (2.2 + Math.random() * 1.6) + "s";
                    document.body.appendChild(moeda);
                    (function (m) { setTimeout(function () { m.remove(); }, 5200); })(moeda);
                }
            }
            // O modo secreto dura 12 segundos.
            setTimeout(function () { document.body.classList.remove("modo-secreto"); }, 12000);
        }
    })();

    // Aviso rápido no canto da tela (usado pelo código Konami).
    function avisar(mensagem) {
        var aviso = document.createElement("div");
        aviso.className = "aviso-jogo";
        aviso.setAttribute("role", "status");
        aviso.textContent = mensagem;
        document.body.appendChild(aviso);
        setTimeout(function () { aviso.remove(); }, 4000);
    }

    // ------------------------------------------------------------------------
    // 8. Tela de "CARREGANDO..." ao trocar de página (links e formulários)
    // ------------------------------------------------------------------------
    var temporizadorCarregando = null;

    function mostrarCarregando() {
        var tela = $("#carregando");
        if (!tela || reduzirMovimento) { return; }
        // Espera um instante: em páginas rápidas a tela nem chega a aparecer (evita "piscar").
        clearTimeout(temporizadorCarregando);
        temporizadorCarregando = setTimeout(function () { tela.hidden = false; }, 180);
    }
    function esconderCarregando() {
        clearTimeout(temporizadorCarregando);
        var tela = $("#carregando");
        if (tela) { tela.hidden = true; }
    }

    function iniciarCarregando() {
        document.addEventListener("click", function (e) {
            var link = e.target.closest && e.target.closest("a[href]");
            if (!link || e.defaultPrevented) { return; }
            // Só links normais para páginas do próprio site, abrindo na mesma aba.
            if (e.ctrlKey || e.metaKey || e.shiftKey || e.altKey || e.button !== 0) { return; }
            if (link.target && link.target !== "_self") { return; }
            if (link.hasAttribute("download")) { return; }
            var destino = link.getAttribute("href");
            if (!destino || destino.charAt(0) === "#" || /^(mailto:|tel:|javascript:)/i.test(destino)) { return; }
            if (link.origin !== window.location.origin) { return; }
            mostrarCarregando();
        });

        document.addEventListener("submit", function (e) {
            // Se algo cancelou o envio (validação, "tem certeza?"), não mostra a tela.
            setTimeout(function () { if (!e.defaultPrevented) { mostrarCarregando(); } }, 0);
        });

        // Voltar pelo botão do navegador pode mostrar a página do cache com a tela ainda ligada.
        window.addEventListener("pageshow", esconderCarregando);
    }
})();

// ----------------------------------------------------------------------------
// Cabeçalho que some ao rolar para baixo e volta ao rolar para cima
// (o CSS da classe .header-escondido faz o deslize; ele já é "sticky").
// ----------------------------------------------------------------------------
(function () {
    "use strict";
    var cabecalho = document.querySelector("body > header");
    if (!cabecalho) { return; }

    var ultimo = window.pageYOffset;
    var esperando = false;

    function atualizar() {
        esperando = false;
        var atual = Math.max(0, window.pageYOffset); // o "bounce" do celular pode dar valor negativo
        var diferenca = atual - ultimo;
        // Ignora movimentos pequenos (tremida do dedo/roda do mouse).
        if (Math.abs(diferenca) < 6) { return; }
        // Só esconde depois de passar da altura do cabeçalho; no topo ele sempre aparece.
        var esconder = diferenca > 0 && atual > cabecalho.offsetHeight;
        cabecalho.classList.toggle("header-escondido", esconder);
        ultimo = atual;
    }

    window.addEventListener("scroll", function () {
        if (!esperando) { esperando = true; window.requestAnimationFrame(atualizar); }
    }, { passive: true });

    // Com o menu do celular aberto ou o foco dentro do cabeçalho (teclado), ele não pode sumir.
    cabecalho.addEventListener("focusin", function () {
        cabecalho.classList.remove("header-escondido");
    });
})();
