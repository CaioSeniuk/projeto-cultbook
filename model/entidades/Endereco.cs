public class Endereco
{
    public string rua;
    public string numero;
    public string complemento;
    public string bairro;
    public string cidade;
    public string estado;
    public string cep;

    public Endereco(string rua, string numero, string complemento, 
                        string bairro, string cidade, string estado, string cep)
    {
        this.rua = rua;
        this.numero = numero;
        this.complemento = complemento;
        this.bairro = bairro;
        this.cidade = cidade;
        this.estado = estado;
        this.cep = cep;
    }

    public void MostrarDados()
    {
        Console.WriteLine($"Rua: {rua}");
        Console.WriteLine($"Número: {numero}");
        Console.WriteLine($"Complemento: {complemento}");
        Console.WriteLine($"Bairro: {bairro}");
        Console.WriteLine($"Cidade: {cidade}");
        Console.WriteLine($"Estado: {estado}");
        Console.WriteLine($"CEP: {cep}");
    }
}