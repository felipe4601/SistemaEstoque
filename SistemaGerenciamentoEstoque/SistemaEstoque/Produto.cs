using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace SistemaGerenciamentoEstoque.SistemaEstoque
{
    public abstract class Produto
    {
        protected string nome;
        protected double preco;
        protected int quantEstoque;
        protected int sku;

        // Criando método construtor

        public Produto() { }
        public Produto(string nome, double preco, int quantEstoque,int sku)
        {
            this.nome = nome;
            this.preco = preco;
            this.quantEstoque = quantEstoque;
            this.sku = sku;


        }
        public virtual void mostrarDetalhes()
        {
            Console.WriteLine("Nome:" + nome);
            Console.WriteLine("Preço:" + preco);
            Console.WriteLine("Quantidade em estoque:" + quantEstoque);
            Console.WriteLine("Sku do produto: " + sku);



        }

   
        public virtual int QuantidadeEstoque // Propriedade pública
        {
            get { return quantEstoque; } // Retorna o valor do campo
            set { quantEstoque = value; } // Define o valor do campo
        }

    }

}
