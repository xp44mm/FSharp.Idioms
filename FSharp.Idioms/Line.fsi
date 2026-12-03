module FSharp.Idioms.Line

/// 行首加指定个数的空格
val indent: space: int -> code: string -> string

/// 按 CRLF / LF / CR 拆行；末尾换行不产生多余空行
val splitLines: text: string -> string array

/// 各行同时缩进
/// spaces: 行首将要新增的空格个数
val indentMultiline: spaces: int -> codeBlock: string -> string seq

/// 缩进输入块的每一行，并合并为一个字符串
val indentAll: spaces: int -> blocks: string seq -> string

/// 每行开始的空格数
val startSpaces: lines: string seq -> int

///绝对位置计算行列索引值 coordinate
val rowColumn: lines: (int * string) seq -> pos: int -> int * int

/// 计算一个位置pos是第几列；以及pos下一行的开始位置。
/// lpos，行开始位置，linp从lpos以后的剩余文本 = inp.[lpos..]，pos某个字符在总文本中的位置
val getColumnAndLpos: lpos: int * linp: string -> pos: int -> int * int
