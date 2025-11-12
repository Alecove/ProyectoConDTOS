using Models;

public class Combo : Producto {

    public PlatoPrincipal? PlatoPrincipal {get;set;}
    public Bebida? Bebida {get;set;}
    public Entrante? Entrante {get;set;}
    public Postre? Postre {get;set;}
   

public Combo(){}
public Combo(PlatoPrincipal platoPrincipal, Bebida bebida, Entrante entrante, Postre postre): base("Combo especial", 0) {
   PlatoPrincipal = platoPrincipal;
   Bebida = bebida;
   Entrante = entrante;
   Postre = postre;
   Precio = CalcularPrecio();
}

 private double CalcularPrecio() {
    double precio = PlatoPrincipal.Precio + Bebida.Precio + Entrante.Precio + Postre.Precio;
    return precio;
 }

    public override void MostrarDetalles() {
         Console.WriteLine("\n-------Combo------");
         PlatoPrincipal.MostrarDetalles();
         Bebida.MostrarDetalles();
         Entrante.MostrarDetalles();
         Postre.MostrarDetalles();
         Console.WriteLine($"Precio total: {Precio:C}");
        //Console.WriteLine($"Plato principal: {Nombre}, Precio {Precio:C}, Ingredientes {} ");
    }
}