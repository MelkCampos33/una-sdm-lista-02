using System.Collections.Generic;

public class Livro
{
    public string Isbn { get; set; }
    public string Titulo { get; set; }
    public string Autor { get; set; }
    public int AnoPublicacao { get; set; }
    public bool Disponivel { get; set; }
}

public class Biblioteca
{
    public string BibliotecaNome { get; set; }
    public List<Livro> Livros { get; set; }
}