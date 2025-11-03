// List<T> + Condicionais
using System;
using System.Collections.Generic;

// Parte 2 - Básico 

#region 
// 1. Lista de nomes com filtro
// Crie uma List<string> com nomes e exiba apenas os que começam com a letra "A"

// List<string> nomes = new List<string>
// {
//     "Laura",
//     "Bruno",
//     "Amanda",
//     "Aline",
//     "Gabriel",
//     "Eduardo"
// };

// Console.WriteLine("Nomes que começam com a letra A:");

// foreach (string nome in nomes)
// {
//     if (nome.StartsWith("A", StringComparison.OrdinalIgnoreCase))
//     {
//         Console.WriteLine(nome);
//     }
// }
#endregion

#region 
// 2. Adicionar nomes na lista
// Permita que o usuário digite nomes até escrever "sair"
// Só adicione se o nome tiver mais de 2 caracteres

// List<string> nomes = new List<string>();
// string adicionar;

// Console.WriteLine("Digite nomes ou Digite 'sair' para encerrar:");

// while (true)
// {
//     Console.WriteLine("Nome: ");
//     adicionar = Console.ReadLine();

//     if (adicionar.ToLower() == "sair")
//     {
//         break;
//     }
//     if (adicionar.Length > 2)
//     {
//         nomes.Add(adicionar);
//     }
//     else
//     {
//         Console.WriteLine("Nome muito curto. Não foi adicionado.");
//     }
// }

// Console.WriteLine("\nNomes adicionados:");
// foreach (string nome in nomes)
// {
//     Console.WriteLine("- " + nome);
// }
#endregion

#region 
// 3. Buscar nome na lista
// Peça um nome e verifique com .Contains() se ele está na lista
// Mostre uma mensagem adequada com if

// List<string> nomes = new List<string>
//  {
//      "Laura",
//      "Bruno",
//      "Amanda",
//      "Aline",
//      "Gabriel",
//      "Eduardo"
//  };

// Console.WriteLine("Digite um nome para buscar: ");
// string nomePesquisado = Console.ReadLine();

// if (nomes.Contains(nomePesquisado))
// {
//     Console.WriteLine($"O nome '{nomePesquisado}' está na lista."); 
// } else
// {
//     Console.WriteLine($"O nome '{nomePesquisado}' não está lista.");
// }
#endregion

#region 
// 4. Remover nome especifico
// Peça um nome e, se esse nome existir na lista, remova com .remove()
// Caso contrário mostre que o nome não foi encontrado.

// List<string> nomes = new List<string>
// {
//       "Laura",
//       "Bruno",
//       "Amanda",
//       "Aline",
//       "Gabriel",
//       "Eduardo"
// };

// Console.WriteLine("Digite o nome que deseja remover: ");
// string removerNome = Console.ReadLine();

// if (nomes.Contains(removerNome))
// {
//     nomes.Remove(removerNome);
//     Console.WriteLine($"O nome '{removerNome}' foi removido da lista com sucesso.");
// }
// else
// {
//     Console.WriteLine($"O nome '{removerNome}' não foi encontrado na lista");
// }

// Console.WriteLine("\nLista atual:");
// foreach (string nome in nomes)
// {
//     Console.WriteLine("- " + nome);
// }
#endregion

#region 
// 5. Contar nomes com mais de 5 letras
// Use foreach e if para contar quantos nomes têm mais de 5 letras.

// List<string> nomes = new List<string>
// {
//     "Laura",
//     "Bruno",
//     "Amanda",
//     "Aline",
//     "Gabriel",
//     "Eduardo"
// };

// int contador = 0;

// foreach (string nome in nomes)
// {
//     if (nome.Length > 5)
//     {
//         contador++;
//     }
// }
// Console.WriteLine($"Quantidade de nomes com mais de 5 letras: {contador}");
#endregion

// Parte 2 - Intermediário

#region 
// 6. Notas e média
// Guarde notas usando List<double> e calcule a média
// Mostre "Aprovado" ou "Reprovado" conforme a média.

// List<double> notas = new List<double>
// {
//     7.5,
//     8.0,
//     6.5,
//     9.0,
//     5.5,
//     9.9
// };

// double soma = 0;

// foreach (double nota in notas)
// {
//     soma += nota;
// }

// double media = soma / notas.Count;
// Console.WriteLine($"Média das notas: {media:F1}");

// if (media >= 7.0)
// {
//     Console.WriteLine("Aprovado");
// } else
// {
//     Console.WriteLine("Reprovado");
// }
#endregion

#region 
// 7. Ordenar e mostrar os 3 primeiros nomes
// Use .sort() e exiba os 3 primeiros da lista use if para validar se há pelo menos 3.

//  List<string> nomes = new List<string>
//         {
//             "Laura",
//             "Bruno",
//             "Amanda",
//             "Aline",
//             "Gabriel",
//             "Eduardo"
//         };

// nomes.Sort();

//  if (nomes.Count >= 3)
//    {
//             Console.WriteLine("Os 3 primeiros nomes em ordem:");
//             Console.WriteLine("- " + nomes[0]);
//             Console.WriteLine("- " + nomes[1]);
//             Console.WriteLine("- " + nomes[2]);
//   }
//     else
//   {
//   Console.WriteLine("A lista não tem nomes suficientes.");
// }
#endregion

#region 
// 8. Lista de números pares e impares
// Crie uma lista de inteiros e divida em duas listas: uma de pares e outra de impares. 

// List<int> numeros = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
// List<int> numerosPares = new List<int>();
// List<int> numerosImpares = new List<int>();

// foreach (int numero in numeros)
// {
//     if (numero % 2 == 0)
//     {
//          numerosPares.Add(numero);
//     }  else
//     {
//         numerosImpares.Add(numero);
//     }
// }

// Console.WriteLine("Números pares:");
// foreach (int par in numerosPares)
// {
//     Console.Write(par + " ");
// }
// Console.WriteLine("\nNúmeros impares:");
// foreach (int impar in numerosImpares)
// {
//     Console.Write(impar + " ");
// }
#endregion

#region 
// 9. Procurar nomes com uma letra espececifica
// Peça uma letra e use FindAll() para exibir todos os nomes que a contêm.

//  List<string> nomes = new List<string>
//         {
//             "Laura",
//             "Bruno",
//             "Amanda",
//             "Aline",
//             "Gabriel",
//             "Eduardo"
//         };

// Console.WriteLine("Digite uma letra para buscar nos nomes: ");
// string letra = Console.ReadLine();

// if (string.IsNullOrWhiteSpace(letra) || letra.Length != 1)
// {
//     Console.WriteLine("Por favor, digite apenas uma letra.");
//     return;
// }

// List<string> nomesFiltrados = nomes.FindAll(nome => nome.IndexOf(letra, StringComparison.OrdinalIgnoreCase) >= 0);

//  if (nomesFiltrados.Count > 0)
// {
//     Console.WriteLine($"\nNomes que contêm a letra '{letra}':");
//     foreach (string nome in nomesFiltrados)
//     {
//         Console.WriteLine("- " + nome);
//     } 
// } else
// {
//     Console.WriteLine($"\nNenhum nome contém a letra '{letra}'.");
// }
#endregion

#region 
// 10. Remover duplicados da lista
// Crie uma lista com elementos repetidos e remova duplicatas com if e .Contais()

// List<string> nomesOriginais = new List<string>
//         {
//             "Ana",
//             "Bruno",
//             "Carlos",
//             "Ana",
//             "Amanda",
//             "Carlos",
//             "Bruno"
//         };
// List<string> nomesSemDuplicatas = new List<string>();

// foreach (string nome in nomesOriginais)
// {
//     if (!nomesSemDuplicatas.Contains(nome))
//     {
//         nomesSemDuplicatas.Add(nome);
//     }
// }
// Console.WriteLine("Lista sem duplicatas:");
// foreach (string nome in nomesSemDuplicatas)
// {
//     Console.WriteLine("- " + nome);
// }
#endregion

// Parte 2 - Avançado

#region 
// 11. Cadastro de alunos e aprovação
// Crie uma classe Aluno com Nome e Nota
// Armazene em List<Aluno> e mostre apenas os aprovados com if nota >= 7
// class Aluno
// {
//     public string Nome { get; set; }
//     public double Notas { get; set; }
// }
// class Program
// {
//     static void Main()
//     {
//         List<Aluno> alunos = new List<Aluno>
// {
//     new Aluno {Nome = "Aline", Notas = 9.5},
//     new Aluno {Nome = "Bruno", Notas = 6.0},
//     new Aluno {Nome = "Eduardo", Notas = 7.2},
//     new Aluno {Nome = "Laura", Notas = 9.5},
//     new Aluno {Nome = "Carlos", Notas = 5.5}

// };

//         Console.WriteLine("Alunos aprovados:");
//     foreach (Aluno aluno in alunos)
//         {
//             if (aluno.Notas >= 7.0)
//             {
//                 Console.WriteLine($"- {aluno.Nome} (Nota: {aluno.Notas})");
//             }
//         }    
//     }
// }
#endregion

#region 
// 12. Sistema de estoque
// Classe Produto com Nome e Quantidade
// Permita adicionar, remover e listar produtos
// Exiba alerta se Quantidade == 0

// class Produto
// {
//     public string Nome { get; set; }
//     public int Quantidade { get; set; }
// }
// class Program
// {
//     static void Main()
//     {
//         List<Produto> estoque = new List<Produto>();

//         while (true)
//         {
//             Console.WriteLine("\n=== MENU DO ESTOQUE ===");
//             Console.WriteLine("1 - Adicionar produto");
//             Console.WriteLine("2 - Remover produto");
//             Console.WriteLine("3 - Listar produtos");
//             Console.WriteLine("0 - Sair");
//             Console.WriteLine("Escolha uma opção: ");
//             string opcao = Console.ReadLine();

//             if (opcao == "0")
//                 break;

//             switch (opcao)
//             {
//                 case "1":
//                     Console.WriteLine("Nome do produto: ");
//                     string nomeAdicionado = Console.ReadLine();

//                     Console.WriteLine("Quantidade: ");
//                     int quantidadeAdicionada = int.Parse(Console.ReadLine());

//                     estoque.Add(new Produto { Nome = nomeAdicionado, Quantidade = quantidadeAdicionada });
//                     Console.WriteLine("Produto adicionado com sucesso.");
//                     break;

//                 case "2":
//                     Console.WriteLine("Nome do produto a remover: ");
//                     string removerNome = Console.ReadLine();

//                     Produto removerProduto = estoque.Find(p => p.Nome.Equals(removerNome, StringComparison.OrdinalIgnoreCase));

//                     if (removerProduto != null)
//                     {
//                         estoque.Remove(removerProduto);
//                         Console.WriteLine("Produto removido com sucesso.");
//                     }
//                     else
//                     {
//                         Console.WriteLine("Produto não encontrado.");
//                     }
//                     break;

//                 case "3":
//                     Console.WriteLine("\n=== LISTA DE PRODUTOS ===");
//                     foreach (Produto p in estoque)
//                     {
//                         string alerta = p.Quantidade == 0 ? "ESTOQUE ZERADO!" : "";
//                         Console.WriteLine($"- {p.Nome} | Quantidade: {p.Quantidade}{alerta}");
//                     }
//                     break;

//                 default:
//                     Console.WriteLine("Opção inválida.");
//                     break;
//             }
//         }
//         Console.WriteLine("Programa encerrado.");
//     }
// }
#endregion

#region
// 13. Ranking de pontuação
// Guarde pontuações em List<int>, ordene decrescentemente e exiba o top 3
// Use if para evitar erro se houver menos de 3

// List<int> pontuacoes = new List<int> { 40, 85, 92, 78, 36, 10, 80, 100 };

// pontuacoes.Sort();
// pontuacoes.Reverse();

// if (pontuacoes.Count >= 3)
// {
//     Console.WriteLine("Top 3 pontuações:");
//     Console.WriteLine($"1° lugar: {pontuacoes[0]}");
//     Console.WriteLine($"2° lugar: {pontuacoes[1]}");
//     Console.WriteLine($"3° lugar: {pontuacoes[2]}");
// } else
// {
//     Console.WriteLine("Não há pontuações suficientes para formar um ranking");
// }
#endregion

#region 
// 14. Mesclar duas listas de nomes e remover duplicados
// Crie duas listas e una-as
// Se houver nomes repetidos, remova-os

// List<string> primeiraLista = new List<string> { "Aline", "Bruno", "Justin", "Kate", "Camila" };
// List<string> segundaLista = new List<string> { "Laura", "Matthew", "Adam", "Kate", "Bruno" };

// List<string> listaFinal = new List<string>();
// foreach (string nome in primeiraLista)
// {
//     if (!listaFinal.Contains(nome))
//     {
//         listaFinal.Add(nome);
//     }

//     foreach (string nome2 in segundaLista)
//     {
//         if (!listaFinal.Contains(nome2))
//         {
//             listaFinal.Add(nome2);
//         }
//     }
// }
//  Console.WriteLine("Lista mesclada sem duplicatas:");
//     foreach(string nome3 in listaFinal)
//     {
//         Console.WriteLine("- " + nome3);
//  }
#endregion

#region 
// 15. Agenda simples
// Crie uma lista de compromissos com List<string>
// Permita adicionar, remover e procurar compromissos com if e swtich.

List<string> agenda = new List<string>();

while (true)
{
    Console.WriteLine("\n=== AGENDA ===");
    Console.WriteLine("1 - Adicionar compromisso");
    Console.WriteLine("2 - Remover compromisso");
    Console.WriteLine("3 - Procurar compromisso");
    Console.WriteLine("4 - Listar todos");
    Console.WriteLine("0 - Sair");
    Console.Write("Escolha uma opção: ");

    string? opcao = Console.ReadLine()?.Trim();

    if (opcao == "0")
    {
        Console.WriteLine("Agenda encerrada");
        break;
    }
    switch (opcao)
    {
        case "1":
            Console.WriteLine("Digite o compromisso: ");
            string? novo = Console.ReadLine();
            agenda.Add(novo);
            Console.WriteLine("Compromisso adicionado");
            break;

        case "2":
            Console.WriteLine("Digite o compromisso a remover: ");
            string? remover = Console.ReadLine();

            if (agenda.Contains(remover))
            {
                agenda.Remove(remover);
                Console.WriteLine("Compromisso removido.");
            }
            else
            {
                Console.WriteLine("Compromisso não encontrado.");
            }
            break;

        case "3":
            Console.WriteLine("Digite o compromisso a procurar:");
            string? procurar = Console.ReadLine();

            if (agenda.Contains(procurar))
            {
                Console.WriteLine("Compromisso encontrado.");
            }
            else
            {
                Console.WriteLine("Compromisso não encontrado.");
            }
            break;

        case "4":
            Console.WriteLine("\n=== COMPROMISSOS NA AGENDA ===");

            foreach (string item in agenda)
            {
                Console.WriteLine("- " + item);
            }
            break;
        default:
            Console.WriteLine("Opção inválida.");
            break;
    }
}
#endregion