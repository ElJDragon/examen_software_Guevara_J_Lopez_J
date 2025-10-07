using Examen.Interfaces;

namespace Examen.Classes.Services;

public class GL_PayMethodManager
{
    internal readonly I_GL_PaymentMethods _GL_PaymentMethods;
    public GL_PayMethodManager(I_GL_PaymentMethods PayMethod)
    {
        _GL_PaymentMethods = PayMethod;

    }
    public void ShowPayment()
    {
        _GL_PaymentMethods.pay();
    }

}
