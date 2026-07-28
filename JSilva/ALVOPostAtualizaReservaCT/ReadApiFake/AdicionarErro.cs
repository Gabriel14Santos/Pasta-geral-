using PostAtualizaStatus;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassAdicionarErro
{
    public static class AdicionarErro
    {
        public static void adicionarErro(ref bool success, List<ClassErro> listaErroExecution, ClassJson item, string mensagemErro)
        {
            success = true;
            listaErroExecution.Add(new ClassErro
            {
                EmpCod = item?.EmpCod ?? string.Empty,
                ProdCodEstr = item?.ProdCodEstr ?? string.Empty,
                DatafinalOriginal = item?.DataFinal ?? DateTime.MinValue,
                ContratoTipoVigencia = item?.ContratoTipoVigencia ?? string.Empty,
                ContratoStat = item?.ContratoStat ?? string.Empty,
                ContratoNum = item?.ContratoNum ?? string.Empty,
                Id = item?.Id ?? 0,
                prodTipoMidia = item?.prodTipoMidia ?? string.Empty,
                MensagemErro = mensagemErro
            });
        }
    }
}