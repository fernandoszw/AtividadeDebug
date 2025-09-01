using System;

namespace BibliotecaApp.Models
{
    public class Emprestimo
    {
        public Livro LivroEmprestado { get; set; }
        public Usuario Usuario { get; set; }
        public DateTime DataEmprestimo { get; set; }
        public DateTime DataDevolucao { get; set; }

        public Emprestimo(Livro livroEmprestado, Usuario usuario)
        {
            LivroEmprestado = livroEmprestado;
            Usuario = usuario;
            DataEmprestimo = DateTime.Now;
            DataDevolucao = DateTime.Now.AddDays(7);
        }

        public void MostrarDetalhes()
        {
            Console.WriteLine($"Livro: {LivroEmprestado.Titulo}, Usuário: {Usuario.Nome}, Devolução: {DataDevolucao.ToShortDateString()}");
        }
    }
}
