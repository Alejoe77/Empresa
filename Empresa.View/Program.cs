

using Empresa.Entity;

EmpleadoRepository repo = new EmpleadoRepository();

Console.WriteLine("Lista de areas de la empresa");

foreach (var item in repo.AreaSelectAll)
{
    Console.WriteLine($"{item.AreaId}. {item.Nombre} {item.SalarioBase}");
}

