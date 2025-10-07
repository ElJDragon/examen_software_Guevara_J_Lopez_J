using Examen.Interfaces;

namespace Examen.Classes.Paymethods;

public class GL_Transfer : I_GL_PaymentMethods
{
    internal int _GL_mount;
    public GL_Transfer(int gL_mount)
    {
        _GL_mount = gL_mount;
    }
    public void pay()
    {
        Console.WriteLine("El montro extra por el pago con transferencia es de: "+0.30);
        Console.WriteLine("Su pago total es de :"+(_GL_mount+0.30));
        
    }
}
