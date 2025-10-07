using Examen.Interfaces;

namespace Examen.Classes.MessageMethods;

internal class GL_SMS : I_GL_MesaggeMethods
{
    internal string _GL_Message;
    public GL_SMS(string message)
    {
        message = _GL_Message;
    }
    public void Mesagge()
    {
        Console.WriteLine("REcibido por SMS: " + _GL_Message);
    }
}
