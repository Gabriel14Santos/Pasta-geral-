using beew4y.BPA.Task;
using Newtonsoft.Json;
using PatchProduto;
using System;


namespace Teste
{
    class Program
    {
        static void Main(string[] args)
        {
            PostPedVenda api = new PostPedVenda();
            
            //Dominio teste 
            //api.Dominio = "https://alvoerp.biovittare.com.br:2083/api/";

            //Dominio Prod 
            api.Dominio = "https://alvoerp.biovittare.com.br:2053/api/";
            api.Url = "PedVenda/InserirAlterarPedido";
            //Aqui 1.01 TESTE 
           // api.Token = "1mznsT0d1AS+9RPmkVzzZD0dzJhvTpzv41ZBWH1v+tkxb4coWWiWSSOBdb+Mh1+a8MvyUhzoR9QcDZ6kbppNUV49KOxy1q4fqLs2qFVsrEgP/v/Xhol3zzrWzeNXoNK30+KL9fMMNeCxuSl8lWi3gwBh39CT7+6Vy4GmxK+qvyyG3tvuJx3XLE5j1Eby7NKtxddD5KhIcEbiObfptbtrlkrQVyDV+IoFmTIIs9tIpiXXsY9AkZ76kxt59dyRqZrh5/ehgww20KyGLhfWJBy+iFuzZ30gGK9UUTG8lGvvu4XJ1P2fGwlpe9mXFD0CsxtnRKabQPmmG2FRWdGMnhCPZzDPio1E9QFyLp6ovmNP6eR1iVKKRpaUS8VDeD3FjmvxMXEic/sukJtUNX5hA6dFcclCyL/UskMMwN8H94D/lAhg7+ZZ6tE/Wsm88GpfE0mda587DW5Sficmjs/cTWygoY6w+uSI+wSvM/ArIMmoL+fD85MfkHbw6xdIAIqR7gjt";
           //Aqui 1.02 TESTE 
             api.Token =  "otiH56/wGLZgIMb/huQZU78C48UtY+hkO2G/c9md4yK8UAKhQDcaqiupvPSB/jkWjDhZ1aQXNcHOmNLU/xclGLOPe+G+jXW4h/OwFlvZP0mAW1kskzG46C5cpjAzB0GkQcvkZQkLEU6ix96lnjCKn3o1p6wW5saX4MPz+KeXwlV65MFHB4diLjGnlUbk275yoGU3GVFclw+nXrpU1y6Tx7xS9XB9j0cQWLxKuvCZPyfudYicg7QcPiP0vjL4hinHS7SmCgrcxLFouIlpI2Pvig++Etf2Ud0LsAa+4j+A7z4EVYEKUJlVH1Prr8zqQOqeaPsRjOJIp3pSNf48HjWA8cvTr0pfmo+n4Qa3spSHZfoXKt/WPR5oJHamCPLF+CyHYvwbVKyRMCeH4AY7IUKXtuq8pyQvgeqxkoEVgTm2wDleRa6C65k3jjsscP1OA/pdP5ZmxsoW0pDRlbuc98pNSB900NtdAtTNHfeI+tC/9SphJIz5L/ZeQ8O8cRvqnZbi";


            //Aqui 1.01 Prod
            // api.Token = "kg3+fU5lRf2j8WvtVBrt9Xq4m3GSi/54A/our8Isq9L4XRp2KV65CpVQVqmlBXxMmliDl6LNic4ol0bu4Ktf1OtOc2mGG8dQLuZ158dDgTf53hoQBc6Av4Uokecgsz4MOUzX/NYYPM1LYw1gXYlInzHUSy8OwZ5DWhxsvc1Io7HTsGBWrsalrJ5SG+Enj8Y1+69qQ5DlMHnMVX+J2vvXDuj7P9hSYtEvACPaXBtVEYe/ws5LStCPxOMigAXT2ZnDZ+/LUYhUJpWog8UFb8mJkqssM2Wm33dQvsm5WBIZxp24ApHjuoQamrDG0ssSePin9DcdX0oOTOvFoyN3pHYw43UO++ruv0Kp5ngsRvx/lRwqVZgNfsTbrmmnIEj+WVJPVRyuUrzgAAI2earEPKTOtgMmW6XNYBPmfIIXC/Z0BPpfvwwlLCudiFMKVkAz+2gnPJgp3hS/Gij/clPuSAZdmg==";

            //Aqui 1.02 Prod
             api.Token = "GGK96HHnCHV7BUV2F4g9KN/pHPt8w0AHr5UZD78OsXNxfLR9oy1OW6+/HBs/wjITz9Nl72icKMFOr3KRExnG2bfMT06Chb5e4qtsTFVtSDXeKFlqfEPpfAvJ9NOWM56+Bt7ZSwk2qkIwsnHmK3NVZqFKGMpB4wSufrrt6A9EDqEDLIwpy1Qzjt3M+6707dBgjgMoPrRvvNCM43S+/OggG6BCm81YSh/4b9pQKjEPhh5tyQP9pUQujO6gI4ofUXRJFQI80YAJRz2XxSZvICOebgoUfGILzS/Ej4j7pvqoRx6/t4lHSluRMv8URNvdlo4TEKVhgQBw4tTRcHeloxp4dy5FiagPtRAIVgx9IONIm6m1gRChb1v4WSLRrEc0PFOsPMfaDejiRede+H3El3d9PTqlH6c7COhg8usNJlAXOOAk6fFh4JLFHFH0mQxpBK+Sl03KRMRICmafzW00SyJh6g==";

            //api.Base = "Alvo_ERP_Teste";
            api.Base = "Alvo_ERP";
            api.JsonInfAdicionais = @" {

""CODIGOENTIDADE"": ""0000005"",
    ""CODIGO_GERAL"": ""100583156"",
    ""ENDFAT"": ""False"",
    ""CODENTRANS"": ""frenet_03220"",
""CODENTRANSDEFAULT"": ""frenet_03220"",
    ""TIPOPJPF"": ""Física"",
    ""DATA"": ""2026-02-23 15:03:36"",
    ""DESCENTREGA"": ""1021 - Loggi (de 11 a 13 dias úteis)"",
    ""METPAGAMENTO"": ""cc"",
    ""QUANTPARCELAS"": ""5"",
    ""DESCPAGAMENTO"": null,
    ""FRETE"": ""0"",
    ""NOMESHOP"": ""Janaina Sousa"",
    ""EMPRESAPROCESSO"": ""JB"",
    ""VALOR_TOTAL"": ""246.1"",
    ""TOTAL_DESCONTO"": ""0"",
    ""CUPOM"": ""0"",
    ""DOMINIO"": ""https://biovittare2.cammino.digital/"",
    ""token"": ""eyJraWQiOiIzIiwiYWxnIjoiSFMyNTYifQ.eyJ1aWQiOjE2LCJ1dHlwaWQiOjIsImlhdCI6MTc3MTg3MjE0NSwiZXhwIjoxNzcxODc1NzQ1fQ.UGJTmq30W4kPJO4SaKm48YL7RjoBCg4wDUzZ27Y79mI"",
    ""GUID"": ""d3d1e028-80cb-4a50-9066-80085cf0967a"",
    ""EMPCOD"": ""1.02"",
    ""entrega_obs"": ""1f30a2c7-08ca-47f1-94dc-4764524afd27"",
    ""order_items"": [{
            ""item_id"": ""54949"",
            ""product_id"": ""4051"",
            ""sku"": ""3461"",
            ""sabor"": """",
            ""name"": ""Vitamina D3 50.000 UI 12 Cápsulas Oleosas"",
            ""qty_ordered"": ""1"",
            ""price"": ""38"",
            ""base_price"": ""38"",
            ""original_price"": ""38"",
            ""base_original_price"": ""38"",
            ""tax_percent"": ""0"",
            ""discount_amount"": ""0"",
            ""base_discount_amount"": ""0"",
            ""row_total"": ""38"",
            ""base_price_incl_tax"": ""38"",
            ""row_total_incl_tax"": ""38"",
            ""base_row_total_incl_tax"": ""38"",
            ""product_option"": null
        }, {
            ""item_id"": ""54950"",
            ""product_id"": ""3293"",
            ""sku"": ""1342"",
            ""sabor"": """",
            ""name"": ""Metilcobalamina (Vitamina B12) 1mg  Sublingual Gotas 15ml"",
            ""qty_ordered"": ""1"",
            ""price"": ""35.9"",
            ""base_price"": ""35.9"",
            ""original_price"": ""39.9"",
            ""base_original_price"": ""39.9"",
            ""tax_percent"": ""0"",
            ""discount_amount"": ""0"",
            ""base_discount_amount"": ""0"",
            ""row_total"": ""35.9"",
            ""base_price_incl_tax"": ""35.9"",
            ""row_total_incl_tax"": ""35.9"",
            ""base_row_total_incl_tax"": ""35.9"",
            ""product_option"": null
        }, {
            ""item_id"": ""54951"",
            ""product_id"": ""4221"",
            ""sku"": ""3650"",
            ""sabor"": """",
            ""name"": ""Trans Resveratrol 200mg + PQQ 10mg 30 Cápsulas"",
            ""qty_ordered"": ""1"",
            ""price"": ""72.3"",
            ""base_price"": ""72.3"",
            ""original_price"": ""72.3"",
            ""base_original_price"": ""72.3"",
            ""tax_percent"": ""0"",
            ""discount_amount"": ""0"",
            ""base_discount_amount"": ""0"",
            ""row_total"": ""72.3"",
            ""base_price_incl_tax"": ""72.3"",
            ""row_total_incl_tax"": ""72.3"",
            ""base_row_total_incl_tax"": ""72.3"",
            ""product_option"": null
        }, {
            ""item_id"": ""54952"",
            ""product_id"": ""3261"",
            ""sku"": ""591"",
            ""sabor"": """",
            ""name"": ""Saw Palmetto + Pygeum + Urtiga + Licopeno + Selênio 120 Cápsulas"",
            ""qty_ordered"": ""1"",
            ""price"": ""99.9"",
            ""base_price"": ""99.9"",
            ""original_price"": ""99.9"",
            ""base_original_price"": ""99.9"",
            ""tax_percent"": ""0"",
            ""discount_amount"": ""0"",
            ""base_discount_amount"": ""0"",
            ""row_total"": ""99.9"",
            ""base_price_incl_tax"": ""99.9"",
            ""row_total_incl_tax"": ""99.9"",
            ""base_row_total_incl_tax"": ""99.9"",
            ""product_option"": null
        }
    ]
}  
";
            api.Execute(null);
            ///Console.WriteLine(api.Result);
           // Console.WriteLine(api.Message);
        }

    }
}








