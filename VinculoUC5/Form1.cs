using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VinculoUC5
{

    public partial class form1 : Form
    {
        private OpenFileDialog leitura = new OpenFileDialog();
        private SaveFileDialog salvamento = new SaveFileDialog();
        private string caminho;
        public form1()
        {
            InitializeComponent();
        }
        /// <summary>
        /// Ao clicar o código irá visualizar os dados
        /// </summary>
        /// <param name="sender">Botão de btnObterDados </param>
        /// <param name="e"> 0 evento de click </param>
        

        private void btnObterDados_Click(object sender, EventArgs e)
        {
            //Vamos Voltar a essa linha -1
            leitura.Title = "Selecione o arquivo que contem os dados";
            //Verificar se deu tudo certo ao clicar em OK, após selecionar o dado
            //Se ao obter o caminho, deu certo continua, caso contrário encerra
            if (leitura.ShowDialog() != DialogResult.OK) return;
            //Obtendo o caminho do arquivo
            caminho = leitura.FileName;
            //Cria uma variável que o tipo é desconhecido 
            try
            {
                //Ao digitar o comando, Lemnre-se de clicar na lampada com X depois em
                //using sytesm .io
                //A criação de variavel com var, precisa de atribuição na sequenica
                //0File, irá fazer a leitura dos dados dentro do arquivo que passei o caominho

                var textolido = File.ReadAllText(caminho);
                //Extrair texto e coloca dentro do vetor linhas
                string[] linhas = textolido.ToString().Split('\n');
                //for (int i= 0.;
                //foreach (string linha in linhas) lboDados.Items.Add(linha);
                for (int i = 0; i < linhas.Length; i = i + 4)
                {
                    string nome = linhas[i]; //Vem do arquivo dadosdogoverno.txt
                    char sexo = linhas[i + 1].ToString()[0];
                    string escolaridade = linhas[i + 2];
                    string classe = linhas[i + 3];
                    Pessoa novaPessoa = new Pessoa(nome, sexo, escolaridade, classe);
                    lboDados.Items.Add(novaPessoa);

                }

            }
            //caso aconteça qualquer erro na linha do try , vou pegar esse erro
            catch (Exception erro)
            {
                //Qualquer erro que aparecer vou visualizar
                MessageBox.Show(erro.Message); 

            }


        }
    }
}
