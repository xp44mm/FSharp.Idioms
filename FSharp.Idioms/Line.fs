module FSharp.Idioms.Line

open System
open ActivePatterns

let indent space (code: string) = String.replicate space " " + code

//let splitToLines (text: string) =
//    text.Split([| "\r\n"; "\r"; "\n" |], StringSplitOptions.None)

let splitLines (text: string) : string[] =
    if String.IsNullOrEmpty text then
        [||]
    else
        let parts = text.Split([| "\r\n"; "\n"; "\r" |], StringSplitOptions.None)

        if (text.EndsWith "\n" || text.EndsWith "\r") && parts.[parts.Length - 1] = "" then
            parts.[0 .. parts.Length - 2]
        else
            parts

/// 各行同时缩进
/// spaces: 行首将要新增的空格个数
let indentMultiline (spaces: int) (codeBlock: string) =
    codeBlock
    |> splitLines
    |> Seq.map(indent spaces)

/// 缩进输入块的每一行，并合并为一个字符串
let indentAll spaces (blocks: string seq) =
    blocks
    |> Seq.collect(indentMultiline spaces)
    |> String.concat "\r\n"

/// 每行开始的空格数
let startSpaces (lines: string seq) =
    lines
    |> Seq.map(fun line -> line |> Seq.takeWhile((=) ' ') |> Seq.length)
    |> Seq.min

///绝对位置计算行列索引值 coordinate
let rowColumn (lines: seq<int * string>) (pos: int) =
    let row, col =
        lines
        |> Seq.mapi(fun r (p, l) -> r, p, l)
        |> Seq.pick(fun (row, lpos, line: string) ->
            if lpos <= pos && pos < lpos + line.Length then
                let col = pos - lpos
                Some(row, col)
            else
                None
        )
    row, col

/// 计算一个位置pos是第几列；以及pos下一行的开始位置。
/// lpos，行开始位置，linp从lpos以后的剩余文本 = inp.[lpos..]，pos某个字符在总文本中的位置
let getColumnAndLpos (lpos: int, linp: string) (pos: int) =
    let rec loop li =
        match linp.[li - lpos ..] with
        | "" -> failwith $"should length:{li} < pos:{pos}"
        | Rgx @"^[^\n]*\n" m ->
            let nextLpos = li + m.Length
            if pos < nextLpos then
                let col = pos - li
                col, nextLpos
            else
                loop nextLpos
        | linp ->
            let nextLpos = li + linp.Length
            if pos < nextLpos then
                let col = pos - li
                col, nextLpos
            else
                failwithf "eof:%d < pos:%d" nextLpos pos
    //fst:pos对应的列数，snd:pos的下一行开始位置。
    loop lpos
