using System;

namespace Core
{
    public class Produto
    {
        public string Nome { get; private set; }
        public decimal Preco { get; private set; }
        public int Quantidade { get; set; }

        public Produto(string nome, decimal preco, int quantidade)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("O nome do produto não pode ser vazio.");
            
            if (preco < 0)
                throw new ArgumentException("O preço não pode ser negativo.");

            if (quantidade < 0)
                throw new ArgumentException("A quantidade inicial não pode ser negativa.");

            Nome = nome;
            Preco = preco;
            Quantidade = quantidade;
        }
    }
}