module FSharp.Idioms.Hexadecimal

/// 将十六进制字符转换为数值
val hex_char_to_int: c: char -> int

/// 计算任意位数十六进制字符的码点
val getValue: hexChars: char list -> int

/// 从头取出 n 个数字转换成整数
val take: n: int -> buff: char list -> int * char list

/// 从头尽可能取出数字字符转换为整数，直到遇到非法字符
val takeLongest: buff: char list -> int * char list
