using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaGerenciamentoEstoque.SistemaEstoque
{
    public class ProdutoEletronico : Produto
    {
        private string marca;
        private string modelo;

        public ProdutoEletronico() { }  
        public ProdutoEletronico(string nome, double preco, int quantEstoque, int sku, string marca, string modelo) 
            : base(nome, preco, quantEstoque, sku)
        {
            this.marca = marca;
            this.modelo = modelo;
        }
        public override void mostrarDetalhes()
        {
            base.mostrarDetalhes();
            Console.WriteLine("Marca: " + marca);
            Console.WriteLine("Modelo: " + modelo);

        }
        public override int QuantidadeEstoque // Propriedade pública
        {
            get { return quantEstoque; } // Retorna o valor do campo
            set { quantEstoque = value; } // Define o valor do campo
        }

    }
}
