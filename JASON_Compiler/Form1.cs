using JASON_Compiler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace JASON_Compiler
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Clear previous outputs
            textBox2.Clear();
            dataGridView1.Rows.Clear();
            treeView1.Nodes.Clear();
            Errors.Error_List.Clear();

            // 2. Fetch the Source Code
            string Code = textBox1.Text;

            // 3. Initialize and run YOUR Scanner
            Scanner scanner = new Scanner();
            scanner.StartScanning(Code);

            // Populate the Token Table
            PrintTokens(scanner.Tokens);

            // 4. Initialize and run THE Parser using the tokens from your scanner
            Parser parser = new Parser();
            Node root = parser.StartParsing(scanner.Tokens);

            // 5. Draw the Parse Tree
            if (root != null)
            {
                treeView1.Nodes.Add(Parser.PrintParseTree(root));
            }

            // 6. Print any Scanner or Parser Errors
            PrintErrors();
        }

        void PrintTokens(List<Token> tokens)
        {
            foreach (var token in tokens)
            {
                dataGridView1.Rows.Add(token.lex, token.token_type);
            }
        }

        void PrintErrors()
        {
            if (Errors.Error_List.Count > 0)
            {
                for (int i = 0; i < Errors.Error_List.Count; i++)
                {
                    textBox2.Text += Errors.Error_List[i] + "\r\n";
                }
            }
            else
            {
                textBox2.Text = "Compilation Successful! 0 Errors.";
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Can be left empty
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Clear all elements on the form
            textBox1.Text = "";
            textBox2.Text = "";
            dataGridView1.Rows.Clear();
            treeView1.Nodes.Clear();
            Errors.Error_List.Clear();
        }
    }
}