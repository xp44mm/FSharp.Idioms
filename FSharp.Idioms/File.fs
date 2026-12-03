module FSharp.Idioms.File

open System
open System.IO
open System.Text
open System.Threading.Tasks

// .NET Core / .NET 5+ 默认只内置 UTF-8 / UTF-16 / UTF-32 / ASCII，GBK 得挂代码页 provider
do
    try
        Encoding.RegisterProvider CodePagesEncodingProvider.Instance
    with _ ->
        ()

let gbk = Encoding.GetEncoding 936

let private strictGbk () =
    Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback)

/// 宽松解码：坏字节换成 U+FFFD。
/// 必须两边都换 U+FFFD —— 默认的 DecoderFallback.ReplacementFallback 换的是 '?'(U+003F)，
/// 那样 replacementCount 只数 U+FFFD 就永远给 GBK 记 0 个坏字符，比较直接失效。
let private looseGbk () =
    Encoding.GetEncoding(936, EncoderFallback.ReplacementFallback, DecoderReplacementFallback "\uFFFD")

let private strictUtf8 = UTF8Encoding(false, true) :> Encoding
let private looseUtf8 = UTF8Encoding(false, false) :> Encoding

let private startsWith (prefix: byte[]) (bytes: byte[]) =
    if bytes.Length < prefix.Length then
        false
    else
        let mutable same = true
        let mutable i = 0

        while same && i < prefix.Length do
            if bytes.[i] <> prefix.[i] then
                same <- false

            i <- i + 1

        same

let private tryDecode (enc: Encoding) (bytes: byte[]) : string option =
    try
        Some(enc.GetString bytes)
    with :? DecoderFallbackException ->
        None

let private replacementCount (text: string) =
    text |> Seq.sumBy(fun c -> if c = '\uFFFD' then 1 else 0)

/// 编码名 + 用来解码的 Encoding + 要跳过的 BOM 字节数
let private detect (bytes: byte[]) : string * Encoding * int =
    if startsWith [| 0x00uy; 0x00uy; 0xFEuy; 0xFFuy |] bytes then
        "utf-32be-bom", (UTF32Encoding(true, false) :> Encoding), 4
    elif startsWith [| 0xFFuy; 0xFEuy; 0x00uy; 0x00uy |] bytes then
        "utf-32le-bom", (UTF32Encoding(false, false) :> Encoding), 4
    elif startsWith [| 0xEFuy; 0xBBuy; 0xBFuy |] bytes then
        "utf-8-bom", (UTF8Encoding(false) :> Encoding), 3
    elif startsWith [| 0xFEuy; 0xFFuy |] bytes then
        "utf-16be-bom", (UnicodeEncoding(true, false) :> Encoding), 2
    elif startsWith [| 0xFFuy; 0xFEuy |] bytes then
        "utf-16le-bom", (UnicodeEncoding(false, false) :> Encoding), 2
    elif bytes |> Array.forall(fun b -> b < 0x80uy) then
        "ascii", Encoding.ASCII, 0
    else
        match tryDecode strictUtf8 bytes, tryDecode (strictGbk ()) bytes with
        | Some u, Some g when u <> g -> "utf-8/gbk", strictUtf8, 0
        | Some _, _ -> "utf-8", strictUtf8, 0
        | None, Some _ -> "gbk", strictGbk (), 0
        | None, None ->
            // 两种都没过：替换字符少的那种更像，排前面；平手沿用 UTF-8 优先
            let u = replacementCount (looseUtf8.GetString bytes)
            let g = replacementCount (looseGbk().GetString bytes)

            if u <= g then
                "utf-8/gbk", looseUtf8, 0
            else
                "gbk/utf-8", looseGbk (), 0

/// 一次解码：编码名 + 全文（BOM 已剥掉，不会粘在第一行行首）
let decodeAllText (bytes: byte[]) : string * string =
    let name, enc, skip = detect bytes
    name, enc.GetString(bytes, skip, bytes.Length - skip)

/// 同步底座：字节 → (编码名, 行数组)
let decodeAllLines (bytes: byte[]) : string * string[] =
    let name, text = decodeAllText bytes
    name, Line.splitLines text

let private readAllBytesAsync (path: string) : Task<byte[]> = 
    task {
        use stream =
            new FileStream(
                path,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                1 <<< 16,
                FileOptions.Asynchronous
            )

        let length = int stream.Length
        let bytes = Array.zeroCreate<byte> length
        let mutable offset = 0

        while offset < length do
            let! read = stream.ReadAsync(bytes, offset, length - offset)

            if read <= 0 then
                offset <- length
            else
                offset <- offset + read

        return bytes
    }

/// 编码名 + 全文（异步）。文件不存在 / 读不了，异常进 Task，不吞。
let decodeAllTextAsync (path: string) : Task<string * string> =
    task {
        let! bytes = readAllBytesAsync path
        return decodeAllText bytes
    }

/// 编码名 + 行数组（异步）。这就是对外那一个入口。
let decodeAllLinesAsync (path: string) : Task<string * string[]> =
    task {
        let! bytes = readAllBytesAsync path
        return decodeAllLines bytes
    }
