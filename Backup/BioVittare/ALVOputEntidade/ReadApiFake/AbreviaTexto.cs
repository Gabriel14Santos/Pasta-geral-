using System;
using System.Collections.Generic;
using System.Text;

namespace PostEntidadeAbreviaTexto
{
    public class AbreviaTexto
    {
            public AbreviaTexto(string Endereco)
            {
            string texto = Endereco.ToLower().Replace("professor", "Prof");
            texto = texto.ToLower().Replace("rua", "R");
        }
        //classAlvo.Endereco = classAlvo.Endereco.ToLower().Replace("avenida", "Av");
        //classAlvo.Endereco = classAlvo.Endereco.ToLower().Replace("vereador", "Ver");
        //classAlvo.Endereco = classAlvo.Endereco.ToLower().Replace("doutor", "Dr");
        //classAlvo.Endereco = classAlvo.Endereco.ToLower().Replace("vila", "Vl");
        //classAlvo.Endereco = classAlvo.Endereco.ToLower().Replace("quadra", "Qd");
        //classAlvo.Endereco = classAlvo.Endereco.ToLower().Replace("residencial", "Resid");
        //classAlvo.Endereco = classAlvo.Endereco.ToLower().Replace("presidente", "Pres");
        //classAlvo.Endereco = classAlvo.Endereco.ToLower().Replace("rodovia", "Rod");
        //classAlvo.Endereco = classAlvo.Endereco.Replace("fazenda", "Faz.");
        //                classAlvo.Endereco = classAlvo.Endereco.ToLower().Replace("estrada", "Estr.");
        //classAlvo.Endereco = classAlvo.Endereco.ToLower().Replace("municipal", "Munc.");

    }
}
