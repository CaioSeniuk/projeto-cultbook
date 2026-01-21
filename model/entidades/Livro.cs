public class Livro
{
    private string isbn {get; set;}
    public string titulo { get => field; set; }
    private string descricao {get; set;}
    private string autor {get; set;}
    private int estoque {get; set;}
    private double preco {get; set;}
    private string figura {get; set;}
    private DateTime dataCadastro {get; set;}
    private string categoria {get; set;}

    public Livro(string isbn, string titulo, string descricao, string autor, int estoque, double preco, string figura, string categoria)
    {
        this.isbn = isbn;
        this.titulo = titulo;
        this.descricao = descricao;
        this.autor = autor;
        this.estoque = estoque;
        this.preco = preco;
        this.figura = figura;
        this.dataCadastro = DateTime.Now;
        this.categoria = categoria;
    }

    public void MostrarDados()
    {
        Console.WriteLine($"ISBN: {isbn}");
        Console.WriteLine($"Título: {titulo}");
        Console.WriteLine($"Descrição: {descricao}");
        Console.WriteLine($"Autor: {autor}");
        Console.WriteLine($"Estoque: {estoque}");
        Console.WriteLine($"Preço: {preco:C}");
        Console.WriteLine($"Figura: {figura}");
        Console.WriteLine($"Data de Cadastro: {dataCadastro}");
        Console.WriteLine($"Categoria: {categoria}");
    }
    
}