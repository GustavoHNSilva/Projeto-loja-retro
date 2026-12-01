# Gera o arquivo wwwroot/css/sprites.css a partir de "desenhos" feitos com letras.
#
# Cada sprite (figurinha pixelada) é um mapa de texto: cada letra é um pixel e
# a letra diz a cor (veja CORES abaixo). O ponto "." é transparente.
# O script transforma cada mapa em um SVG minúsculo e o embute direto no CSS
# como "data URI", então o site não precisa de nenhum arquivo de imagem.
#
# Para mudar um desenho: edite o mapa aqui e rode, na pasta do projeto:
#     python ferramentas/gerar_sprites.py

import math
import random
from pathlib import Path

CORES = {
    "R": "#ff4d6d",  # vermelho
    "r": "#b3243f",  # vermelho escuro (sombra)
    "W": "#f4f1de",  # creme (o "branco" do tema)
    "Y": "#ffcf33",  # amarelo moeda
    "O": "#c98300",  # laranja escuro (sombra do amarelo)
    "C": "#38e8ff",  # ciano
    "G": "#b8b5d8",  # cinza claro
    "D": "#6b6799",  # cinza escuro
    "K": "#07061a",  # preto azulado
    "P": "#9b5cff",  # roxo
    "p": "#3d3780",  # roxo apagado (estrelas distantes)
    "M": "#ff5fd2",  # magenta
    "V": "#58f29b",  # verde
    "B": "#c96a2b",  # tijolo
    "L": "#f0a060",  # tijolo (parte clara)
    "N": "#4a2210",  # rejunte do tijolo
    "T": "#8b5a2b",  # rolha
    "A": "#2f6fed",  # azul
    "a": "#1b3f99",  # azul escuro
    "E": "#9bbc0f",  # verde claro (tela de portatil)
    "e": "#306230",  # verde escuro (tela de portatil)
    "F": "#ff8a3d",  # laranja
    "U": "#2b2569",  # montanha distante
    "u": "#1c1850",  # montanha proxima
}

SPRITES = {
    "coracao": """
.RR.RR.
RWRRRRR
RRRRRRr
.RRRRr.
..RRr..
...r...
""",
    "coracao-vazio": """
.DD.DD.
D..D..D
D.....D
.D...D.
..D.D..
...D...
""",
    "moeda": """
..YYYY..
.YWWYYO.
YWYOOYYO
YWYOOYYO
YYYOOYYO
YYYOOYYO
.YYYYOO.
..OOOO..
""",
    "estrela": """
....Y....
....Y....
...YWY...
YYYYWYYYY
.YYYYYYO.
..YYYYO..
..YYYYO..
.YYO.YYO.
.YO...YO.
""",
    "cartucho": """
.GGGGGGGGGG.
.GDGDGDGDDG.
.GGGGGGGGGG.
GWWWWWWWWWWG
GWKKKKKKKKWG
GWKRRRRRRKWG
GWKRWRYYRKWG
GWKRRRRRRKWG
GWKKKKKKKKWG
GWWWWWWWWWWG
GGGGGGGGGGGG
.DDDDDDDDDD.
""",
    "console": """
..............
.GGGGGGGGGGGG.
GGGKKKKKKKKGGD
GGGKKKKKKKKGGD
GGGGGGGGGGGGGD
GRGGGGGGDDGDDD
GGGGGGGGGGGGGD
.DDDDDDDDDDDD.
""",
    "controle": """
.GGGGGGGGGGGG.
GGGGGGGGGGGGGD
GGKGGGGGGGGRGD
GKKKGDDGDDRGGD
GGKGGGGGGRGGGD
GGGGGGGGGGGGGD
.DDDDDDDDDDDD.
""",
    "pocao": """
..TTT..
..GGG..
...G...
..GWG..
.GMMMG.
GMWMMMG
GMMMMMG
GMMMMMG
.GGGGG.
""",
    # ---- consoles (cada um com a cara geral do aparelho da epoca) ----
    "megadrive": """
...KKKKKKKKKKKK...
..KDDDDDDDDDDDDK..
.KDGGGGGGGGGGGGDK.
KDDGKKKKKKKKKKGDDK
KDDGKDDDDDDDDKGDDK
KDDGKKKKKKKKKKGDDK
KDDDGGGGGGGGGGDDDK
KDRRDDDDDDDDDDCCDK
.KKKKKKKKKKKKKKKK.
""",
    "snes": """
.GGGGGGGGGGGGGGGG.
GWWWWWWWWWWWWWWWWG
GWWDDDDDDDDDDDDWWG
GWWDKKKKKKKKKKDWWG
GWWDDDDDDDDDDDDWWG
GWPPWWWWWWWWWWPPWG
GGGGGGGGGGGGGGGGGG
.DDDDDDDDDDDDDDDD.
""",
    "mastersystem": """
.KKKKKKKKKKKKKK.
KDDDDDDDDDDDDDDK
KDKKKKKKKKKKKKDK
KDKDDDDDDDDDDKDK
KDKKKKKKKKKKKKDK
KDDDDDDDDDDDDDDK
KRRDDDDDDDDDDDDK
.KKKKKKKKKKKKKK.
""",
    "n64": """
..KKKKKKKKKKKK..
.KDDDDDDDDDDDDK.
KDDDDDDDDDDDDDDK
KDDGGGGGGGGGGDDK
KDDGKKKKKKKKGDDK
KDDGGGGGGGGGGDDK
KDDDDDDDDDDDDDDK
KDCDDVDDRDDYDDDK
.KKKKKKKKKKKKKK.
""",
    "ps": """
.GGGGGGGGGGGGGG.
GWWWWWWWWWWWWWWG
GWWWGGGGGGGGWWWG
GWWGKKKKKKKKGWWG
GWWWGGGGGGGGWWWG
GWWWWWWWWWWWDDWG
GGGGGGGGGGGGGGGG
.DDDDDDDDDDDDDD.
""",
    "gameboy": """
.GGGGGGGG.
GWWWWWWWWG
GWKKKKKKWG
GWKEEEEKWG
GWKEEEEKWG
GWKEEEEKWG
GWKKKKKKWG
GWWWWWWWWG
GWWKWWWRRG
GWKKKWWRRG
GWWKWWRRWG
GWWWWWWWWG
GWWDDWWDDG
GWWWWWWWWG
.GGGGGGGG.
""",
    # ---- itens de jogo (originais) ----
    "joystick": """
...RRR...
..RRRRR..
..RRRRR..
...RRR...
....G....
....G....
KKKKKKKKK
KDDDDDDDK
KDYDRDCDK
KKKKKKKKK
""",
    "nave": """
.....C.....
....CWC....
....CWC....
...CCWCC...
..CCCCCCC..
.CCRCCCRCC.
CCCCCCCCCCC
C.C.....C.C
....RRR....
""",
    "monstro": """
.P.....P.
.PP...PP.
..PPPPP..
.PPPPPPP.
PPWKPWKPP
PPWWPWWPP
PPPPPPPPP
PPPPPPPPP
P.PP.PP.P
""",
    "bau": """
.OOOOOOOO.
OYYYYYYYYO
OOOOOOOOOO
OYYYKKYYYO
OOOOKKOOOO
OOOOOOOOOO
OYYYYYYYYO
.OOOOOOOO.
""",
    "espada": """
..C..
..C..
..C..
..C..
..W..
..W..
..W..
.YYY.
..R..
..R..
..R..
..O..
""",
    "chave": """
.YYY.....
Y...Y....
Y...YYYYY
Y...Y.Y.Y
.YYY.....
""",
    "bomba": """
......Y..
.....Y...
...DDDD..
..DDDDDD.
.DDGDDDDD
.DDGDDDDD
.DDDDDDDD
..DDDDDD.
...DDDD..
""",
    "nuvem": """
......WWWW..........
....WWWWWWWW...WWW..
..WWWWWWWWWWWWWWWWW.
.WWWWWWWWWWWWWWWWWWW
WWWWWWWWWWWWWWWWWWWW
.WWWWWWWWWWWWWWWWWW.
""",
    "seta": """
Y....
YY...
YYY..
YYYY.
YYY..
YY...
Y....
""",
    "check": """
......K
.....KK
K...KK.
KK.KK..
.KKK...
..K....
""",
    # Azulejo de tijolos: repete lado a lado para formar o "chão" do rodapé.
    "tijolo": """
LLLLLLLNLLLLLLLN
BBBBBBBNBBBBBBBN
BBBBBBBNBBBBBBBN
NNNNNNNNNNNNNNNN
LLLNLLLLLLLNLLLL
BBBNBBBBBBBNBBBB
BBBNBBBBBBBNBBBB
NNNNNNNNNNNNNNNN
""",
}


def gerar_ceu(tamanho=64, estrelas=26):
    """Monta o mapa do céu estrelado: um quadrado vazio com alguns pixels acesos."""
    sorteio = random.Random(1991)  # semente fixa = o céu sai sempre igual
    mapa = [["."] * tamanho for _ in range(tamanho)]
    for _ in range(estrelas):
        x, y = sorteio.randrange(tamanho), sorteio.randrange(tamanho)
        # A maioria das estrelas é apagada; poucas são brilhantes.
        mapa[y][x] = sorteio.choice("pppppppDDWC")
    return "\n".join("".join(linha) for linha in mapa)


def gerar_montanhas(largura, altura, letra, picos, semente):
    """Silhueta de montanhas que EMENDA nas pontas (da para repetir na horizontal).
    Soma de senoides com periodos inteiros: o perfil termina onde comecou."""
    sorteio = random.Random(semente)
    ondas = [(k, sorteio.uniform(0, 6.28), 1.0 / k ** 0.6) for k in picos]
    total = sum(a for _, _, a in ondas)
    linhas = [["."] * largura for _ in range(altura)]
    for x in range(largura):
        valor = sum(a * math.sin(2 * math.pi * k * x / largura + fase) for k, fase, a in ondas) / total
        # valor vai de -1 a 1; vira uma altura entre 25% e 95% do quadro.
        topo = int(altura * (1 - (0.6 + 0.35 * valor)))
        for y in range(max(0, topo), altura):
            linhas[y][x] = letra
    return "\n".join("".join(l) for l in linhas)


def svg_cru(mapa):
    """Igual ao para_svg, mas devolve o SVG puro (para gravar como arquivo)."""
    linhas = mapa.strip("\n").splitlines()
    altura, largura = len(linhas), max(len(l) for l in linhas)
    tracos = {}
    for y, linha in enumerate(linhas):
        x = 0
        while x < len(linha):
            letra = linha[x]
            if letra == ".":
                x += 1
                continue
            inicio = x
            while x < len(linha) and linha[x] == letra:
                x += 1
            tracos.setdefault(letra, []).append(f"M{inicio} {y}h{x - inicio}v1h-{x - inicio}z")
    caminhos = "".join(f"<path fill='{CORES[l]}' d='{''.join(ds)}'/>" for l, ds in tracos.items())
    return (f"<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 {largura} {altura}' "
            f"shape-rendering='crispEdges'>{caminhos}</svg>")


def para_svg(mapa):
    """Converte o mapa de letras em (largura, altura, url-do-svg)."""
    linhas = mapa.strip("\n").splitlines()
    altura, largura = len(linhas), max(len(l) for l in linhas)
    tracos = {}  # cor -> lista de retângulos
    for y, linha in enumerate(linhas):
        x = 0
        while x < len(linha):
            letra = linha[x]
            if letra == ".":
                x += 1
                continue
            inicio = x
            # Junta pixels vizinhos da mesma cor em um retângulo só (SVG menor).
            while x < len(linha) and linha[x] == letra:
                x += 1
            n = x - inicio
            tracos.setdefault(letra, []).append(f"M{inicio} {y}h{n}v1h-{n}z")
    caminhos = "".join(
        f"<path fill='{CORES[letra]}' d='{''.join(ds)}'/>" for letra, ds in tracos.items()
    )
    svg = (
        f"<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 {largura} {altura}' "
        f"shape-rendering='crispEdges'>{caminhos}</svg>"
    )
    # Alguns caracteres precisam ser "escapados" para caber dentro de url("...").
    svg = svg.replace("#", "%23").replace("<", "%3C").replace(">", "%3E")
    return largura, altura, f'url("data:image/svg+xml,{svg}")'


def main():
    sprites = dict(SPRITES)
    sprites["ceu"] = gerar_ceu()
    sprites["montanha-longe"] = gerar_montanhas(96, 28, "U", (1, 2, 5), 7)
    sprites["montanha-perto"] = gerar_montanhas(80, 20, "u", (2, 3, 7), 21)

    variaveis, classes = [], []
    for nome, mapa in sprites.items():
        w, h, url = para_svg(mapa)
        variaveis.append(f"  --spr-{nome}: {url};")
        # --w e --h (em "pixels de jogo") são usados pela classe .sprite no site.css.
        classes.append(
            f".sprite-{nome} {{ --w: {w}; --h: {h}; background-image: var(--spr-{nome}); }}"
        )

    css = (
        "/* ARQUIVO GERADO por ferramentas/gerar_sprites.py - não edite à mão.\n"
        "   Cada variável guarda um desenho pixelado (SVG) embutido no próprio CSS. */\n"
        ":root {\n" + "\n".join(variaveis) + "\n}\n\n" + "\n".join(classes) + "\n"
    )
    destino = Path(__file__).resolve().parent.parent / "wwwroot" / "css" / "sprites.css"
    destino.write_text(css, encoding="utf-8")
    print(f"{len(sprites)} sprites gravados em {destino}")

    # Icone da aba do navegador: o cartucho (wwwroot/img/favicon.svg).
    icone = destino.parent.parent / "img" / "favicon.svg"
    icone.parent.mkdir(exist_ok=True)
    icone.write_text(svg_cru(sprites["cartucho"]), encoding="utf-8")


if __name__ == "__main__":
    main()
