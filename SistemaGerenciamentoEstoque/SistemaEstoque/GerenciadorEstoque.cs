using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace SistemaGerenciamentoEstoque.SistemaEstoque
{
    
    public class GerenciadorEstoque
    {
        private List<Produto> produtos = new List<Produto>();

        public int receberTipoProduto()
        {
            Console.WriteLine("Digite o tipo de produto: ");
            Console.WriteLine("1. Eletrônico");
            Console.WriteLine("2. Vestuário");
            Console.WriteLine("3. Sair");
            int tipo = int.Parse(Console.ReadLine());
            return tipo;
        }
        public int receberSkuDoProduto()
        {
            Console.WriteLine("Digite o sku de produto: ");
            Console.WriteLine("=== Produto ===");
            int sku = int.Parse(Console.ReadLine());
            return sku;
        }
      
        // Criando métodos
        public void cadastrarProduto()

        {
            int tipo; 
            do
            {
                tipo = receberTipoProduto();
                 if (tipo == 1)
                {
                    
                    Console.WriteLine("Digite o nome do produto: ");
                    string  nome = Console.ReadLine();
                    Console.WriteLine("Digite o preco do produto: ");
                    double preco = double.Parse(Console.ReadLine());
                    Console.WriteLine("Digite a quantidade em estoque: ");
                    int quantEstoque = int.Parse(Console.ReadLine());
                    Console.WriteLine("Digite o sku do produto");
                    int sku = int.Parse(Console.ReadLine());
                    Console.WriteLine("Digite a marca do produto: ");
                    string marca = Console.ReadLine();
                    Console.WriteLine("Digite o modelo do produto: ");
                    string modelo = Console.ReadLine();

                    Produto novoProduto = new ProdutoEletronico(nome, preco, quantEstoque, sku, marca, modelo);
                    produtos.Add(novoProduto);
                    Console.WriteLine("Produto " + nome + " criado com sucesso.");

                } else if(tipo == 2)
                {
                    Console.WriteLine("Digite o nome do produto: ");
                    string nome = Console.ReadLine();
                    Console.WriteLine("Digite o preco do produto: ");
                    double preco = double.Parse(Console.ReadLine());
                    Console.WriteLine("Digite a quantidade em estoque: ");
                    int quantEstoque = int.Parse(Console.ReadLine());
                    Console.WriteLine("Digite o sku do produto");
                    int sku = int.Parse(Console.ReadLine());
                    Console.WriteLine("Digite o tamanho do produto: ");
                    string tamanho = Console.ReadLine();
                    Console.WriteLine("Digite a cor do produto: ");
                    string cor = Console.ReadLine();

                    Produto novoProduto = new ProdutoVestuario(nome, preco, quantEstoque, sku, tamanho, cor);
                    produtos.Add(novoProduto);
                    Console.WriteLine("Produto " + nome + " criado com sucesso.");
                }
                else if (tipo >= 3)
                {
                    
                       Console.WriteLine("Digite uma opção válida");
                }
                 
                } while (tipo < 3);
            // Criando método listarTodos
            

        }
        public void listarProdutos()
        {
            int tipo;
            bool erro = false;
            Console.WriteLine();
            Console.WriteLine("==== Lista de Produtos ====");
            tipo = receberTipoProduto();

            if (produtos.Count > 0) {
                foreach(var produto in produtos)
                {
                    produto.mostrarDetalhes();
                }   
            }
        }

        public void buscarProdutos()
        {
            Console.WriteLine("==== Buscar Produto ====");
            int sku = receberSkuDoProduto();
            produtos.ElementAt(sku).mostrarDetalhes();
            
        }

        public void removerProduto()
        {
            Console.WriteLine("==== Remover Produto ====");
            int sku = receberSkuDoProduto();
            produtos.RemoveAt(sku);
        }

        public void realizarVenda()
        {
            Console.WriteLine("==== Realizar Venda ====");
            int sku = receberSkuDoProduto();
            Console.WriteLine("Digite a quantidade de produtos vendidos.");
            int quantidadeVendida = int.Parse(Console.ReadLine());
            produtos.ElementAt(sku).QuantidadeEstoque = produtos.ElementAt(sku).QuantidadeEstoque - quantidadeVendida;
            Console.WriteLine("== Estoque atualizado ==");
            produtos.ElementAt(sku).mostrarDetalhes();

        }
    }
}
