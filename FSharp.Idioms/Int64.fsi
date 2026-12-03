module FSharp.Idioms.Int64

/// 从头解析有符号整数；失败返回 None 与原始字符
val take: chars: char list -> int64 option * char list

/// Try to parse a string as a int64. Returns Some(int64) if successful, or None if the input is not a valid int64.
val tryParse: inp: string -> int64 option
