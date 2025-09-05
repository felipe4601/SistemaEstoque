using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaGerenciamentoEstoque.SistemaEstoque
{
    public class ProdutoVestuario : Produto
    {
        protected string tamanho;
        protected string cor;

        public ProdutoVestuario() { }
        public ProdutoVestuario(string nome, double preco, int quantEstoque, int sku, string tamanho, string cor) : base(nome, preco, quantEstoque, sku)
        {
            this.tamanho = tamanho;
            this.cor = cor;
        }

        public override int QuantidadeEstoque // Propriedade pública
        {
            get { return quantEstoque; } // Retorna o valor do campo
            set { quantEstoque = value; } // Define o valor do campo
        }
    }
}
