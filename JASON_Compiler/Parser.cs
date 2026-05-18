using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace JASON_Compiler
{
    public class Node
    {
        public List<Node> Children = new List<Node>();
        public string Name;

        public Node(string N)
        {
            this.Name = N;
        }
    }

    public class Parser
    {
        int InputPointer = 0;
        List<Token> TokenStream;
        public Node root;

        public Node StartParsing(List<Token> TokenStream)
        {
            this.InputPointer = 0;
            this.TokenStream = TokenStream;
            root = Program();
            return root;
        }

        bool Check(Token_Class expected)
        {
            if (InputPointer < TokenStream.Count)
                return TokenStream[InputPointer].token_type == expected;
            return false;
        }

        public Node match(Token_Class ExpectedToken)
        {
            if (InputPointer < TokenStream.Count)
            {
                if (ExpectedToken == TokenStream[InputPointer].token_type)
                {
                    InputPointer++;
                    Node newNode = new Node(ExpectedToken.ToString());
                    return newNode;
                }
                else
                {
                    Errors.Error_List.Add("Parsing Error: Expected "
                        + ExpectedToken.ToString() + " but found " +
                        TokenStream[InputPointer].token_type.ToString() + "\r\n");
                    InputPointer++;
                    return null;
                }
            }
            else
            {
                Errors.Error_List.Add("Parsing Error: Expected " + ExpectedToken.ToString() + " but reached EOF\r\n");
                InputPointer++;
                return null;
            }
        }

        // --- PRODUCTION RULES FOR YOUR GRAMMAR ---

        Node Program()
        {
            Node node = new Node("Program");
            while (InputPointer < TokenStream.Count)
            {
                if (Check(Token_Class.INT) || Check(Token_Class.FLOAT) || Check(Token_Class.STRING))
                {
                    // 1-Token Lookahead to separate standard functions from Main
                    if (InputPointer + 1 < TokenStream.Count && TokenStream[InputPointer + 1].token_type == Token_Class.MAIN)
                    {
                        node.Children.Add(Main_Function());
                        break; // Main function signifies the end of the program
                    }
                    else
                    {
                        node.Children.Add(Function_Decl());
                    }
                }
                else
                {
                    Errors.Error_List.Add("Parsing Error: Expected Datatype but found " + TokenStream[InputPointer].token_type.ToString() + "\r\n");
                    InputPointer++;
                }
            }
            return node;
        }

        Node Function_Decl()
        {
            Node node = new Node("Function_Decl");
            node.Children.Add(Datatype());
            node.Children.Add(match(Token_Class.IDENTIFIER));
            node.Children.Add(match(Token_Class.LPAREN));
            node.Children.Add(Parameter_List());
            node.Children.Add(match(Token_Class.RPAREN));
            node.Children.Add(Function_Body());
            return node;
        }

        Node Main_Function()
        {
            Node node = new Node("Main_Function");
            node.Children.Add(Datatype());
            node.Children.Add(match(Token_Class.MAIN));
            node.Children.Add(match(Token_Class.LPAREN));
            node.Children.Add(match(Token_Class.RPAREN));
            node.Children.Add(Function_Body());
            return node;
        }

        Node Parameter_List()
        {
            Node node = new Node("Parameter_List");
            if (Check(Token_Class.INT) || Check(Token_Class.FLOAT) || Check(Token_Class.STRING))
            {
                node.Children.Add(Datatype());
                node.Children.Add(match(Token_Class.IDENTIFIER));
                node.Children.Add(Parameter_List_Tail());
            }
            return node; // Epsilon implicitly handled
        }

        Node Parameter_List_Tail()
        {
            Node node = new Node("Parameter_List_Tail");
            if (Check(Token_Class.COMMA))
            {
                node.Children.Add(match(Token_Class.COMMA));
                node.Children.Add(Datatype());
                node.Children.Add(match(Token_Class.IDENTIFIER));
                node.Children.Add(Parameter_List_Tail());
            }
            return node;
        }

        Node Function_Body()
        {
            Node node = new Node("Function_Body");
            node.Children.Add(match(Token_Class.LBRACE));
            node.Children.Add(Statement_List());
            node.Children.Add(Return_Statement());
            node.Children.Add(match(Token_Class.RBRACE));
            return node;
        }

        Node Statement_List()
        {
            Node node = new Node("Statement_List");
            // Check FIRST set of Statement
            if (Check(Token_Class.INT) || Check(Token_Class.FLOAT) || Check(Token_Class.STRING) ||
                Check(Token_Class.IDENTIFIER) || Check(Token_Class.WRITE) ||
                Check(Token_Class.READ) || Check(Token_Class.IF) || Check(Token_Class.REPEAT))
            {
                node.Children.Add(Statement());
                node.Children.Add(Statement_List());
            }
            return node;
        }

        Node Statement()
        {
            Node node = new Node("Statement");
            if (Check(Token_Class.INT) || Check(Token_Class.FLOAT) || Check(Token_Class.STRING))
                node.Children.Add(Declaration_Statement());
            else if (Check(Token_Class.IDENTIFIER))
                node.Children.Add(Id_Statement()); // Handles Assignments AND Function Calls
            else if (Check(Token_Class.WRITE))
                node.Children.Add(Write_Statement());
            else if (Check(Token_Class.READ))
                node.Children.Add(Read_Statement());
            else if (Check(Token_Class.IF))
                node.Children.Add(If_Statement());
            else if (Check(Token_Class.REPEAT))
                node.Children.Add(Repeat_Statement());

            return node;
        }

        Node Declaration_Statement()
        {
            Node node = new Node("Declaration_Statement");
            node.Children.Add(Datatype());
            node.Children.Add(Decl_List());
            node.Children.Add(match(Token_Class.SEMICOLON));
            return node;
        }

        Node Decl_List()
        {
            Node node = new Node("Decl_List");
            node.Children.Add(match(Token_Class.IDENTIFIER));
            node.Children.Add(Assign_Part());
            node.Children.Add(Decl_List_Tail());
            return node;
        }

        Node Decl_List_Tail()
        {
            Node node = new Node("Decl_List_Tail");
            if (Check(Token_Class.COMMA))
            {
                node.Children.Add(match(Token_Class.COMMA));
                node.Children.Add(match(Token_Class.IDENTIFIER));
                node.Children.Add(Assign_Part());
                node.Children.Add(Decl_List_Tail());
            }
            return node;
        }

        Node Assign_Part()
        {
            Node node = new Node("Assign_Part");
            if (Check(Token_Class.ASSIGN))
            {
                node.Children.Add(match(Token_Class.ASSIGN));
                node.Children.Add(Expression());
            }
            return node;
        }

        Node Id_Statement()
        {
            Node node = new Node("Id_Statement");
            node.Children.Add(match(Token_Class.IDENTIFIER));
            node.Children.Add(Id_Statement_Tail());
            return node;
        }

        Node Id_Statement_Tail()
        {
            Node node = new Node("Id_Statement_Tail");
            if (Check(Token_Class.ASSIGN))
            {
                // It's an assignment (e.g. x := 5;)
                node.Children.Add(match(Token_Class.ASSIGN));
                node.Children.Add(Expression());
                node.Children.Add(match(Token_Class.SEMICOLON));
            }
            else if (Check(Token_Class.LPAREN))
            {
                // It's a function call (e.g. sum(a,b);)
                node.Children.Add(match(Token_Class.LPAREN));
                node.Children.Add(Arg_List());
                node.Children.Add(match(Token_Class.RPAREN));
                node.Children.Add(match(Token_Class.SEMICOLON));
            }
            else
            {
                // Error handling if it's just a random identifier floating in space
                Errors.Error_List.Add("Parsing Error: Expected Assignment ':=' or '(' after Identifier.\r\n");
                InputPointer++;
            }
            return node;
        }

        Node Write_Statement()
        {
            Node node = new Node("Write_Statement");
            node.Children.Add(match(Token_Class.WRITE));
            node.Children.Add(Write_Expr());
            node.Children.Add(match(Token_Class.SEMICOLON));
            return node;
        }

        Node Write_Expr()
        {
            Node node = new Node("Write_Expr");
            if (Check(Token_Class.ENDL))
                node.Children.Add(match(Token_Class.ENDL));
            else
                node.Children.Add(Expression());
            return node;
        }

        Node Read_Statement()
        {
            Node node = new Node("Read_Statement");
            node.Children.Add(match(Token_Class.READ));
            node.Children.Add(match(Token_Class.IDENTIFIER));
            node.Children.Add(match(Token_Class.SEMICOLON));
            return node;
        }

        Node Return_Statement()
        {
            Node node = new Node("Return_Statement");
            node.Children.Add(match(Token_Class.RETURN));
            node.Children.Add(Expression());
            node.Children.Add(match(Token_Class.SEMICOLON));
            return node;
        }

        Node If_Statement()
        {
            Node node = new Node("If_Statement");
            node.Children.Add(match(Token_Class.IF));
            node.Children.Add(Condition_Statement());
            node.Children.Add(match(Token_Class.THEN));
            node.Children.Add(Statement_List());
            node.Children.Add(If_Tail());
            return node;
        }

        Node If_Tail()
        {
            Node node = new Node("If_Tail");
            if (Check(Token_Class.ELSEIF))
            {
                node.Children.Add(match(Token_Class.ELSEIF));
                node.Children.Add(Condition_Statement());
                node.Children.Add(match(Token_Class.THEN));
                node.Children.Add(Statement_List());
                node.Children.Add(If_Tail());
            }
            else if (Check(Token_Class.ELSE))
            {
                node.Children.Add(match(Token_Class.ELSE));
                node.Children.Add(Statement_List());
                node.Children.Add(match(Token_Class.END));
            }
            else if (Check(Token_Class.END))
            {
                node.Children.Add(match(Token_Class.END));
            }
            return node;
        }

        Node Repeat_Statement()
        {
            Node node = new Node("Repeat_Statement");
            node.Children.Add(match(Token_Class.REPEAT));
            node.Children.Add(Statement_List());
            node.Children.Add(match(Token_Class.UNTIL));
            node.Children.Add(Condition_Statement());
            return node;
        }

        Node Condition_Statement()
        {
            Node node = new Node("Condition_Statement");
            node.Children.Add(Condition());
            node.Children.Add(Condition_Tail());
            return node;
        }

        Node Condition_Tail()
        {
            Node node = new Node("Condition_Tail");
            if (Check(Token_Class.AND) || Check(Token_Class.OR))
            {
                node.Children.Add(Boolean_Op());
                node.Children.Add(Condition());
                node.Children.Add(Condition_Tail());
            }
            return node;
        }

        Node Boolean_Op()
        {
            Node node = new Node("Boolean_Op");
            if (Check(Token_Class.AND)) node.Children.Add(match(Token_Class.AND));
            else if (Check(Token_Class.OR)) node.Children.Add(match(Token_Class.OR));
            return node;
        }

        Node Condition()
        {
            Node node = new Node("Condition");
            node.Children.Add(match(Token_Class.IDENTIFIER));
            node.Children.Add(Condition_Op());
            node.Children.Add(Term());
            return node;
        }

        Node Condition_Op()
        {
            Node node = new Node("Condition_Op");
            if (Check(Token_Class.LESSTHAN)) node.Children.Add(match(Token_Class.LESSTHAN));
            else if (Check(Token_Class.GREATERTHAN)) node.Children.Add(match(Token_Class.GREATERTHAN));
            else if (Check(Token_Class.EQUAL)) node.Children.Add(match(Token_Class.EQUAL));
            else if (Check(Token_Class.NOTEQUAL)) node.Children.Add(match(Token_Class.NOTEQUAL));
            return node;
        }

        Node Expression()
        {
            Node node = new Node("Expression");
            if (Check(Token_Class.STRING_LIT))
                node.Children.Add(match(Token_Class.STRING_LIT));
            else
                node.Children.Add(Equation());
            return node;
        }

        Node Equation()
        {
            Node node = new Node("Equation");
            node.Children.Add(Math_Term());
            node.Children.Add(Math_Term_Tail());
            return node;
        }

        Node Math_Term_Tail()
        {
            Node node = new Node("Math_Term_Tail");
            if (Check(Token_Class.PLUS) || Check(Token_Class.MINUS))
            {
                node.Children.Add(Add_Op());
                node.Children.Add(Math_Term());
                node.Children.Add(Math_Term_Tail());
            }
            return node;
        }

        Node Add_Op()
        {
            Node node = new Node("Add_Op");
            if (Check(Token_Class.PLUS)) node.Children.Add(match(Token_Class.PLUS));
            else if (Check(Token_Class.MINUS)) node.Children.Add(match(Token_Class.MINUS));
            return node;
        }

        Node Math_Term()
        {
            Node node = new Node("Math_Term");
            node.Children.Add(Math_Factor());
            node.Children.Add(Math_Factor_Tail());
            return node;
        }

        Node Math_Factor_Tail()
        {
            Node node = new Node("Math_Factor_Tail");
            if (Check(Token_Class.TIMES) || Check(Token_Class.DIVIDE))
            {
                node.Children.Add(Mul_Op());
                node.Children.Add(Math_Factor());
                node.Children.Add(Math_Factor_Tail());
            }
            return node;
        }

        Node Mul_Op()
        {
            Node node = new Node("Mul_Op");
            if (Check(Token_Class.TIMES)) node.Children.Add(match(Token_Class.TIMES));
            else if (Check(Token_Class.DIVIDE)) node.Children.Add(match(Token_Class.DIVIDE));
            return node;
        }

        Node Math_Factor()
        {
            Node node = new Node("Math_Factor");
            if (Check(Token_Class.LPAREN))
            {
                node.Children.Add(match(Token_Class.LPAREN));
                node.Children.Add(Equation());
                node.Children.Add(match(Token_Class.RPAREN));
            }
            else
            {
                node.Children.Add(Term());
            }
            return node;
        }

        Node Term()
        {
            Node node = new Node("Term");
            if (Check(Token_Class.NUMBER))
                node.Children.Add(match(Token_Class.NUMBER));
            else
            {
                node.Children.Add(match(Token_Class.IDENTIFIER));
                node.Children.Add(Term_Tail());
            }
            return node;
        }

        Node Term_Tail()
        {
            Node node = new Node("Term_Tail");
            if (Check(Token_Class.LPAREN))
            {
                // If an identifier is followed by parentheses, it is a function call mapped inside an expression!
                node.Children.Add(match(Token_Class.LPAREN));
                node.Children.Add(Arg_List());
                node.Children.Add(match(Token_Class.RPAREN));
            }
            return node;
        }

        Node Arg_List()
        {
            Node node = new Node("Arg_List");
            if (Check(Token_Class.IDENTIFIER) || Check(Token_Class.NUMBER))
            {
                node.Children.Add(Arg());
                node.Children.Add(Arg_List_Tail());
            }
            return node;
        }

        Node Arg_List_Tail()
        {
            Node node = new Node("Arg_List_Tail");
            if (Check(Token_Class.COMMA))
            {
                node.Children.Add(match(Token_Class.COMMA));
                node.Children.Add(Arg());
                node.Children.Add(Arg_List_Tail());
            }
            return node;
        }

        Node Arg()
        {
            Node node = new Node("Arg");
            if (Check(Token_Class.IDENTIFIER)) node.Children.Add(match(Token_Class.IDENTIFIER));
            else node.Children.Add(match(Token_Class.NUMBER));
            return node;
        }

        Node Datatype()
        {
            Node node = new Node("Datatype");
            if (Check(Token_Class.INT)) node.Children.Add(match(Token_Class.INT));
            else if (Check(Token_Class.FLOAT)) node.Children.Add(match(Token_Class.FLOAT));
            else if (Check(Token_Class.STRING)) node.Children.Add(match(Token_Class.STRING));
            return node;
        }

        // --- TREE PRINTING ---
        public static TreeNode PrintParseTree(Node root)
        {
            TreeNode tree = new TreeNode("Parse Tree");
            TreeNode treeRoot = PrintTree(root);
            if (treeRoot != null)
                tree.Nodes.Add(treeRoot);
            return tree;
        }

        static TreeNode PrintTree(Node root)
        {
            if (root == null || root.Name == null)
                return null;
            TreeNode tree = new TreeNode(root.Name);
            if (root.Children.Count == 0)
                return tree;
            foreach (Node child in root.Children)
            {
                if (child == null)
                    continue;
                tree.Nodes.Add(PrintTree(child));
            }
            return tree;
        }
    }
}