# Tiny Language Compiler: Scanner & Parser

## Overview
This repository contains the core front-end compilation logic (Lexical and Syntax Analysis) for a custom programming language called "Tiny". This project was developed for the Design of Compilers (CSE247) course at Ain Shams University, Faculty of Engineering, under the supervision of Eng. Youssef Sobhy.

While the Windows Forms GUI serves as a testing harness, the core algorithmic logic within `Scanner.cs` and `Parser.cs` was custom-built to process, tokenize, and validate raw source code according to strict formal language rules.

## Core Implementations

### 1. Lexical Analyzer (`Scanner.cs`)
The scanner reads the raw source code string and converts it into a structured stream of tokens.
* **State Machine Logic:** Implements a custom DFA to classify characters into distinct lexical tokens. Supported tokens include:
    * **Reserved Keywords:** `int`, `float`, `string`, `read`, `write`, `repeat`, `until`, `if`, `elseif`, `else`, `then`, `return`, `endl`, `main`, `end`.
    * **Operators & Punctuation:** `+`, `-`, `*`, `/`, `:=`, `<`, `>`, `=`, `<>`, `&&`, `||`, etc.
* **Code Sanitization:** Automatically strips out whitespaces and comments, passing only structurally relevant objects to the parser.

### 2. Syntax Analyzer (`Parser.cs`)
The parser acts as a **Recursive Descent Top-Down Parser**, validating the token stream against the Tiny language's Context-Free Grammar (CFG).
* **Grammar Optimization:** The theoretical CFG was heavily modified using **Left-Factoring** (applied to IF/ELSE statements) and **Left-Recursion Elimination** (applied to Condition Statements and Mathematical Expressions) to ensure the LL(1) parser operates correctly without falling into infinite descent loops.
* **Parse Tree Construction:** As the token stream is validated, the parser dynamically builds a hierarchical `Node` tree. This tree represents the syntactical structure of the code, properly nesting statements, functions, and mathematical expressions.
* **Error Detection:** If the source code violates the grammar rules, the parser catches the exact point of failure and logs a specific syntax error via the `Errors` class.

## Technologies Used
* **C# / .NET Framework**
* **Formal Language Theory** (CFG, DFA, LL(1) Top-Down Parsing)

## Screenshots
*(The GUI below was provided as a testing environment to visualize the custom Scanner and Parser logic)*

### Token Stream & Parse Tree Visualization
![Parse Tree](assets/parseTree.png)

### Syntax Error Handling
![Syntax Errors](assets/syntaxError.png)

---
**Team Members:**
* Abdelaziz Gamal
* Ammar Ahmed Saleh
* Islam Bassem Kamal Ouda
* Seif Emad Eldin Sallam
* Zead Tamer Sobhy