namespace POO_MVC.Models
{
    public class Funcionario
    {
        public string nome { get; set; }
        public string cargo{ get; set; }

        public Empresa empresa { get; set; }
    }
}
