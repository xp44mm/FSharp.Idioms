module FSharp.Idioms.Utf8bom

/// 带 BOM 的 UTF-8
val utf8bom: System.Text.UTF8Encoding

/// 检测一个文件是否为 UTF-8 BOM 编码
val hasBom: path: string -> bool
