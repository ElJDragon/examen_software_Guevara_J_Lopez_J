using Examen.Interfaces;
namespace Examen.Classes.Paymethods;

public class GL_Card : I_GL_PaymentMethods
{
    //1. SRP Repsonsabilidad para pago con tarjeta
    internal int _GL_Mount;
    public GL_Card(int mount)
    {
       _GL_Mount = mount;
    }
    public void pay()
    {

        Console.WriteLine("El montro extra por el pago con tarjeta es de: " + 0.50);
        Console.WriteLine("Su pago total es de :" + (_GL_Mount + 0.50));

    }
}
