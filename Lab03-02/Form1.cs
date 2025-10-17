using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Text;
using System.IO;

namespace Lab03_02
{
    public partial class Form1 : Form
    {
        string currentFile = "";
        bool isSaved = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Load fonts
            InstalledFontCollection fonts = new InstalledFontCollection();
            foreach (FontFamily font in fonts.Families)
            {
                cmbFonts.Items.Add(font.Name);
            }
            cmbFonts.SelectedItem = "Tahoma";

            // Load font sizes
            int[] sizes = { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
            foreach (int size in sizes)
            {
                cmbSize.Items.Add(size);
            }
            cmbSize.SelectedItem = 14;

            // Set default font
            richTextBox1.Font = new Font("Tahoma", 14);
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            cmbFonts.SelectedItem = "Tahoma";
            cmbSize.SelectedItem = 14;
            richTextBox1.Font = new Font("Tahoma", 14);
            currentFile = "";
            isSaved = false;
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Rich Text Format (*.rtf)|*.rtf|Text files (*.txt)|*.txt";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (openFileDialog.FileName.EndsWith(".rtf"))
                    richTextBox1.LoadFile(openFileDialog.FileName);
                else
                    richTextBox1.Text = File.ReadAllText(openFileDialog.FileName);

                currentFile = openFileDialog.FileName;
                isSaved = true;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFile))
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Rich Text Format (*.rtf)|*.rtf";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    richTextBox1.SaveFile(saveFileDialog.FileName);
                    currentFile = saveFileDialog.FileName;
                    isSaved = true;
                    MessageBox.Show("Lưu thành công!");
                }
            }
            else
            {
                richTextBox1.SaveFile(currentFile);
                MessageBox.Show("Lưu thành công!");
            }
        }

        private void địnhDạngToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }


        private void cmbFonts_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateFont();
        }

        private void cmbSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateFont();
        }

        private void UpdateFont()
        {
            if (cmbFonts.SelectedItem != null && cmbSize.SelectedItem != null)
            {
                string fontName = cmbFonts.SelectedItem.ToString();
                float fontSize = float.Parse(cmbSize.SelectedItem.ToString());
                Font currentFont = new Font(fontName, fontSize);
                richTextBox1.SelectionFont = currentFont;
            }
        }

        private void btnBold_Click(object sender, EventArgs e)
        {
            ToggleFontStyle(FontStyle.Bold);
        }

        private void btnItalic_Click(object sender, EventArgs e)
        {
            ToggleFontStyle(FontStyle.Italic);
        }

        private void btnUnderline_Click(object sender, EventArgs e)
        {
            ToggleFontStyle(FontStyle.Underline);
        }

        private void ToggleFontStyle(FontStyle style)
        {
            Font currentFont = richTextBox1.SelectionFont;
            FontStyle newStyle;

            if (currentFont.Style.HasFlag(style))
                newStyle = currentFont.Style & ~style;
            else
                newStyle = currentFont.Style | style;

            richTextBox1.SelectionFont = new Font(currentFont, newStyle);
        }


        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            string text = richTextBox1.Text;
            int wordCount = text.Split(new char[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length;
            toolStripStatusLabel1.Text = $"Tổng số từ: {wordCount}";
        }



    }
}
