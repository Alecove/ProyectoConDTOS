using System.Diagnostics;
using Models;

class InvalidIngredientesException1: Exception {
 public InvalidIngredientesException1(string message = ""):base(message) {

 }
}
public class Entrante : Producto {


    public string Ingredientes {get; set;} = "";
    

public Entrante() {} 


public Entrante(  string nombre, double precio, string ingredientes) : base (  nombre, precio) {
    Ingredientes = ingredientes;
   
    if (string.IsNullOrEmpty(ingredientes)) {
        throw new InvalidIngredientesException("Los ingredientes no pueden estar vacios");
    }
}

    public override void MostrarDetalles() {
    Console.WriteLine($"Entrante: {Nombre}, Precio {Precio:C}, Ingredientes {Ingredientes}, ");
    }
}