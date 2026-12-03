module FSharp.Idioms.Literals.Paren

/// 类型运算符的优先级表
val typePrecedences: Map<string,int>

/// 值运算符的优先级表
val valuePrecedences: Map<string,int>

/// 按上下文优先级与表达式优先级决定是否给表达式加括号
val putParen: precContext: int -> precExpr: int -> expr: string -> string
