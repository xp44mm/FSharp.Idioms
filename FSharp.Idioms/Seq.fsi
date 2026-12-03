[<RequireQualifiedAccess>]
module FSharp.Idioms.Seq

/// 对每个元素执行副作用，原样返回原序列
val tap: f: ('a -> unit) -> source: 'a seq -> 'a seq

/// 带索引对每个元素执行副作用，原样返回原序列
val tapi: f: (int -> 'a -> unit) -> source: 'a seq -> 'a seq

/// 由「取下一个」的函数构造序列，返回 None 时结束
val make: tryNext: (unit -> 'a option) -> 'a seq

/// 把 TextReader 逐字符读成序列
val fromTextReader: reader: System.IO.TextReader -> char seq
