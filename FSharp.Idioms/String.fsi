module FSharp.Idioms.String

/// 字符串重复 n 次：str ** 3
val ( ** ) : str: string -> i: int -> string

[<System.Obsolete ("build")>]
/// 字符序列转字符串（已废弃，用 build）
val fromChars: chars: char seq -> System.String

[<System.Obsolete ("build")>]
/// 字符列表转字符串（已废弃，用 build）
val fromCharlist: chars: char list -> System.String

/// 字符序列拼接为字符串
val build: chars: #seq<char> -> string

[<System.Obsolete ("System.String")>]
/// 字符数组转字符串（已废弃，用 System.String）
val fromCharArray: chars: char array -> System.String

/// 匹配输入的开始字符串
val tryStartsWith: value: string -> inp: string -> string option

/// 匹配输入的首字符
val tryFirst: c: char -> inp: string -> char option

/// 匹配输入的最长前缀，没有向前看的附加条件
val tryLongestPrefix: candidates: #seq<string> -> input: string -> string option

/// 读取程序集中的嵌入资源文本
val fromEmbedded: assy: System.Reflection.Assembly -> name: string -> string
