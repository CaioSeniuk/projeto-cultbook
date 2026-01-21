public class ItemDePedido
{
    public int qtde {get; set;}
    public double preco {get; set;}
    private Livro livro;

    public ItemDePedido(int qtde, double preco, Livro livro)
    {
        this.qtde = qtde;
        this.preco = preco;
        this.livro = livro;
    }

    public void MostrarDados()
    {
        Console.WriteLine($"Quantidade: {qtde}");
        Console.WriteLine($"Preço: {preco:C}");
        if (livro != null)
        {
            Console.WriteLine($"Livro: {livro.titulo}");
        }
    }
}