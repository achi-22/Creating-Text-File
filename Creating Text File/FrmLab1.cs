using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Creating_Text_File
{
    public partial class FrmLab1 : Form
    {
        public FrmLab1()
        {
            InitializeComponent();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            FrmFileName fileNameForm = new FrmFileName();
            fileNameForm.ShowDialog();

            FrmRegistration regForm = new FrmRegistration();
            regForm.ShowDialog();

            string getInput = txtInput.Text;
            if (string.IsNullOrWhiteSpace(FrmFileName.SetFileName))
            {
                MessageBox.Show("No filename entered. file not created.", "warning");
                return;
            }

            string docPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string filepath = Path.Combine(docPath, FrmFileName.SetFileName);

            try
            {
                using (StreamWriter writer = new StreamWriter(filepath))
                {
                    writer.WriteLine(getInput);

                    MessageBox.Show("File Created Successfully in My Documents Folder" + "\n" + docPath + "\\" + FrmFileName.SetFileName);
                }
            }
            catch ( Exception ex)
            {
                MessageBox.Show($"Error wwriting file:\n{ex.Message}", "Error");
            }

        }
    }
}
