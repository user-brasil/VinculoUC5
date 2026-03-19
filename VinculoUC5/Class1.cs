using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows.Forms;

namespace VinculoUC5
    internal class Class1
{
    /// </summary>
    /// Representa as pessoas da base de dadosgoverno.txt
    /// </summary>
    public partial class Pessoa : Form
    {
        // private -> Este campo fica visível apenas no Pessoa.cs
        private string _nome;
        private char _sexo;
        private string _escolaridade;
        private string _classe;

        public Pessoa()
        {
            // Construtor padrão
        }

        /// <summary>
        /// Public -> Este construtor fica visíverl a todos
        ///Construindo a identidade da pessoa em outro código
        /// </summary>
        /// <param name="nome">Nome da pessoa na base de dados </param>
        /// <param name="sexo">Sexo da pessoa na base de dados </param>
        /// <param name="escolaridade">Escolaridade da pessoa na base de dados</param>
        /// <param name="classe">Classe da pessoa na base de dados</param>

        public Pessoa(string nome, char sexo, string escolaridade, string classe)
        {
            this._nome = nome;
            _sexo = sexo;
            _escolaridade = escolaridade;
            _classe = classe;
        }

        private void Pessoa_Load(object sender, EventArgs e)
        {

        }
    }
}