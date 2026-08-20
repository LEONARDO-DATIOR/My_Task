namespace MyTask.Domain.Interfaces.Entities;

public interface ICategoria
{
    int Id { get; set; }
    string Nome { get; set; }
    int Nivel { get; set; }
}