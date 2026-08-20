using MyTask.Domain.Interfaces.Entities;

public class Categoria : ICategoria
{
    public int Id { get; set; }
    public required string Nome { get; set; }
    public int Nivel { get; set; }
}