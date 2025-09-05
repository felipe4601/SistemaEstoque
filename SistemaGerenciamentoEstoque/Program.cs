using SistemaGerenciamentoEstoque.SistemaEstoque;

GerenciadorEstoque gerencia = new GerenciadorEstoque();
int opcao;
do
{
    Console.WriteLine("Digite qual atividade você deseja fazer: ");
    Console.WriteLine("1. Cadastrar Produto");
    Console.WriteLine("2. Listar Produtos");
    Console.WriteLine("3. Realizar Venda");
    Console.WriteLine("4. Buscar Produto");
    Console.WriteLine("5. Mostrar Detalhes");
    Console.WriteLine("6. Remover Produto");
    Console.WriteLine("7. SAIR");


    opcao = int.Parse(Console.ReadLine());
    switch (opcao) {
        case 1:
            gerencia.cadastrarProduto();
            break;
        case 2:
            gerencia.listarProdutos();
            break;
        case 3:
            gerencia.realizarVenda();
            break;
        case 4:
            gerencia.buscarProdutos();
            break;
        case 5:
            gerencia.mostrarDetalhes();
            break;
        case 6:
            gerencia.removerProduto();
            break;
        default:
            Console.WriteLine("ERRO. Digite uma opção válida");
            Console.WriteLine();
            break;
    }

} while (opcao < 7 && opcao > 0);


