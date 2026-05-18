using System;
using System.Collections.Generic;

public enum Token_Class
{
    // Reserved Keywords
    INT, FLOAT, STRING, READ, WRITE, REPEAT, UNTIL, IF, ELSEIF, ELSE, THEN, RETURN, ENDL, MAIN, END,

    // Arithmetic Operators
    PLUS, MINUS, TIMES, DIVIDE,

    // Assignment Operator
    ASSIGN,

    // Condition Operators
    LESSTHAN, GREATERTHAN, EQUAL, NOTEQUAL,

    // Boolean Operators
    AND, OR,

    // Punctuation
    SEMICOLON,
    COMMA,
    LPAREN,
    RPAREN,
    LBRACE,
    RBRACE,

    // Identifier
    IDENTIFIER,

    // Number 
    NUMBER,

    // String 
    STRING_LIT
}

namespace JASON_Compiler
{
    public class Token
    {
        public string lex;
        public Token_Class token_type;
    }

    public class Scanner
    {
        public List<Token> Tokens = new List<Token>();
        Dictionary<string, Token_Class> ReservedWords = new Dictionary<string, Token_Class>(StringComparer.OrdinalIgnoreCase);
        Dictionary<string, Token_Class> Operators = new Dictionary<string, Token_Class>();

        public Scanner()
        {
            ReservedWords.Add("if", Token_Class.IF);
            ReservedWords.Add("read", Token_Class.READ);
            ReservedWords.Add("write", Token_Class.WRITE);
            ReservedWords.Add("return", Token_Class.RETURN);
            ReservedWords.Add("endl", Token_Class.ENDL);
            ReservedWords.Add("int", Token_Class.INT);
            ReservedWords.Add("float", Token_Class.FLOAT);
            ReservedWords.Add("string", Token_Class.STRING);
            ReservedWords.Add("repeat", Token_Class.REPEAT);
            ReservedWords.Add("until", Token_Class.UNTIL);
            ReservedWords.Add("elseif", Token_Class.ELSEIF);
            ReservedWords.Add("else", Token_Class.ELSE);
            ReservedWords.Add("then", Token_Class.THEN);
            ReservedWords.Add("main", Token_Class.MAIN);
            ReservedWords.Add("end", Token_Class.END);

            Operators.Add(";", Token_Class.SEMICOLON);
            Operators.Add(",", Token_Class.COMMA);
            Operators.Add("(", Token_Class.LPAREN);
            Operators.Add(")", Token_Class.RPAREN);
            Operators.Add("{", Token_Class.LBRACE);
            Operators.Add("}", Token_Class.RBRACE);
            Operators.Add("+", Token_Class.PLUS);
            Operators.Add("-", Token_Class.MINUS);
            Operators.Add("*", Token_Class.TIMES);
            Operators.Add("/", Token_Class.DIVIDE);
            Operators.Add(":=", Token_Class.ASSIGN);
            Operators.Add("<", Token_Class.LESSTHAN);
            Operators.Add(">", Token_Class.GREATERTHAN);
            Operators.Add("=", Token_Class.EQUAL);
            Operators.Add("<>", Token_Class.NOTEQUAL);
            Operators.Add("&&", Token_Class.AND);
            Operators.Add("||", Token_Class.OR);
        }

        public void StartScanning(string SourceCode)
        {
            for (int i = 0; i < SourceCode.Length; i++)
            {
                char CurrentChar = SourceCode[i];
                string lexeme = "";

                if (char.IsWhiteSpace(CurrentChar)) continue;

                // 1. Identifiers & Reserved Words 
                if (Char.IsLetter(CurrentChar))
                {
                    while (i < SourceCode.Length && char.IsLetterOrDigit(SourceCode[i]))
                    {
                        lexeme += SourceCode[i];
                        i++;
                    }
                    i--;
                    FindTokenClass(lexeme);
                }
                // 2. Numbers 
                else if (char.IsDigit(CurrentChar))
                {
                    while (i < SourceCode.Length && (char.IsLetterOrDigit(SourceCode[i]) || SourceCode[i] == '.'))
                    {
                        lexeme += SourceCode[i];
                        i++;
                    }
                    i--;
                    FindTokenClass(lexeme);
                }
                // 3. Strings 
                else if (CurrentChar == '"')
                {
                    lexeme += '"';
                    i++;
                    while (i < SourceCode.Length && SourceCode[i] != '"')
                    {
                        lexeme += SourceCode[i];
                        i++;
                    }
                    if (i < SourceCode.Length && SourceCode[i] == '"')
                    {
                        lexeme += '"';
                    }
                    FindTokenClass(lexeme);
                }
                // 4. Comments (e.g. /* comment */) 
                else if (CurrentChar == '/' && i + 1 < SourceCode.Length && SourceCode[i + 1] == '*')
                {
                    i += 2;
                    bool commentClosed = false;

                    while (i + 1 < SourceCode.Length)
                    {
                        if (SourceCode[i] == '*' && SourceCode[i + 1] == '/')
                        {
                            commentClosed = true;
                            i += 1;
                            break;
                        }
                        i++;
                    }

                    if (!commentClosed)
                    {
                        Errors.Error_List.Add("Unterminated block comment");
                    }
                }
                // 5. Operators & Punctuation
                else
                {
                    string op = CurrentChar.ToString();

                    // Two-character lookahead (Fixed the syntax error here)
                    if (i + 1 < SourceCode.Length)
                    {
                        string nextTwo = SourceCode.Substring(i, 2);
                        if (nextTwo == ":=" || nextTwo == "<>" || nextTwo == "&&" || nextTwo == "||")
                        {
                            i++; // Skip the second character
                            FindTokenClass(nextTwo);
                            continue;
                        }
                    }

                    // Single-character operator fallback
                    if (Operators.ContainsKey(op))
                    {
                        FindTokenClass(op);
                    }
                    else
                    {
                        Errors.Error_List.Add($"Unrecognized symbol: {op}");
                    }
                }
            }

            // JASON_Compiler.TokenStream = Tokens; // Uncomment if you have this property setup
        }

        void FindTokenClass(string Lex)
        {
            Token Tok = new Token();
            Tok.lex = Lex;

            // 1. Is it a reserved word?
            if (ReservedWords.TryGetValue(Lex, out Token_Class TC))
            {
                Tok.token_type = TC;
                Tokens.Add(Tok);
            }
            // 2. Is it an identifier?
            else if (isIdentifier(Lex))
            {
                Tok.token_type = Token_Class.IDENTIFIER;
                Tokens.Add(Tok);
            }
            // 3. Is it a Number?
            else if (isNumber(Lex))
            {
                Tok.token_type = Token_Class.NUMBER;
                Tokens.Add(Tok);
            }
            // 4. Is it an operator?
            else if (Operators.TryGetValue(Lex, out Token_Class TCOp))
            {
                Tok.token_type = TCOp;
                Tokens.Add(Tok);
            }
            // 5. Is it a string? 
            else if (IsString(Lex))
            {
                Tok.token_type = Token_Class.STRING_LIT;
                Tokens.Add(Tok);
            }
            else
            {
                Errors.Error_List.Add($"Unrecognized lexeme: {Lex}");
            }
        }


        bool isIdentifier(string lex)
        {
            int state = 1;
            foreach (char c in lex)
            {
                switch (state)
                {
                    case 1:
                        if (char.IsLetter(c)) state = 2;
                        else return false;
                        break;
                    case 2: 
                        if (char.IsLetterOrDigit(c)) state = 2;
                        else return false;
                        break;
                }
            }
            return state == 2;
        }

        bool isNumber(string lex)
        {
            int state = 1;
            foreach (char c in lex)
            {
                switch (state)
                {
                    case 1:
                        if (char.IsDigit(c)) state = 2;
                        else return false;
                        break;
                    case 2: 
                        if (char.IsDigit(c)) state = 2;
                        else if (c == '.') state = 3;
                        else return false;
                        break;
                    case 3:
                        if (char.IsDigit(c)) state = 4;
                        else return false;
                        break;
                    case 4: 
                        if (char.IsDigit(c)) state = 4;
                        else return false;
                        break;
                }
            }
            return state == 2 || state == 4;
        }

        bool IsString(string lex)
        {
            int state = 1;
            foreach (char c in lex)
            {
                switch (state)
                {
                    case 1:
                        if (c == '"') state = 2;
                        else return false;
                        break;
                    case 2:
                        if (c == '"') state = 4;
                        else state = 3;
                        break;
                    case 3:
                        if (c == '"') state = 4;
                        else state = 3;
                        break;
                    case 4:
                        if (c == '"') state = 2;
                        else return false;
                        break;
                }
            }
            return state == 4;
        }
    }
}