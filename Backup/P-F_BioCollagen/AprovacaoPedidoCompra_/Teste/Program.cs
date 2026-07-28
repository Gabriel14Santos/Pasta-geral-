using beew4y.BPA.Task;
using Newtonsoft.Json;
using System;


namespace Teste
{
    class Program
    {
        static void Main(string[] args)
        {
            ALVOEmpISS api = new ALVOEmpISS();
            api.Tipo = "Receber";
            api.Base = "ALVOTESTE_ERP";
            api.JsonAdicionais = @"{    
  ""TIPOVENDACOD"": ""0000001"",
  ""URLCONTRATO"": ""Contrato/ContratoGerarPedidos"",
  ""URLPEDVENDA"": ""PedVenda/InserirAlterarPedido"",
""TOKENMARILIA"":""WObmRBrxAW2yA2v4DceMkoVLFcEzfKN0p3lkUk59RLZ7bhHbmu0HyvQ1pz99AAZP5pEE/P+a4p+JbK6XUBkGzZ25ZCHutVoKiczfr7NmxrcurKOqF/CPFRMX9gwr7Kw4+g2z68zwdHrWnD0eBAz3bCRHPqaFakXLghveKJsC3GIeABCdxVwgAaRJAZc77yFsUS/GQrmw+TCRPvdS0IrpqNTg1SOxEbIuwzlTB/0lG1D9tbWL8W8wpgUrblBKDYUUav3j1sNCeP8Z4GMAhOrxvcFOsw6rjGr4tnLpdpsVrNsm6eT8yugTrCKOW4EgvVGlN2JMBYt5ukDuE2f8lXtsR4ns/nyV67lqVjUBgxkF+K0rIJVPuFXeldUV/H2rP7uMBztkH1M0Z9cqokYWXkx+MCf8eEgjQicQa0/SKNPctgezfUEJCYX4SQw/Em9p7/3wDnYuEEjfEH8t5oRsJFh9zec0e98FVL+Zsbl6zIEhyaE="",
""TOKENGARCA"":""3hRILJY0e/DnlzC6QMuqT0lidhKBl3QxF3/hxKLFjTVMWVELdiaa05Oa0qiLBeUdVrwdzkb7BBwrk2hVRnp+eFho77zy3cEwi5QER/YhTW5uAwALZ6AgAuKXlG3/BkvRDhGpU1d0l5vclf+Di/9EvQ9bUCCDwdGWHHl4wy+M8uuBSd2PE7xGB2ztXP6Q6AkgqID0ZmHVVKS3A+1b3pOYijSyOhtT7ELyB5qlrQBrI4o1EAAbvfEETpAkNI2xyddN/Cl6TV2qLVDotK5wsORoMBRD4wYIS2hN0SP1cpeNoiAiONcXbnSZQ+aGPz/Hcs0nSQaWrcEV4alANXYMK2szYiV7obQO4OE0xDodXGmA7PVeigecbnR0BrJ2M+uBAl+MxxyvGpH6CdLko8vu7DN3ByceX0rRh5tG6jaiMbAOAfuHLRGDVFsiTTlQ+7bn1Becfly+e9RsJolbbHDmer66QA=="",
""TOKENVTCMARILIA"":""50UpENkUn8pcb2ZmkAu7TkDBqL2QrNlDr8SzUNzNbC5fMFOndNXnvL0rVZie4NptO4KzNGA9EaZRQCHYlEE2VUe3mSfiZQZjizZlHxY1n73J3OUxtG2iqUJ4lq1HP1SrU8k6yjpBOdr9qdToRPxJKqsljXv+YNxgYZz4HE5zEfL5NIyg7isRtq+nYlbgk8jsxv6SXv5g+sQzZNKeuL/7chbh/fY902f6FiSas5CuFf/+gtPDzOthiKSfnl1N+tFeqkZ5+GXiusPzvIoKxTovelOJveOHgjjqL7XMbxDAJNFwR32Vd0afuw3YrUP8emUCX3qfx2548pwN9PqQzs2XMhIxgXYzCiomql/s+LsHm2RtnSSKqoAry9bejO4EnNgE4MseoHWgOFKM4nJM0jfsK+8hiHcWiruGyDA5ERrpDteOdR0N1289OM7qQw4r4UPCeesAtv41W3cQk26I4mqsLoP5PqQvuR8G8b8bYWayhXM="",
""TOKENPOMPEIA"":""IVSlACyxmFLoDHYsJ0AUcyZKLiTO9vNtU9I9PemAz67+wYQtvf51/8Frt7shYh3NPk0VEfAieLYvVROqZ6IZFkQuVmOo0eKhk1P8Au2OKDecfMAACVvcBpVlm5XuI+23n0v+PK84N63ALtwmSDVZdjPf80yKIZtqNPXZSOI3PE1lup/RTDmMwDehRrllAm70YlF6PIl5OWiSHayxNglyZwBajZNJKsv0ZouEKleqVaoZ2MzK2lklsxEMBXKRpHqemso6gP6pFeR6KWQztp97AboftCGC7DDn5IeYARwyRSlT5s99eCmOBzOPhObbq07stH6YSixdfVn7Cpv2n7IPFhT2vMDabOYiYLKrv3rZ3jvf7fpSoBOgeSMMK2dCQA5eGqX4N7ECrgdS4gfxZ6JXYote1BbaGBdXpI7/fZdpwDHAK+AIOTEKpXmrGeBi1Xiv3TxGm1EOw5Ec3Np20XZVAg=="",
}";
            api.Execute(null);
    
            Console.WriteLine(api.Result);

        }

    }
}


