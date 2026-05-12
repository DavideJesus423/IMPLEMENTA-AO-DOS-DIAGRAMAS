using System;

class Pedido
{
    public Usuario Comprador;
    public Produto Produto;
    public string Status;

    public Pedido(Usuario comprador, Produto produto)
    {
        Comprador = comprador;
        Produto = produto;
        Status = "Aguardando Pagamento";
    }

    public void AcessarCarrinho()
    {
        Console.WriteLine("Carrinho acessado");
    }

    public void ConfirmarEndereco()
    {
        Console.WriteLine("Endereço confirmado");
    }

    public void GerarPix()
    {
        Console.WriteLine("PIX gerado: PIX123456");
    }

    public void ConfirmarPagamento()
    {
        Status = "Pagamento Aprovado";
        Console.WriteLine("Pagamento aprovado pelo Mercado Pago");
    }

    public void NotificarVendedor()
    {
        Status = "Em Separação";
        Console.WriteLine("Vendedor notificado para separar o produto");
    }
}