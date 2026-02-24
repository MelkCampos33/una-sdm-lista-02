using System.Collections.Generic;

public class Loja
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Categoria { get; set; }
    public bool Aberta { get; set; }
}

public class Shopping
{
    public string Nome { get; set; }
    public string Endereco { get; set; }
    public List<Loja> Lojas { get; set; }
}