using Examen.Interfaces;

namespace Examen.Classes.Services;

public class GL_MessageManager
    //2. Principio OCP Agregar mas Formatos de mensaje sin afectar los existentes

{
    internal readonly I_GL_MesaggeMethods _MesaggeMethods;
    public GL_MessageManager(I_GL_MesaggeMethods method)
    {
        _MesaggeMethods = method;
    }
    public void ShowMessage()
    {
        _MesaggeMethods.Mesagge();

    }
}
