using System.Collections.Generic;

public class Pedido
{
    private long Numero {get => field; set;}
    private DateTime DataEmissao {get => field; set;}
    private string FormaPagamento {get => field; set;}
    private double ValorTotal {get => field; set;} 
    private string Situacao {get => field; set;}
    private List<ItemDePedido> Itens {get => field; set;}
    private Cliente Cliente;
    private Endereco Endereco;

    public Pedido(long Numero, DateTime DataEmissao, string FormaPagamento, double ValorTotal, string Situacao, Cliente Cliente, Endereco Endereco)
    {
        this.Numero = Numero;
        this.DataEmissao = DataEmissao;
        this.FormaPagamento = FormaPagamento;
        this.ValorTotal = ValorTotal;
        this.Situacao = Situacao;
        this.Cliente = Cliente;
        this.Endereco = Endereco;
        this.Itens = new List<ItemDePedido>();
    }

    public void InserirItem(ItemDePedido item)
    {
        if (item != null)
        {
            Itens.Add(item);
            Console.WriteLine("Item adicionado ao pedido com sucesso!");
        }
        else
        {
            Console.WriteLine("Erro: Item inválido!");
        }
    }

    public void MostrarDados()
    {
        Console.WriteLine($"Número do Pedido: {Numero}");
        Console.WriteLine($"Data de Emissão: {DataEmissao}");
        Console.WriteLine($"Forma de Pagamento: {FormaPagamento}");
        Console.WriteLine($"Valor Total: {ValorTotal:C}");
        Console.WriteLine($"Situação: {Situacao}");
        Console.WriteLine($"Itens: {Itens.Count}");
    }
}