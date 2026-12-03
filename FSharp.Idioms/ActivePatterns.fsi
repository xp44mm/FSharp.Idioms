module FSharp.Idioms.ActivePatterns

/// 把返回 option 的函数提升为活动模式
val (|On|_|) : f: ('a -> 'b option) -> x: 'a -> 'b option

/// 通配活动模式，接受任意值
val (|Wild|) : x: 'a -> 'b

/// 前缀匹配：StartsWith "ab" "abc" 得到 "ab" 之后的剩余
val (|StartsWith|_|) : (string -> string -> string option)

/// 首字符匹配
val (|First|_|) : (char -> string -> char option)

/// 最长前缀匹配
val (|LongestPrefix|_|) : (string seq -> string -> string option)

/// 用已编译的正则表达式匹配
val (|Search|_|) :
  re: System.Text.RegularExpressions.Regex ->
    (string -> System.Text.RegularExpressions.Match option)

/// represents the first pattern match in a string.
val (|RegExp|_|) :
  pattern: string * options: System.Text.RegularExpressions.RegexOptions ->
    (string -> System.Text.RegularExpressions.Match option)

/// input:string -> Match
val (|Rgx|_|) :
  pattern: string -> (string -> System.Text.RegularExpressions.Match option)

/// Same as Rgx and use RegexOptions.IgnoreCase
val (|Rgi|_|) :
  pattern: string -> (string -> System.Text.RegularExpressions.Match option)
