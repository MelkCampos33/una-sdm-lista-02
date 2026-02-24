using System.Collections.Generic;

public class Curso
{
    public string Codigo { get; set; }
    public string Nome { get; set; }
    public int DuracaoAnos { get; set; }
}

public class Universidade
{
    public string Nome { get; set; }
    public string Endereco { get; set; }
    public List<Curso> Cursos { get; set; }
}