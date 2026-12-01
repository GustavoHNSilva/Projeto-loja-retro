using LojaRetro.Models;

namespace LojaRetro.Helpers
{
    // Escolhe qual desenho pixelado (sprite) representar cada plataforma/produto.
    // Os desenhos ficam em wwwroot/css/sprites.css (gerado por ferramentas/gerar_sprites.py).
    public static class SpritesLoja
    {
        // Desenho e "época" de cada plataforma conhecida.
        private static readonly Dictionary<string, (string Sprite, string Era)> Consoles = new()
        {
            ["Master System"] = ("mastersystem", "8 BITS · 1986"),
            ["Game Boy"] = ("gameboy", "8 BITS · 1989"),
            ["Mega Drive"] = ("megadrive", "16 BITS · 1988"),
            ["Super Nintendo"] = ("snes", "16 BITS · 1990"),
            ["PlayStation"] = ("ps", "32 BITS · 1994"),
            ["Nintendo 64"] = ("n64", "64 BITS · 1996")
        };

        // Plataforma nova (criada no painel) que não esteja na lista usa o console genérico.
        public static (string Sprite, string Era) Console(string? plataforma) =>
            plataforma != null && Consoles.TryGetValue(plataforma, out var info) ? info : ("console", "RETRO");

        // Desenho que aparece no lugar da foto quando o produto não tem imagem.
        // Console = o aparelho da plataforma dele; jogo = cartucho; e assim por diante.
        // Precisa de Plataforma e Categoria carregadas (Include) na consulta.
        public static string Produto(Produto produto) => produto.Categoria?.Nome switch
        {
            "Console" => Console(produto.Plataforma?.Nome).Sprite,
            "Jogo" => "cartucho",
            "Acessório" => "controle",
            "Colecionável" => "estrela",
            _ => "cartucho"
        };
    }
}
