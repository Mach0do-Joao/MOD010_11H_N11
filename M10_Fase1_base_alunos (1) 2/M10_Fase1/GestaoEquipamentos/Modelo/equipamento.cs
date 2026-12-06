using System;
using System.Collections.Generic;
using System.Linq;

namespace GestaoEquipamentos.Modelo
{
    public class Equipamento
    {
        public const int ANO_MINIMO_AQUISICAO = 2000;
        private static int proximoId = 1;
        private readonly int id;

        // Campos privados
        private string marca;
        private string modelo;
        private string numeroSerie;
        private string sala;
        private int anoAquisicao;
        private decimal precoCompra;

        // Propriedade só de leitura Id
        public int Id => id;

        // Propriedade pública Marca
        public string Marca
        {
            get { return marca; }
            set
            {
                if (TextoValido(value))
                {
                    marca = value.Trim();
                }
            }
        }

        // Propriedade pública Modelo
        public string Modelo
        {
            get { return modelo; }
            set
            {
                if (TextoValido(value))
                {
                    modelo = value.Trim();
                }
            }
        }

        // Propriedade pública NumeroSerie
        public string NumeroSerie
        {
            get { return numeroSerie; }
            set
            {
                if (NumeroSerieValido(value))
                {
                    numeroSerie = value.Trim().ToUpper();
                }
            }
        }

        // Propriedade pública Sala
        public string Sala
        {
            get { return sala; }
            set
            {
                if (TextoValido(value))
                {
                    sala = value.Trim().ToUpper();
                }
            }
        }

        // Propriedade pública AnoAquisicao
        public int AnoAquisicao
        {
            get { return anoAquisicao; }
            set
            {
                if (AnoValido(value))
                {
                    anoAquisicao = value;
                }
            }
        }

        // Propriedade pública PrecoCompra
        public decimal PrecoCompra
        {
            get => precoCompra;
            set => precoCompra = PrecoValido(value) ? value : precoCompra;
        }

        public Equipamento(string marca, string modelo, string numeroSerie, string sala, int anoAquisicao, decimal precoCompra)
        {
            id = proximoId++;
            Marca = marca;
            Modelo = modelo;
            NumeroSerie = numeroSerie;
            Sala = sala;
            AnoAquisicao = anoAquisicao;
            PrecoCompra = precoCompra;
        }

        public string ObterDescricao()
        {
            return $"#{Id} - {Marca} {Modelo} ({Sala}) - {AnoAquisicao} - {PrecoCompra:0.00} €";
        }

        public static bool TextoValido(string texto)
        {
            return texto != null && texto.Trim().Length >= 2;
        }

        public static bool AnoValido(int ano)
        {
            return ano >= ANO_MINIMO_AQUISICAO && ano <= DateTime.Today.Year;
        }

        public static bool PrecoValido(decimal preco)
        {
            return preco > 0;
        }

        public static bool NumeroSerieValido(string numeroSerie)
        {
            return numeroSerie != null && numeroSerie.Trim().Length >= 5;
        }
    }
}

//Pensa(no caderno): escreve no formulário a linha equipamento.Id = 5;. Que erro aparece? Porque é queo Id não deve ter set?


/* Ao escreveres equipamento.Id = 5; no formulário, aparece o erro de compilação CS0200: a propriedade Equipamento.
Id não pode ser atribuída porque é só de leitura (read-only), uma vez que só tem get.
O Id não deve ter set porque serve como identificador único e automático de cada equipamento (id = proximoId++; no construtor). 
Se pudesse ser alterado fora da classe, podiam surgir IDs repetidos, perder-se a correspondência com o equipamento na lista ou alterar 
a identidade de um registo que continua a ser o mesmo mesmo depois de editado./*