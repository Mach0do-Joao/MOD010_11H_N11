using GestaoEquipamentos.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestaoEquipamentos.Logica
{
    // Equipamentos para testar a aplicação sem ter de os escrever à mão
    public static class DadosExemplo
    {
        public static void Carregar(List<Equipamento> lista)
        {
            lista.Add(new Equipamento("HP", "EliteDesk 800 G8","SN-HP800-101", "B10", 2021, 780));
            lista.Add(new Equipamento("Asus", "ExpertCenter D5","SN-DL701-102", "B02", 2023, 690));
            lista.Add(new Equipamento("Canon", "i-SENSYS MF657Cdw","SN-EP520-103", "Sala de Professores", 2022, 420));
            lista.Add(new Equipamento("BenQ", "MW560","SN-BR237-104", "B12", 2020, 540));
            lista.Add(new Equipamento("APC", "Smart-UPS 1500VA", "SN-BR237-196", "B02", 2021, 310));
            lista.Add(new Equipamento("Samsung", "ProXpress M3820DW", "SN-BR237-100", "Biblioteca", 2020, 230));
        }
    }
}