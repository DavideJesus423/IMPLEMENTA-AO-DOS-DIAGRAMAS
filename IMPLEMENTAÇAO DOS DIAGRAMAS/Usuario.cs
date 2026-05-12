class Program
{
    static void Main()
    {
        Usuario comprador = new Usuario("Ana");

        Produto notebook = new Produto(
            "Notebook Gamer",
            3500
        );

        Pedido pedido = new Pedido(
            comprador,
            notebook
        );

        Console.WriteLine("=== MERCADO LIVRE ===");

        pedido.AcessarCarrinho();

        pedido.ConfirmarEndereco();

        pedido.GerarPix();

        pedido.ConfirmarPagamento();

        pedido.NotificarVendedor();

        Console.WriteLine("Status final: " + pedido.Status);
    }
}