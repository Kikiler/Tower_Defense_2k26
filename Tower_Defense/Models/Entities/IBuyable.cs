namespace Tower_Defense.Models.Entities;

public interface IBuyable
{
    public string Name { get; }    // nom affiché dans le shop   
    public int Price { get; }      // prix d'achat, en or
}