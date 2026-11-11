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

    // Valores possíveis de Produto.Condicao.
    public static class CondicaoProduto
    {
        public static readonly string[] Todas = { "Novo", "Usado", "Lacrado" };
    }
}
