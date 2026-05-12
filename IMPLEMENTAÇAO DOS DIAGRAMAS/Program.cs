class Program
{
    static void Main()
    {
        Pedido pedido = new Pedido(
            "Ana",
            "Notebook Gamer"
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