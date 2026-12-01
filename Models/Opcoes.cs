namespace LojaRetro.Models
{
    // Textos fixos usados em vários lugares. Guardar em constantes evita erro de
    // digitação: se escrever StatusPedido.Pgo o compilador avisa; "Pgo" entre aspas, não.

    // Valores possíveis de Pedido.Status.
    public static class StatusPedido
    {
        public const string AguardandoPagamento = "Aguardando pagamento";
        public const string Pago = "Pago";
        public const string Enviado = "Enviado";
        public const string Entregue = "Entregue";
        public const string Cancelado = "Cancelado";

        public static readonly string[] Todos =
            { AguardandoPagamento, Pago, Enviado, Entregue, Cancelado };
    }

    // Valores possíveis de Produto.Raridade (da mais comum à mais rara).
    public static class RaridadeProduto
    {
        public static readonly string[] Todas = { "Comum", "Raro", "Épico", "Lendário" };

        // Texto sem acento/maiúscula para usar em classes CSS: "Épico" -> "epico".
        public static string Css(string? raridade) => raridade switch
        {
            "Raro" => "raro",
            "Épico" => "epico",
            "Lendário" => "lendario",
            _ => "comum"
        };
    }

    // Valores possíveis de Produto.Condicao.
    public static class CondicaoProduto
    {
        public static readonly string[] Todas = { "Novo", "Usado", "Lacrado" };
    }
}
