namespace FSharp.Idioms

open Xunit

open System
open System.Text
open System.Threading.Tasks

type FileTest(_output: ITestOutputHelper) =

    let gbk = File.gbk

    let bom8 = [| 0xEFuy; 0xBBuy; 0xBFuy |]
    let bom16le = [| 0xFFuy; 0xFEuy |]
    let bom16be = [| 0xFEuy; 0xFFuy |]
    let bom32le = [| 0xFFuy; 0xFEuy; 0x00uy; 0x00uy |]
    let bom32be = [| 0x00uy; 0x00uy; 0xFEuy; 0xFFuy |]

    /// 临时文件：执行 action 后删除
    let withTempPath (action: string -> unit) =
        let path =
            System.IO.Path.Combine(
                System.IO.Path.GetTempPath(),
                Guid.NewGuid().ToString("N") + ".txt"
            )
        try
            action path
        finally
            if System.IO.File.Exists path then
                System.IO.File.Delete path

    let withTempBytes (bytes: byte[]) (action: string -> unit) =
        withTempPath (fun path ->
            System.IO.File.WriteAllBytes(path, bytes)
            action path)

    // ---------- decodeAllText ----------

    [<Fact>]
    member _.``纯 ASCII 判为 ascii``() =
        let name, text = File.decodeAllText (Encoding.ASCII.GetBytes "abc")
        Assert.Equal("ascii", name)
        Assert.Equal("abc", text)

    [<Fact>]
    member _.``UTF-8 BOM 被剥掉``() =
        let bytes = Array.append bom8 (UTF8Encoding(false).GetBytes "表格")
        let name, text = File.decodeAllText bytes
        Assert.Equal("utf-8-bom", name)
        Assert.Equal("表格", text)
        // 文本里不残留 U+FEFF（必须 Ordinal：区域性比较会忽略 U+FEFF 这种可忽略字符）
        Assert.False(text.StartsWith("\uFEFF", StringComparison.Ordinal))

    [<Fact>]
    member _.``无 BOM 的中文 UTF-8 判为 utf-8/gbk``() =
        // 同一串字节 GBK 也能解出另一串字，故名字带后缀
        let name, text = File.decodeAllText (UTF8Encoding(false).GetBytes "表格")
        Assert.Equal("utf-8/gbk", name)
        Assert.Equal("表格", text)

    [<Fact>]
    member _.``GBK 中文判为 gbk``() =
        let name, text = File.decodeAllText (gbk.GetBytes "表格测试")
        Assert.Equal("gbk", name)
        Assert.Equal("表格测试", text)

    [<Fact>]
    member _.``空字节判为 ascii 空串``() =
        let name, text = File.decodeAllText [||]
        Assert.Equal("ascii", name)
        Assert.Equal("", text)

    [<Fact>]
    member _.``UTF-16LE BOM 判为 utf-16le-bom``() =
        let bytes = Array.append bom16le (UnicodeEncoding(false, true).GetBytes "abc")
        let name, text = File.decodeAllText bytes
        Assert.Equal("utf-16le-bom", name)
        Assert.Equal("abc", text)

    [<Fact>]
    member _.``UTF-16BE BOM 判为 utf-16be-bom``() =
        let bytes = Array.append bom16be (UnicodeEncoding(true, true).GetBytes "abc")
        let name, text = File.decodeAllText bytes
        Assert.Equal("utf-16be-bom", name)
        Assert.Equal("abc", text)

    [<Fact>]
    member _.``UTF-32LE BOM 判为 utf-32le-bom``() =
        let bytes = Array.append bom32le (UTF32Encoding(false, true).GetBytes "ab")
        let name, text = File.decodeAllText bytes
        Assert.Equal("utf-32le-bom", name)
        Assert.Equal("ab", text)

    [<Fact>]
    member _.``UTF-32BE BOM 判为 utf-32be-bom``() =
        let bytes = Array.append bom32be (UTF32Encoding(true, true).GetBytes "ab")
        let name, text = File.decodeAllText bytes
        Assert.Equal("utf-32be-bom", name)
        Assert.Equal("ab", text)

    [<Fact>]
    member _.``UTF-32LE 先于 UTF-16LE 命中``() =
        // FF FE 00 00 同时满足 UTF-16LE 前缀，判定顺序必须先 UTF-32
        let bytes = Array.append bom32le [| 0x61uy; 0x00uy; 0x00uy; 0x00uy |]
        let name, _ = File.decodeAllText bytes
        Assert.Equal("utf-32le-bom", name)

    [<Fact>]
    member _.``坏字节两种严格解码都失败时走宽松路径``() =
        // 0xC3 0x28：UTF-8 非法；GBK 也不合法
        let name, text = File.decodeAllText [| 0xC3uy; 0x28uy |]
        Assert.Equal("utf-8/gbk", name)
        Assert.Equal("\uFFFD(", text)

    [<Fact>]
    member _.``BOM 优先，不校验后续内容``() =
        // FF FE 41（奇数长度的 UTF-16 尾部）仍按 utf-16le 解，坏位换成 U+FFFD
        let name, text = File.decodeAllText [| 0xFFuy; 0xFEuy; 0x41uy |]
        Assert.Equal("utf-16le-bom", name)
        Assert.Equal("\uFFFD", text)

    // ---------- decodeAllLines ----------

    [<Fact>]
    member _.``decodeAllLines 拆分 CRLF LF CR``() =
        let bytes = Encoding.ASCII.GetBytes "a\r\nb\nc\rd\n"
        let name, lines = File.decodeAllLines bytes
        Assert.Equal("ascii", name)
        Assert.Equal<string[]>([| "a"; "b"; "c"; "d" |], lines)

    [<Fact>]
    member _.``decodeAllLines 空文件返回空数组``() =
        let _, lines = File.decodeAllLines [||]
        Assert.Empty lines

    [<Fact>]
    member _.``decodeAllLines 首行不带 BOM``() =
        let text = "第一行\n第二行"
        let bytes = Array.append bom8 (UTF8Encoding(false).GetBytes text)
        let name, lines = File.decodeAllLines bytes
        Assert.Equal("utf-8-bom", name)
        Assert.Equal<string[]>([| "第一行"; "第二行" |], lines)

    // ---------- 异步入口 ----------

    [<Fact>]
    member _.``decodeAllTextAsync 与同步结果一致``() =
        let bytes = Array.append bom8 (UTF8Encoding(false).GetBytes "abc\r\ndef")
        withTempBytes bytes (fun path ->
            let expected = File.decodeAllText bytes
            let actual = (File.decodeAllTextAsync path).GetAwaiter().GetResult()
            Assert.Equal(fst expected, fst actual)
            Assert.Equal(snd expected, snd actual))

    [<Fact>]
    member _.``decodeAllLinesAsync 读写往返``() =
        let text = "a\r\n中文\r\nc"
        let bytes = Array.append bom8 (UTF8Encoding(false).GetBytes text)
        withTempBytes bytes (fun path ->
            let name, lines = (File.decodeAllLinesAsync path).GetAwaiter().GetResult()
            Assert.Equal("utf-8-bom", name)
            Assert.Equal<string[]>([| "a"; "中文"; "c" |], lines))

    [<Fact>]
    member _.``decodeAllLinesAsync 大文件完整读出``() =
        // 超过读缓冲（64KB），验读循环没有截断
        let lines = Array.init 20000 (fun i -> $"第{i}行：" + String('x', 10))
        let text = String.Join("\r\n", lines)
        let bytes = Array.append bom8 (UTF8Encoding(false).GetBytes text)
        Assert.True(bytes.Length > 65536)
        withTempBytes bytes (fun path ->
            let _, actual = (File.decodeAllLinesAsync path).GetAwaiter().GetResult()
            Assert.Equal<string[]>(lines, actual))

    [<Fact>]
    member _.``decodeAllLinesAsync 文件不存在时抛出``() =
        let path =
            System.IO.Path.Combine(
                System.IO.Path.GetTempPath(),
                Guid.NewGuid().ToString("N") + ".txt"
            )
        let t: Task<string * string[]> = File.decodeAllLinesAsync path
        Assert.Throws<System.IO.FileNotFoundException>(fun () -> t.GetAwaiter().GetResult() |> ignore)
        |> ignore
