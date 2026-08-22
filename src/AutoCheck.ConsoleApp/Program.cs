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
            
        }

        static string SolicitarStatusItem(string nomeItem)
        {
           
        }

        static void ExibirRelatorioVistorias(List<Veiculo> vistorias, MotorVistoria motor)
        {
            
        }

        static void ImprimirRelatorioVeiculo(Veiculo veiculo, MotorVistoria motor, int numeroAtual, int totalVistorias)
        {
            
        }
    }
}