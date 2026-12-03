namespace CorrompedorDeWord
{
    using System;
    using System.IO;
    using System.Text;
    using System.Windows.Forms;

    public partial class CorrompedorDeWord : Form
    {
        private String pastaSelecionada;
        public CorrompedorDeWord()
        {
            pastaSelecionada = String.Empty;
            InitializeComponent();
        }

        private bool CorromperWord(String path)
        {
            const string caracteres = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*()_+-=[]{}|;':\",./<>?`~";

            // Usa Path.Combine para juntar o diretório com o nome do arquivo de forma segura
            String path_completo = Path.Combine(path, "word_corrompido.docx");

            if (radioHollowWord.Checked)
            {
                File.WriteAllBytes(path_completo, new byte[0]);
                return true;
            }
            else if (radioRandomChar.Checked)
            {
                StringBuilder sb = new StringBuilder(1024);
                Random random = new Random();

                // Preenche o StringBuilder com caracteres aleatórios
                for (int i = 0; i < 1024; i++)
                {
                    int indice = random.Next(caracteres.Length);
                    sb.Append(caracteres[indice]);
                }

                // Salva o texto gerado diretamente no arquivo .docx
                File.WriteAllText(path_completo, sb.ToString(), Encoding.UTF8);
                return true;
            }
            else if (radioNullChar.Checked)
            {
                byte[] dadosAleatorios = new byte[1024];

                Random random = new Random();
                random.NextBytes(dadosAleatorios);

                File.WriteAllBytes(path_completo, dadosAleatorios);

                return true;
            }
            else
            {
                MessageBox.Show("Nenhum tipo de corrupção foi selecionado!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void Execute_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(pastaSelecionada))
            {
                MessageBox.Show("Por favor, selecione uma pasta primeiro.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (CorromperWord(pastaSelecionada))
            {
                MessageBox.Show("Word Corrompido gerado com sucesso!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Erro ao gerar Word Corrompido!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void FindPath_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "Selecione a pasta onde estão os arquivos:";
                folderDialog.UseDescriptionForTitle = true;
                folderDialog.ShowNewFolderButton = true;

                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    pastaSelecionada = folderDialog.SelectedPath;
                    PathWordOutput.Text = pastaSelecionada;
                }
            }
        }

        private void PathWordOutput_TextChanged(object sender, EventArgs e)
        {
            pastaSelecionada = PathWordOutput.Text;
        }
    }
}
