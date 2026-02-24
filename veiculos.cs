using System.Collections.Generic;

public class Veiculo
{
    public int Id { get; set; }
    public string Marca { get; set; }
    public string Modelo { get; set; }
    public int Ano { get; set; }
    public decimal Preco { get; set; }
    public bool Disponivel { get; set; }
}

public class LojaVeiculos
{
    public string NomeLoja { get; set; }
    public string Endereco { get; set; }
    public List<Veiculo> Veiculos { get; set; }
}