using Examen.Interfaces;

namespace Examen.Classes.Paymethods;

internal class GL_Cash : I_GL_PaymentMethods
{
    internal int _GL_Mount;
    public GL_Cash(int mount)
    {
        mount=_GL_Mount;
    }
    public void pay()
    {
        Console.WriteLine("El montro extra por el pago en efetivo es de: " + 0.0);
        Console.WriteLine("Su pago total es de :" + (_GL_Mount ));
    }
}
