namespace FSharp.Idioms

open Xunit

open System
open System.IO
open System.Text

type Utf8bomTest(_output: ITestOutputHelper) =

    /// 生成一个临时文件路径，执行 action 后删除文件
    let withTempPath (action: string -> unit) =
        let path =
            Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".txt")
        try
            action path
        finally
            if File.Exists path then File.Delete path

    let withTempBytes (bytes: byte[]) (action: string -> unit) =
        withTempPath (fun path ->
            File.WriteAllBytes(path, bytes)
            action path)

    [<Fact>]
    member _.``只有 BOM 的文件为真``() =
        let bytes = [| 0xEFuy; 0xBBuy; 0xBFuy |]
        withTempBytes bytes (fun path ->
            Assert.True(Utf8bom.hasBom path))

    [<Fact>]
    member _.``BOM 加内容为真``() =
        let bytes = Array.append [| 0xEFuy; 0xBBuy; 0xBFuy |] (Encoding.ASCII.GetBytes "abc")
        withTempBytes bytes (fun path ->
            Assert.True(Utf8bom.hasBom path))

    [<Fact>]
    member _.``用 utf8bom 编码器写出的文件为真``() =
        withTempPath (fun path ->
            File.WriteAllText(path, "表格测试", Utf8bom.utf8bom)
            Assert.True(Utf8bom.hasBom path)
            // 编码器确实写出了 BOM
            let head = File.ReadAllBytes path |> Array.take 3
            Assert.Equal<byte[]>([| 0xEFuy; 0xBBuy; 0xBFuy |], head))

    [<Fact>]
    member _.``无 BOM 的 ASCII 文件为假``() =
        withTempBytes (Encoding.ASCII.GetBytes "abc") (fun path ->
            Assert.False(Utf8bom.hasBom path))

    [<Fact>]
    member _.``无 BOM 的 UTF-8 文件为假``() =
        // 中文内容，但用无 BOM 编码器写入
        let bytes = UTF8Encoding(false).GetBytes "表格测试"
        withTempBytes bytes (fun path ->
            Assert.False(Utf8bom.hasBom path))

    [<Fact>]
    member _.``空文件为假``() =
        withTempBytes [||] (fun path ->
            Assert.False(Utf8bom.hasBom path))

    [<Fact>]
    member _.``不足 3 字节为假``() =
        withTempBytes [| 0xEFuy |] (fun path ->
            Assert.False(Utf8bom.hasBom path))
        withTempBytes [| 0xEFuy; 0xBBuy |] (fun path ->
            Assert.False(Utf8bom.hasBom path))

    [<Fact>]
    member _.``前两个字节对、第三个字节错为假``() =
        let bytes = [| 0xEFuy; 0xBBuy; 0xBEuy; 0x41uy |]
        withTempBytes bytes (fun path ->
            Assert.False(Utf8bom.hasBom path))

    [<Fact>]
    member _.``UTF-16 的 BOM 为假``() =
        let bytes = [| 0xFFuy; 0xFEuy; 0x61uy; 0x00uy |]
        withTempBytes bytes (fun path ->
            Assert.False(Utf8bom.hasBom path))

    [<Fact>]
    member _.``文件不存在时抛 FileNotFoundException``() =
        let path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".txt")
        Assert.Throws<FileNotFoundException>(fun () -> Utf8bom.hasBom path |> ignore)
        |> ignore
