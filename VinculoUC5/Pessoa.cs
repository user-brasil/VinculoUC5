using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;
namespace VinculoUC5
{
    public class Pessoa
    {
        // private -> Este campo fica visível apenas no Pessoa.cs
        private string _nome;
        private char _sexo;
        private string _escolaridade;
        private string _classe;


        /// <summary>
        /// Public -> Este construtor fica visíverl a todos
        /// Construindo a identidade da pessoa em outro código
        /// </summary>
        /// <param name="nome">Nome da pessoa na base de dados </param>
        /// <param name="sexo">Sexo da pessoa na base de dados </param>
        /// <param name="escolaridade">Escolaridade da pessoa na base de dados</param>
        /// <param name="classe">Classe da pessoa na base de dados</param>
        public Pessoa(string nome, char sexo, string escolaridade, string classe)
        {
            this._nome = nome;
            this._sexo = sexo;
            this._escolaridade = escolaridade;
            this._classe = classe;
        }
        public override string ToString() ==> nome;
        /*public override string ToString()
        
     
        }
    } // Fecha a classe Pessoa
} // Fecha o namespace VinculoUC5
