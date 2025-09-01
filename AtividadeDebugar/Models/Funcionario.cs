using System;

namespace BibliotecaApp.Models
{
    public class Funcionario
    {
        public string Nome { get; set; }
        public string Cargo { get; set; }

        public Funcionario(string nome, string cargo) 
        {
            Nome = nome;
            Cargo = cargo;
        }

        public void RegistrarEmprestimo(Services.Biblioteca biblioteca, Usuario usuario, Livro livro)
        {
            if (livro.Disponivel == false) 
            {
                Console.WriteLine("Livro não está disponível!");
                return;
            }

            // ANTES (gerava CS7036): new Emprestimo()
            var emp = new Emprestimo(livro, usuario)
            {
                DataEmprestimo = DateTime.Now,
                DataDevolucao  = DateTime.Now.AddDays(7)
            };

            usuario.Historico.Add(emp);
            livro.Disponivel = false;
            biblioteca.Emprestimos.Add(emp);

            Console.WriteLine($"Empréstimo registrado por {Nome} para {usuario.Nome}");
        }
    }
}
