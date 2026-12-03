module FSharp.Idioms.FSharpCodeUtils

///是否為F#標識符
val isIdentifier: tok: string -> bool

/// 如果是整数格式，浮点数给整数加小数点
val decimalPoint: s: string -> string

/// 字符转 F# 转义序列（如 \n、\t）
val unescapeChar: c: char -> string

/// xyz -> "xyz"
val toStringLiteral: value: string -> string

/// c -> 'c'
val toCharLiteral: c: char -> string

/// 泛型类型的全名换回 F# 类型名，如 FSharpOption -> option
val getGenericTypeName: type_name: string -> string
