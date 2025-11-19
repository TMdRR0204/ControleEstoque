# Sistema de Controle de Estoque (.NET / C#)

Este projeto é uma biblioteca de classes (`Class Library`) para gestão de estoque, desenvolvida em C# utilizando o framework de testes NUnit. O projeto foca na lógica de negócios e garantia de qualidade via testes unitários.

## 🚀 Tecnologias

* **Linguagem:** C# (.NET 6/7/8)
* **Testes:** NUnit
* **Versionamento:** Gitflow

## 📦 Estrutura do Projeto

* `Core/`: Contém as classes de domínio (`Produto`, `Estoque`).
* `Tests/`: Contém os casos de teste automatizados.

## 🧪 Testes Implementados

Foram implementados 8 cenários de teste cobrindo:
1.  Adição de produtos (Sucesso).
2.  Consulta de produtos (Sucesso).
3.  Entrada de estoque (Sucesso).
4.  Saída de estoque (Sucesso).
5.  Tentativa de adicionar produto duplicado (Erro).
6.  Criação de produto com preço negativo (Erro).
7.  Saída de estoque maior que a quantidade disponível (Erro).
8.  Consulta de produto inexistente (Erro).

## ⚙️ Como Executar

1.  **Restaurar dependências:**
    ```bash
    dotnet restore
    ```

2.  **Executar os testes:**
    ```bash
    dotnet test
    ```

## 🌳 Histórico Git

O projeto seguiu rigorosamente o fluxo **Gitflow**:
* `main`: Versão estável (v1.0.0).
* `develop`: Branch de integração.
* `feature/*`: Desenvolvimento de funcionalidades e testes.
* `release/*`: Preparação para entrega final.