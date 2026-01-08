using System;

class Program
{
    static void Main(string[] args)
    {
        // Exemplos de uso da classe
        CalculadoraRank jogador1 = new CalculadoraRank(5, 2);
        int saldoVitorias1 = 5 - 2; 
        string nivel1 = jogador1.ObterResultado();
        Console.WriteLine($"O Herói tem de saldo de **{saldoVitorias1}** está no nível de **{nivel1}**");
        
        CalculadoraRank jogador2 = new CalculadoraRank(15, 5);
        int saldoVitorias2 = 15 - 5;
        string nivel2 = jogador2.ObterResultado();
        Console.WriteLine($"O Herói tem de saldo de **{saldoVitorias2}** está no nível de **{nivel2}**");
        
        CalculadoraRank jogador3 = new CalculadoraRank(35, 10);
        int saldoVitorias3 = 35 - 10;
        string nivel3 = jogador3.ObterResultado();
        Console.WriteLine($"O Herói tem de saldo de **{saldoVitorias3}** está no nível  **{nivel3}**");
        
        CalculadoraRank jogador4 = new CalculadoraRank(65, 20);
        int saldoVitorias4 = 65 - 20;
        string nivel4 = jogador4.ObterResultado();
        Console.WriteLine($"O Herói tem de saldo de **{saldoVitorias4}** está no nível  **{nivel4}**");
        
        CalculadoraRank jogador5 = new CalculadoraRank(85, 15);
        int saldoVitorias5 = 85 - 15;
        string nivel5 = jogador5.ObterResultado();
        Console.WriteLine($"O Herói tem de saldo de **{saldoVitorias5}** está no nível  **{nivel5}**");
        
        CalculadoraRank jogador6 = new CalculadoraRank(95, 10);
        int saldoVitorias6 = 95 - 10;
        string nivel6 = jogador6.ObterResultado();
        Console.WriteLine($"O Herói tem de saldo de **{saldoVitorias6}** está no nível **{nivel6}**");
        
        CalculadoraRank jogador7 = new CalculadoraRank(120, 30);
        int saldoVitorias7 = 120 - 30;
        string nivel7 = jogador7.ObterResultado();
        Console.WriteLine($"O Herói tem de saldo de **{saldoVitorias7}** está no nível **{nivel7}**");
    }
}