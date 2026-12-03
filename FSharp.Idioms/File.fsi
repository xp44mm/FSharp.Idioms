module FSharp.Idioms.File

/// CP936（GBK）编码，模块初始化时已注册代码页 provider
val gbk: System.Text.Encoding

/// 一次解码：编码名 + 全文（BOM 已剥掉，不会粘在第一行行首）
val decodeAllText: bytes: byte array -> string * string

/// 同步底座：字节 → (编码名, 行数组)
val decodeAllLines: bytes: byte array -> string * string array

/// 编码名 + 全文（异步）。文件不存在 / 读不了，异常进 Task，不吞。
val decodeAllTextAsync:
  path: string -> System.Threading.Tasks.Task<string * string>

/// 编码名 + 行数组（异步）。这就是对外那一个入口。
val decodeAllLinesAsync:
  path: string -> System.Threading.Tasks.Task<string * string array>
