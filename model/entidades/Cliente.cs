using System.Collections.Generic;

public class Cliente
{
    public string nome {get; set;}
    public string login {get; set;}
    public string senha {get; set;}
    public string email {get; set;}
    public string telefone {get; set;}
    private List<Endereco> enderecos;
    private List<Pedido> pedidos;

    public Cliente(string nome, string login, string senha, string email, string telefone)
    {
        this.nome = nome;
        this.login = login;
        this.senha = senha;
        this.email = email;
        this.telefone = telefone;
        this.enderecos = new List<Endereco>();
        this.pedidos = new List<Pedido>();
    }

    public void InserirEndereco(Endereco endereco)
    {
        if (endereco != null)
        {
            enderecos.Add(endereco);
            Console.WriteLine("Endereço adicionado com sucesso!");
        }
        else
        {
            Console.WriteLine("Erro: Endereço inválido!");
        }
    }

    public void InserirPedido(Pedido pedido)
    {
        if (pedido != null)
        {
            pedidos.Add(pedido);
            Console.WriteLine("Pedido adicionado com sucesso!");
        }
        else
        {
            Console.WriteLine("Erro: Pedido inválido!");
        }
    }

    public List<Endereco> ObterEnderecos()
    {
        return enderecos;
    }

    public List<Pedido> ObterPedidos()
    {
        return pedidos;
    }

    public void MostrarDados()
    {
        Console.WriteLine($"Nome: {nome}");
        Console.WriteLine($"Login: {login}");
        Console.WriteLine($"Email: {email}");
        Console.WriteLine($"Telefone: {telefone}");
        Console.WriteLine($"Endereços: {enderecos.Count}");
        Console.WriteLine($"Pedidos: {pedidos.Count}");
    }
}