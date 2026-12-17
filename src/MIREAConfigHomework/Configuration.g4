grammar Configuration;

document
    : declaration* value EOF
    ;

declaration
    : NAME ':=' value ';'
    ;

value
    : NUMBER            # IntegerValue
    | array             # ArrayValue
    | dictionary        # DictionaryValue
    | '!(' NAME ')'     # ConstantValue
    ;

array
    : '{' (value (',' value)*)? '}'
    ;

dictionary
    : '[' (entry (',' entry)*)? ']'
    ;

entry
    : NAME '=>' value
    ;

NUMBER : [+-]? ('0' | [1-9] [0-9]*) ;
NAME : [a-z]+ ;
COMMENT : 'NB.' ~[\r\n]* -> skip ;
WHITESPACE : [ \t\r\n]+ -> skip ;
