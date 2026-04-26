// Nome da gramática é necessario que siga o mesmo nome do arquivo .g4 criado
grammar Calc;

// Regras do parser se iniciam com minúscula
prog:   stat+ EOF ;           // EOF é um token especial do .g4 que é responsavel por sinalizar o fim do arquivo

stat:   expr NEWLINE          // expressão definida abaixo, | significa OU
    |   ID '=' expr NEWLINE   // Ou seja um stat pode ser uma expr nova linha ou um Identificador = e uma expr + \n
    |   NEWLINE               // Ou simplesmente \n
    ;

//Aqui é definido a regra expr que foi utilizada acima SEMPRE definimos de baixo pra cima
expr:   expr op=('*'|'/') expr   // multiplicação/divisão
    |   expr op=('+'|'-') expr   // soma/subtração
    |   INT                      // literal inteiro
    |   ID                       // variável
    |   '(' expr ')'             // agrupamento
    ;

// Regras do lexer se iniciam com maiúscula
ID      : [a-zA-Z]+ ;
INT     : [0-9]+ ;
NEWLINE : '\r'? '\n' ;
WS      : [ \t]+ -> skip ;