module FSharp.Idioms.Char

/// 判断单个字符是否是汉字（含 U+4E00-U+9FFF 与 U+3400-U+4DBF 扩展区）
val isChineseChar: c: char -> bool

/// 解析开头的正负号：返回 Some 1 / Some -1 / None 与剩余字符
val tryPlusMinusRest: chars: char list -> int option * char list
