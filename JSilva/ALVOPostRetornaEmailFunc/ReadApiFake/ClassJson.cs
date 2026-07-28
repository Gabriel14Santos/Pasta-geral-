using Newtonsoft.Json;
using PostAtualizaStatus;
using System;
using System.Collections.Generic;
using System.Text;

namespace PostAtualizaStatus
{
    public class ClassJson
    {
        [JsonProperty("EMPRESA")]
        public string Empresa { get; set; }

        [JsonProperty("DEPARTAMENTOS")]
        public string Departamentos { get; set; }

        [JsonProperty("AGRUPADEPARTAMENTO", DefaultValueHandling = DefaultValueHandling.Populate)]
        public bool AgruDepartamento { get; set; } = false;


    }

 
}
