// lista de tarefas
using System.Globalization;

Console.WriteLine("Lista de Tarefas");

// Criar uma lista de tarefas
List<string> tarefas = new List<string>();

Console.WriteLine("Adicione um nome para a sua lista:");
string nomeLista = Console.ReadLine();

// pedir para o usuário adicionar tarefas
while (true)
{
    Console.WriteLine("1. Adicionar item a lista");
    Console.WriteLine("2. Remover item da lista");
    Console.WriteLine("3. Exibir lista");
    Console.WriteLine("4. Sair");

    switch (Console.ReadLine())
    {
        case "1":
            Console.Clear();
            Console.WriteLine("Adicionar item a lista:");
            string tarefa = Console.ReadLine();
            tarefas.Add(tarefa);
            Console.Clear();
            break;
        case "2":
            Console.Clear();
            if(tarefas.Count == 0)
            {
                Console.WriteLine("Lista vazia! Adicione uma tarefa antes de remover.");
                break;
            }
            Console.WriteLine("Remover item da lista:");
            String tarefaRemover = Console.ReadLine();
            if (!tarefas.Contains(tarefaRemover))
            {
                Console.Clear();
                Console.WriteLine("Tarefa não encontrada!");
            }
            tarefas.Remove(tarefaRemover);
            Console.Clear();
            Console.WriteLine("Tarefa removida com sucesso!");
            break;
        case "3":
            Console.Clear();
            if (tarefas.Count == 0)
            {
                Console.WriteLine("Lista vazia! Adicione uma tarefa antes de exibir.");
                break;
            }
            Console.WriteLine(nomeLista + ":");
            foreach (string item in tarefas)
            {
                Console.WriteLine("- " + item);
            }
            break;
        case "4":
            Console.Clear();
            break;
        default:
            Console.Clear();
            Console.WriteLine("Opção inválida!");
            break;
     }
}







