using CleanArchMvc.Domain.Validation;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArchMvc.Domain.Entities
{
    public sealed class Product : Entity
    {
        public string Name { get; private set; }
        public string Description { get; private set; }
        public decimal Price { get; private set; }
        public int Stock {  get; private set; }
        public string? Image {  get; private set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public Product(string name, string description, decimal price, int stock, string image)
        {
            ValidateDomain(name, description, price, stock, image);
        }

        public Product(int id, string name, string description, decimal price, int stock, string image)
        {
            DomainExceptionValidation.When(id < 0, "Id inválido");
            Id = id;
            ValidateDomain(name, description, price, stock, image);
        }

        public void UpdateProduct(string name, string description, decimal price, int stock, string image, int categoryId)
        {
            ValidateDomain(name, description, price, stock, image);
            CategoryId = categoryId;
        }

        private void ValidateDomain(string name, string description, decimal price, int stock, string image)
        {
            DomainExceptionValidation.When(string.IsNullOrEmpty(name), "Nome inválido. Nome é obrigatório");

            DomainExceptionValidation.When(name.Length < 3, "Nome muito curto. Tamanho mínimo para nome é 3");

            DomainExceptionValidation.When(name.Length > 50, "Nome muito longo. Tamanho máximo para nome é 50");

            DomainExceptionValidation.When(string.IsNullOrEmpty(description), "Descrição inválida. Descrição é obrigatória");

            DomainExceptionValidation.When(description.Length < 3, "Descrição muito curta. Tamanho mínimo para descrição é 3");

            DomainExceptionValidation.When(description.Length > 50, "Descrição muito longa. Tamanho máximo para descrição é 50");

            DomainExceptionValidation.When(price < 0, "Preço inválido");

            DomainExceptionValidation.When(stock < 0, "Quantidade em estoque inválido");

            DomainExceptionValidation.When(image?.Length > 50, "Nome da imagem muito longo, máximo é 50");

            Name = name;
            Description = description;
            Price = price;
            Stock = stock;
            Image = image;
        }
    }
}
