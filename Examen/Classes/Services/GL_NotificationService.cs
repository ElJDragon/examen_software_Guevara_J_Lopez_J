using Examen.Interfaces;

namespace Examen.Classes.Services;

public class GL_NotificationService
{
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
