using NUnit.Framework;
using Core;
using System;
using System.Collections.Generic;

namespace Tests
{
    [TestFixture]
    public class EstoqueTests
    {
        private Estoque _estoque;

        [SetUp]
        public void Setup()
        {
            // Executa antes de CADA teste para garantir isolamento
            _estoque = new Estoque();
        }

        // Caso 1: Adicionar produto com sucesso
        [Test]
        public void Deve_Adicionar_Produto_Corretamente()
        {
            _estoque.AdicionarProduto("Notebook", 3500.00m, 10);
            var produto = _estoque.ConsultarProduto("Notebook");

            Assert.AreEqual("Notebook", produto.Nome);
            Assert.AreEqual(3500.00m, produto.Preco);
            Assert.AreEqual(10, produto.Quantidade);
        }

        // Caso 2: Entrada de estoque (aumentar quantidade)
        [Test]
        public void Deve_Aumentar_Quantidade_Na_Entrada()
        {
            _estoque.AdicionarProduto("Mouse", 50.00m, 5);
            _estoque.EntradaEstoque("Mouse", 5);
            
            var produto = _estoque.ConsultarProduto("Mouse");
            Assert.AreEqual(10, produto.Quantidade);
        }

        // Caso 3: Saída de estoque (diminuir quantidade)
        [Test]
        public void Deve_Diminuir_Quantidade_Na_Saida()
        {
            _estoque.AdicionarProduto("Teclado", 100.00m, 10);
            _estoque.SaidaEstoque("Teclado", 3);

            var produto = _estoque.ConsultarProduto("Teclado");
            Assert.AreEqual(7, produto.Quantidade);
        }

        // Caso 4: Erro ao adicionar produto duplicado
        [Test]
        public void Deve_Lancar_Erro_Ao_Adicionar_Produto_Duplicado()
        {
            _estoque.AdicionarProduto("Monitor", 800.00m, 2);
            
            var ex = Assert.Throws<InvalidOperationException>(() => 
                _estoque.AdicionarProduto("Monitor", 900.00m, 1)
            );
            
            Assert.That(ex.Message, Does.Contain("já existe"));
        }

        // Caso 5: Erro ao criar produto com preço negativo
        [Test]
        public void Deve_Lancar_Erro_Preco_Negativo()
        {
            var ex = Assert.Throws<ArgumentException>(() => 
                _estoque.AdicionarProduto("Erro", -10.00m, 1)
            );

            Assert.That(ex.Message, Does.Contain("preço não pode ser negativo"));
        }

        // Caso 6: Erro ao consultar produto inexistente
        [Test]
        public void Deve_Lancar_Erro_Produto_Nao_Encontrado()
        {
            Assert.Throws<KeyNotFoundException>(() => 
                _estoque.ConsultarProduto("Fantasma")
            );
        }

        // Caso 7: Erro ao tentar remover mais estoque do que existe
        [Test]
        public void Deve_Lancar_Erro_Estoque_Insuficiente()
        {
            _estoque.AdicionarProduto("Cabo HDMI", 20.00m, 5);

            var ex = Assert.Throws<InvalidOperationException>(() =>
                _estoque.SaidaEstoque("Cabo HDMI", 10)
            );

            Assert.That(ex.Message, Does.Contain("Estoque insuficiente"));
        }

        // Caso 8: Erro ao tentar dar entrada com quantidade negativa ou zero
        [Test]
        public void Deve_Lancar_Erro_Quantidade_Entrada_Invalida()
        {
            _estoque.AdicionarProduto("Webcam", 150.00m, 5);

            Assert.Throws<ArgumentException>(() =>
                _estoque.EntradaEstoque("Webcam", -5)
            );
        }
    }
}