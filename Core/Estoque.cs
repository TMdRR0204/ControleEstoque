using System;
using System.Collections.Generic;
using System.Linq;

namespace Core
{
    public class Estoque
    {
        private readonly Dictionary<string, Produto> _produtos;

        public Estoque()
        {
            _produtos = new Dictionary<string, Produto>();
        }

        public void AdicionarProduto(string nome, decimal preco, int quantidade)
        {
            if (_produtos.ContainsKey(nome))
            {
                throw new InvalidOperationException($"O produto '{nome}' já existe no estoque.");
            }

            var novoProduto = new Produto(nome, preco, quantidade);
            _produtos.Add(nome, novoProduto);
        }

        public Produto ConsultarProduto(string nome)
        {
            if (!_produtos.ContainsKey(nome))
            {
                throw new KeyNotFoundException($"Produto '{nome}' não encontrado.");
            }
            return _produtos[nome];
        }

        public void EntradaEstoque(string nome, int quantidade)
        {
            var produto = ConsultarProduto(nome);
            
            if (quantidade <= 0)
                throw new ArgumentException("A quantidade de entrada deve ser maior que zero.");

            produto.Quantidade += quantidade;
        }

        public void SaidaEstoque(string nome, int quantidade)
        {
            var produto = ConsultarProduto(nome);

            if (quantidade <= 0)
                throw new ArgumentException("A quantidade de saída deve ser maior que zero.");

            if (produto.Quantidade < quantidade)
                throw new InvalidOperationException("Estoque insuficiente para realizar a saída.");

            produto.Quantidade -= quantidade;
        }
    }
}