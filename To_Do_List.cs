using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class To_Do_List : Form
    {
        private int TasksNumber, TasksCompleted;
        public To_Do_List()
        {
            InitializeComponent();
        }

        private void To_Do_List_Load(object sender, EventArgs e)
        {
            btnDelete.Enabled = btnEdit.Enabled = btnAdd.Enabled = btnClear.Enabled = false;
        }

        private void EditTaskProgress()
        {
            lblTasksProgress.Text = TasksCompleted.ToString() + "/" + TasksNumber.ToString() + " Tasks.";
        }

        private void treeView1_AfterCheck(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Checked) {
                TasksCompleted++;
                e.Node.NodeFont = new Font(treeView1.Font, FontStyle.Strikeout);
            }

            if (e.Node.Checked == false) { 
                TasksCompleted--;
                e.Node.NodeFont = new Font(e.Node.NodeFont, FontStyle.Regular);
            }
            EditTaskProgress();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            treeView1.Nodes.Clear();
            TasksNumber = TasksCompleted = 0;
            EditTaskProgress();
            btnDelete.Enabled = btnClear.Enabled = btnEdit.Enabled = false;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            treeView1.SelectedNode.Text = textBox1.Text;
            btnEdit.Enabled = btnDelete.Enabled =  false;
            treeView1.SelectedNode = null;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if(treeView1.SelectedNode.Checked)
                 TasksCompleted--;
            TasksNumber--;
            treeView1.SelectedNode.Remove();
            btnEdit.Enabled = btnDelete.Enabled = false;
            treeView1.SelectedNode = null;
            if (treeView1.Nodes.Count == 0) btnClear.Enabled = false;
            EditTaskProgress();
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
             if (textBox1.Text == "")
                btnEdit.Enabled = false;
            if (textBox1.Text != "")
                btnEdit.Enabled = true;
            btnDelete.Enabled = true;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (textBox1.Text == "") btnAdd.Enabled = false;
            else btnAdd.Enabled = true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            treeView1.Nodes.Add(textBox1.Text);
            textBox1.Text = "";
            TasksNumber++;
            EditTaskProgress();
            btnClear.Enabled = true;
            btnAdd.Enabled = false;
        }
    }
}
