using Examen.Interfaces;

namespace Examen.Classes.Services;

public class GL_NotificationService
{   //4. Las clases derivadas siguen funcinando a pesar de ser rremplazada spor la clase padre
    //5. Inyeccion de dependencias aplicando abstracciones en lugar de impleentaciones
    private readonly I_GL_MesaggeMethods _MesaggeMethods;
    private readonly I_GL_PaymentMethods _PaymentMethods;

    public GL_NotificationService(I_GL_MesaggeMethods message,I_GL_PaymentMethods payment)
    {
        _MesaggeMethods = message;
        _PaymentMethods = payment;
    }
    public void ProcessNotification() 
    {
        _MesaggeMethods.Mesagge();
        _PaymentMethods.pay();

    }

}
