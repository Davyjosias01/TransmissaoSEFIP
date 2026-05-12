using System;
using System.Collections.Generic;
using System.Data;
using TransmissaoSEFIP.ObjectRepository;
using UiPath.Activities.System.Jobs.Coded;
using UiPath.Core;
using UiPath.Core.Activities.Storage;
using UiPath.Excel;
using UiPath.Excel.Activities;
using UiPath.Excel.Activities.API;
using UiPath.Excel.Activities.API.Models;
using UiPath.Orchestrator.Client.Models;
using UiPath.Testing;
using UiPath.Testing.Activities.Api.Models;
using UiPath.Testing.Activities.Models;
using UiPath.Testing.Activities.TestData;
using UiPath.Testing.Activities.TestDataQueues.Enums;
using UiPath.Testing.Enums;
using UiPath.UIAutomationNext.API.Contracts;
using UiPath.UIAutomationNext.API.Models;
using UiPath.UIAutomationNext.Enums;
using System.Text.RegularExpressions;

namespace TransmissaoSEFIP.Data.Helpers {
    public class PhoneHelper {
        public static string ObterPrefixoDDD(string telefone) {
            if (string.IsNullOrWhiteSpace(telefone))
                return string.Empty;

            // Remove tudo que não for número
            string numeros = Regex.Replace(telefone, @"\D", "");

            // Remove código do Brasil, se existir: +55 ou 55
            // Exemplo: +55 (11) 98765-4321
            if (numeros.StartsWith("55") && numeros.Length > 11)
                numeros = numeros.Substring(2);

            // Remove zero inicial, se existir
            // Exemplo: 011987654321
            
            if (numeros.StartsWith("0")) {
                // Caso tenha operadora: 0 + operadora + DDD + número
                // Exemplo: 02111987654321
                if (numeros.Length >= 13)
                    numeros = numeros.Substring(3);
                else
                    numeros = numeros.Substring(1);
            }

        // Retorna os 2 primeiros dígitos como DDD
        return numeros.Length >= 2 ? numeros.Substring(0, 2) : string.Empty;
        
        }
    }
}