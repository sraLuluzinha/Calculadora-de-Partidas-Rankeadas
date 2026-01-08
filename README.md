# 🎮 Calculadora de Partidas Rankeadas

## 📋 Descrição

Projeto desenvolvido como desafio de código para calcular o saldo de vitórias e classificar o nível de um jogador em partidas ranqueadas. O sistema recebe a quantidade de vitórias e derrotas, calcula o saldo e determina o ranking do jogador.

## 🎯 Objetivo

Criar uma função que recebe como parâmetro a quantidade de vitórias e derrotas de um jogador, calcula o saldo (**vitórias - derrotas**) e retorna o nível do jogador baseado na quantidade de vitórias.

## 🏆 Classificação dos Níveis

| Vitórias    | Nível    |
| ----------- | -------- |
| Menos de 10 | Ferro    |
| 11 a 20     | Bronze   |
| 21 a 50     | Prata    |
| 51 a 80     | Ouro     |
| 81 a 90     | Diamante |
| 91 a 100    | Lendário |
| 101 ou mais | Imortal  |

## 🛠️ Tecnologias Utilizadas

* C#
* .NET

## 💻 Conceitos Aplicados

* ✅ Variáveis
* ✅ Operadores
* ✅ Estruturas de decisão (`if/else`)
* ✅ Funções / Métodos
* ✅ Classes

## 🚀 Como Usar

### 📥 Instalação

Clone o repositório:

```bash
git clone https://github.com/seu-usuario/calculadora-rankeadas.git
```

Navegue até o diretório do projeto:

```bash
cd calculadora-rankeadas
```

Execute o programa:

```bash
dotnet run
```

## 🧪 Exemplo de Uso

```csharp
// Chamando o método CalcularRank
string resultado = CalculadoraRank.CalcularRank(85, 15);
Console.WriteLine(resultado);

// Saída: "O Herói tem de saldo de 70 está no nível de Diamante"
```

## 📊 Exemplos de Saída

```
O Herói tem de saldo de 3 está no nível de Ferro
O Herói tem de saldo de 10 está no nível de Bronze
O Herói tem de saldo de 25 está no nível de Prata
O Herói tem de saldo de 45 está no nível de Ouro
O Herói tem de saldo de 70 está no nível de Diamante
O Herói tem de saldo de 85 está no nível de Lendário
O Herói tem de saldo de 90 está no nível de Imortal
```

## 📝 Estrutura do Projeto

```
calculadora-rankeadas/
│
├── Program.cs   # Arquivo principal com a classe e exemplos
└── README.md    # Documentação do projeto
```

## 🤝 Contribuindo

Contribuições são sempre bem-vindas! Sinta-se à vontade para abrir *issues* ou enviar *pull requests*.


## 👨‍💻 Autor

Desenvolvido como parte do desafio de lógica de programação da **DIO (Digital Innovation One)**.

---

⭐ Se este projeto foi útil para você, considere dar uma estrela no repositório!
