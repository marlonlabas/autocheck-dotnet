using System.Collections.Generic;
using AutoCheck.ConsoleApp.Models;

namespace AutoCheck.ConsoleApp.Services
{
    public class MotorVistoria
    {
        public int CalcularPontuacaoObtida(List<ItemVistoria> itens)
        {
            int pontuacaoTotal = 0;

            foreach (ItemVistoria item in itens)
            {
                if (item.Status == "BOM")
                {
                    pontuacaoTotal = pontuacaoTotal + 10;
                }
                else if (item.Status == "REGULAR")
                {
                    pontuacaoTotal = pontuacaoTotal + 5;
                }
                else if (item.Status == "RUIM")
                {
                    pontuacaoTotal = pontuacaoTotal + 0;
                }
            }

            return pontuacaoTotal;
        }

        public int CalcularPontuacaoMaxima(List<ItemVistoria> itens)
        {
            return itens.Count * 10;
        }

        public double CalcularPercentual(int pontuacaoObtida, int pontuacaoMaxima)
        {
            double percentual = (double)pontuacaoObtida / (double)pontuacaoMaxima * 100;
            return percentual;
        }

        public string ClassificarVeiculo(double percentual)
        {
            string classificacao;

            if (percentual >= 90)
            {
                classificacao = "Aprovado com Excelência";
            }
            else if (percentual >= 60)
            {
                classificacao = "Aprovado com Apontamentos";
            }
            else
            {
                classificacao = "Reprovado na Vistoria";
            }

            return classificacao;
        }
    }
}