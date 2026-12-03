module FSharp.Idioms.UInt64

/// 从头尽可能取出数字字符，直到遇到非法字符。转换为整数，记录位数
val takeValueAndBits: buff: char list -> uint64 * int * char list
