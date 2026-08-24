using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace StarryNotepad
{
    public partial class Form1 : Form
    {
        private string arquivoAtualPath = null;

        public Form1()
        {
            InitializeComponent();
            ConfigurarEventos();
            AtualizarStatus();
        }

        private void ConfigurarEventos()
        {
            // Evento para atualizar a contagem de caracteres em tempo real
            richTextBox1.TextChanged += (s, e) => AtualizarStatus();
        }

        private void AtualizarStatus()
        {
            int totalChars = richTextBox1.TextLength;
            int totalLinhas = richTextBox1.Lines.Length;
            lblStatus.Text = $"Linhas: {totalLinhas} | Caracteres: {totalChars}";
        }

        // --- ATALHO GLOBAL (ESC / F11) PARA SAIR/ENTRAR NO MODO FOCO ---

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // Se o usuário pressionar ESC ou F11, alterna a visibilidade dos menus
            if (keyData == Keys.Escape || keyData == Keys.F11)
            {
                AlternarModoFoco();
                return true; // Atalho processado com sucesso
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void AlternarModoFoco()
        {
            bool estaVisivel = menuStrip1.Visible;
            menuStrip1.Visible = !estaVisivel;
            statusStrip1.Visible = !estaVisivel;
        }

        // --- MENU ARQUIVO ---

        private void novoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            arquivoAtualPath = null;
            this.Text = "Starry Notepad - Novo Arquivo";
        }

        private void abrirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Arquivos de Texto (*.txt)|*.txt|Todos os Arquivos (*.*)|*.*";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    arquivoAtualPath = openFileDialog.FileName;
                    richTextBox1.Text = File.ReadAllText(arquivoAtualPath);
                    this.Text = $"Starry Notepad - {Path.GetFileName(arquivoAtualPath)}";
                }
            }
        }

        private void salvarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(arquivoAtualPath))
            {
                salvarComoToolStripMenuItem_Click(sender, e);
            }
            else
            {
                File.WriteAllText(arquivoAtualPath, richTextBox1.Text);
                MessageBox.Show("Arquivo salvo com sucesso!", "Starry Notepad", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void salvarComoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Arquivo de Texto (*.txt)|*.txt|Todos os Arquivos (*.*)|*.*";
                saveFileDialog.DefaultExt = "txt";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    arquivoAtualPath = saveFileDialog.FileName;
                    File.WriteAllText(arquivoAtualPath, richTextBox1.Text);
                    this.Text = $"Starry Notepad - {Path.GetFileName(arquivoAtualPath)}";
                }
            }
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // --- MENU EXIBIR / MODO FOCO ---

        private void modoFocoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AlternarModoFoco();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}