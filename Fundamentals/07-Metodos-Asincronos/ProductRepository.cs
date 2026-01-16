using CsBases.Fundamentals;

public class ProductRepository
{
    public async Task<Product> GetProduct(int id)
    {
        // Obtener de una base de datos, 
        // Una llamada a una API externa 
        // O podria ser de un archivo
        WriteLine("Buscando producto...");
        await Task.Delay(2000); 
        return new Product("Producto Simulado", 500);
    }
    
}