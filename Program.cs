using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Balta_POO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Objeto é sempre um tipo de referencia
            // -> Endereço dos dados


            var PessoaA = new Person(1, "Wellington");
            var PessoaB = new Person(1, "Wellington");

            Console.WriteLine(PessoaA.Equals(PessoaB));

        }
    }


    public abstract class Pagamento
    {

        // Garbage Collector
        public Pagamento()
        {
            Console.WriteLine("Iniciando o processo");
        }

        public DateTime Vencimento { get; set; }

        public virtual void Pagar(double valor)
        {
            throw new NotImplementedException();
        }

        #region Exemplo de sobrecarga
        //public void Pagar(string numero) { }

        //public void Pagar(string numero, DateTime vencimento, bool pagarAposVencimento = false) { }
        #endregion
    }

    public class Person : IEquatable<Person>
    {
        public string nome { get; set; }
        public int id { get; set; }
        public Person(int id, string nome)
        {
            this.nome = nome;
            this.id = id;
        }

        public bool Equals(Person? pessoa)
        {
            return nome == pessoa.nome;
        }
    }

}


