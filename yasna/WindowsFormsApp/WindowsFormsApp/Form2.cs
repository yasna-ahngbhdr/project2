using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace WindowsFormsApp
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            newToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.N;
            openToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.O;
            saveAsToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            exitToolStripMenuItem.ShortcutKeys = Keys.Alt | Keys.F4;
            Timer tim = new Timer();
            tim.Interval = 30000;
            tim.Tick += (s, e) => System.IO.File.WriteAllText("time1.txt", textBoxf2.Text);
            tim.Start();

        }
        
        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void fileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog az = new SaveFileDialog();
            az.Filter= "text files(.text)|.txt|All files(*.*)|*.*";
            if(az.ShowDialog()==DialogResult.OK)
            {
                System.IO.File.WriteAllText(az.FileName, textBoxf2.Text);
                MessageBox.Show("save file");
            }
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBoxf2.Clear();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Filter = "text files(.text)|.txt|All files(*.*)|*.*";
            if(openFile.ShowDialog()== DialogResult.OK)
            {
                string content = File.ReadAllText(openFile.FileName);
                textBoxf2.Text = content;

            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "text files(.text)|.txt|All files(*.*)|*.*";
            if(saveFileDialog.ShowDialog()==DialogResult.OK)
            {
                File.WriteAllText(saveFileDialog.FileName, textBoxf2.Text);
                this.Text = saveFileDialog.FileName;


            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult ex = MessageBox.Show("exit?", "exit", MessageBoxButtons.YesNo);
            if(ex==DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
