module FSharp.Idioms.Utf8bom

open System.IO
open System.Text

/// 带 BOM 的 UTF-8
let utf8bom = UTF8Encoding(true)

/// 检测一个文件是否为 UTF-8 BOM 编码
let hasBom (path: string) : bool =
    use stream =
        new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)
    let bom = [| 0xEFuy; 0xBBuy; 0xBFuy |]
    let head = Array.zeroCreate<byte> 3
    let bytesRead = stream.Read(head, 0, 3)
    bytesRead = 3 && head = bom
