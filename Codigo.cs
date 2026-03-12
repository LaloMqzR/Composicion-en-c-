//Inicio de Codigo Eduardo Marquez Ramirez
using System;

public class Computadora
{
   private Procesador procesador;
   //constructor
   public Computadora()
   {
       procesador = new Procesador();
       procesador.Marca="AMD";
   }
    public void Encender()
    { //Aqui se manda a llamar a la clase encender para que las dos cosas se  puedan mostrar en la consola 
        Console.WriteLine("La computadora esta encendida");
        procesador.MostrarMarca();
    }
}
public class Procesador
{
    //creaciòn de atrbiuto con operadores de acceso
    public string Marca {get; set;}
   
    //Metodo 
    public void MostrarMarca()
     {
     //
     Console.WriteLine($"El procesador es de la marca {Marca}");
     }
}
public class Program
{
    static void Main()
    { //Solo se manda a llamar al metodo encender porque el metodo ya habia mandado a llamar a la clase Procesador mucho antes
       Computadora PC = new Computadora();
       PC.Encender(); 
     
    }
}
