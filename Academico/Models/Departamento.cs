using Humanizer;

namespace Academico.Models
{
    public class Departamento
    {
        public int DepartamentoID { get; set; }
        private string _nome;
        private string _telefone;
        public string Nome 
        { 
            get { return _nome; } 
            set { _nome = value;}
        }
        public string Telefone 
        { 
            get { return _telefone; } 
            set { _telefone = value; }
        }   
    }
}
