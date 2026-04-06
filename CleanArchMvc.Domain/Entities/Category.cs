using CleanArchMvc.Domain.Validation;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArchMvc.Domain.Entities
{
    public sealed class Category : Entity
    {
        public string Name { get; private set; }
        public ICollection<Product> Products { get; set; }

        public Category(string name) 
        {
            ValidateDomain(name);
        }

        public Category(int id, string name) 
        {
            DomainExceptionValidation.When(id < 0, "Id inválido");
            Id = id;
            ValidateDomain(name);
        }

        public void Update(string name)
        {
            ValidateDomain(name);
        }

        private void ValidateDomain(string name) {
            DomainExceptionValidation.When(string.IsNullOrEmpty(name), "Nome inválido. Nome é obrigatório");

            DomainExceptionValidation.When(name.Length < 3, "Nome muito curto. Tamanho mínimo para nome é 3");

            DomainExceptionValidation.When(name.Length > 50, "Nome muito longo. Tamanho máximo para nome é 50");

            Name = name;
        }
    }
}
