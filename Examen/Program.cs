using Examen.Classes.MessageMethods;
using Examen.Classes.Paymethods;
using Examen.Classes.Services;
using Examen.Interfaces;

namespace Examen;

public class Program
{
    static void Main(string[] args)
    {
        //Interfaz generalMensajes    Aplicacion de Email
        I_GL_MesaggeMethods email = new GL_Email();
        //Interfaz generalPagos        Aplicacion de Cash
        I_GL_PaymentMethods paycash = new GL_Cash(5);
        //
        GL_NotificationService notification = new GL_NotificationService(email,paycash);

        notification.ProcessNotification();

        I_GL_MesaggeMethods sms = new GL_SMS();
        I_GL_PaymentMethods card = new GL_Card(5);
        notification = new GL_NotificationService(sms, card);
        notification.ProcessNotification();

        I_GL_MesaggeMethods wpp = new GL_Whatsapp();
        I_GL_PaymentMethods transfer = new GL_Transfer(5);
        notification = new GL_NotificationService(wpp, transfer);
        notification.ProcessNotification();

    }
}
