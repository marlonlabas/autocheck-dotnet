using System;
using System.Collections.Generic;
using System.Globalization;
using AutoCheck.ConsoleApp.Models;
using AutoCheck.ConsoleApp.Services;

namespace AutoCheck.ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = new CultureInfo("pt-BR");

            MotorVistoria motor = new MotorVistoria();
            List<Veiculo> vistorias = new List<Veiculo>();

            bool continuarExecutando = true;

            while (continuarExecutando)
            {
                ExibirMenu();
                string opcaoEscolhida = Console.ReadLine();

                if (opcaoEscolhida == "1")
                {
                    RealizarNovaVistoria(vistorias);
                }
                else if (opcaoEscolhida == "2")
                {
                    ExibirRelatorioVistorias(vistorias, motor);
                }
                else if (opcaoEscolhida == "0")
                {
                    continuarExecutando = false;
                    Console.WriteLine("Encerrando o AutoCheck. Até a próxima!");
                }
                else
                {
                    Console.WriteLine("Opção inválida. Tente novamente.");
                }
            }
        }

        static void ExibirMenu()
        {
            Console.WriteLine();
            Console.WriteLine("===================================================================");
            Console.WriteLine("                   AUTOCHECK .NET - MOTOR DE VISTORIA              ");
            Console.WriteLine("===================================================================");
            Console.WriteLine("1 - Realizar Nova Vistoria");
            Console.WriteLine("2 - Exibir Relatório das Vistorias");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha uma opção: ");
        }

        static void RealizarNovaVistoria(List<Veiculo> vistorias)
        {
            Console.WriteLine();
            Console.WriteLine("Qual o tipo de veículo? (1-Carro, 2-Moto, 3-Caminhão)");
            string tipoEscolhido = Console.ReadLine();

            Console.Write("Marca: ");
            string marca = Console.ReadLine();

            Console.Write("Modelo: ");
            string modelo = Console.ReadLine();

            Console.Write("Ano: ");
            int ano = int.Parse(Console.ReadLine());

            Console.Write("Quilometragem: ");
            double quilometragem = double.Parse(Console.ReadLine());

            Veiculo veiculoNovo = null;

            if (tipoEscolhido == "1")
            {
                Console.Write("Quantidade de portas: ");
                int quantidadePortas = int.Parse(Console.ReadLine());
                veiculoNovo = new Carro(marca, modelo, ano, quilometragem, quantidadePortas);
            }
            else if (tipoEscolhido == "2")
            {
                Console.Write("Cilindradas: ");
                int cilindradas = int.Parse(Console.ReadLine());
                veiculoNovo = new Moto(marca, modelo, ano, quilometragem, cilindradas);
            }
            else if (tipoEscolhido == "3")
            {
                Console.Write("Quantidade de eixos: ");
                int quantidadeEixos = int.Parse(Console.ReadLine());
                Console.Write("Capacidade de carga (toneladas): ");
                double capacidadeCarga = double.Parse(Console.ReadLine());
                veiculoNovo = new Caminhao(marca, modelo, ano, quilometragem, quantidadeEixos, capacidadeCarga);
            }
            else
            {
                Console.WriteLine("Tipo inválido. Vistoria cancelada.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("Agora vamos preencher o checklist de vistoria.");

            List<string> checklist = veiculoNovo.ObterChecklistObrigatorio();

            foreach (string nomeItem in checklist)
            {
                string status = SolicitarStatusItem(nomeItem);
                veiculoNovo.AdicionarItemVistoriado(nomeItem, status);
            }

            vistorias.Add(veiculoNovo);

            Console.WriteLine();
            Console.WriteLine("Vistoria registrada com sucesso!");
        }

        static string SolicitarStatusItem(string nomeItem)
        {
            while (true)
            {
                Console.Write($"Status do item '{nomeItem}' (BOM/REGULAR/RUIM): ");
                string status = Console.ReadLine().Trim();

                if (status.Equals("BOM", StringComparison.OrdinalIgnoreCase) || status.Equals("REGULAR", StringComparison.OrdinalIgnoreCase) || status.Equals("RUIM", StringComparison.OrdinalIgnoreCase))
                {
                    return status;
                }
                else
                {
                    Console.WriteLine("Status inválido. Por favor, digite 'BOM', 'REGULAR' ou 'RUIM'.");
                }
            }
        }

        static void ExibirRelatorioVistorias(List<Veiculo> vistorias, MotorVistoria motor)
        {
            Console.WriteLine();

            if (vistorias.Count == 0)
            {
                Console.WriteLine("Nenhuma vistoria realizada até o momento.");
                return;
            }

            Console.WriteLine("===================================================================");
            Console.WriteLine("                   AUTOCHECK .NET - MOTOR DE VISTORIA              ");
            Console.WriteLine("===================================================================");

            int numeroAtual = 1;

            foreach (Veiculo veiculo in vistorias)
            {
                ImprimirRelatorioVeiculo(veiculo, motor, numeroAtual, vistorias.Count);
                numeroAtual = numeroAtual + 1;
            }

            Console.WriteLine("===================================================================");
            Console.WriteLine("                   FIM DO PROCESSAMENTO DE VISTORIAS              ");
            Console.WriteLine("===================================================================");
        }

        static void ImprimirRelatorioVeiculo(Veiculo veiculo, MotorVistoria motor, int numeroAtual, int totalVistorias)
        {
            
        }
    }
}