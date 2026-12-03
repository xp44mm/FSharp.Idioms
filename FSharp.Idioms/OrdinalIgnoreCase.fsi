module FSharp.Idioms.OrdinalIgnoreCase

///忽略大小写的方法比较字符串
val (==) : a: string -> b: string -> bool

/// 忽略大小写判断两个字符串不相等
val (!=) : a: string -> b: string -> bool

/// 创建忽略大小写的 HashSet
val hashSet: sq: #seq<string> -> System.Collections.Generic.HashSet<string>

/// 创建忽略大小写的 Dictionary
val dictionary:
  pairs: #seq<string * 'v> -> System.Collections.Generic.Dictionary<string,'v>

/// 忽略大小写的相等活动模式
val (|IgnoreCase|_|) : a: string -> b: string -> unit option
