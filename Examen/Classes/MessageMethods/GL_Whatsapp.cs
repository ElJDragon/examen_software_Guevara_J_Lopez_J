using Examen.Interfaces;

namespace Examen.Classes.MessageMethods;

internal class GL_Whatsapp : I_GL_MesaggeMethods
{
    //1. SRP
    public void Mesagge()
    {

        Console.WriteLine("REcibido por Whatsapp: " );
    }
}
