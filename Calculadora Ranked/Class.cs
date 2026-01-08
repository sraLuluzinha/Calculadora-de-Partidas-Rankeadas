using System;

public class CalculadoraRank
{
    
    public int Vitorias { get; set; }
    public int Derrotas { get; set; }
    public int SaldoVitorias { get; private set; }
    public string Nivel { get; private set; } = "";

    public CalculadoraRank(int vitorias, int derrotas)
    {
        Vitorias = vitorias;
        Derrotas = derrotas;
        CalcularRank();
    }
    
        private void CalcularRank()
        {
            SaldoVitorias = Vitorias - Derrotas;
            
            if (Vitorias < 10)
                Nivel = "Ferro";
            else if (Vitorias <= 20)
                Nivel = "Bronze";
            else if (Vitorias <= 50)
                Nivel = "Prata";
            else if (Vitorias <= 80)
                Nivel = "Ouro";
            else if (Vitorias <= 90)
                Nivel = "Diamante";
            else if (Vitorias <= 100)
                Nivel = "Lendário";
            else
                Nivel = "Imortal";
        }

    public string ObterResultado()
    {
        return Nivel;
    }
}