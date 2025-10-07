using Examen.Interfaces;

namespace Examen.Classes.Services;

public class GL_MessageManager
{
    internal readonly I_GL_MesaggeMethods _MesaggeMethods;
    public GL_MessageManager(I_GL_MesaggeMethods method)
    {
        method = _MesaggeMethods;
    }
    public void ShowMessage()
    {
        _MesaggeMethods.Mesagge();

    }
}
