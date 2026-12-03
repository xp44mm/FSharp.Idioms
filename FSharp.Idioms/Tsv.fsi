module FSharp.Idioms.Tsv

/// 一行文本按制表符拆成单元格
val lineToCell: ln: string -> string array

/// get cells
val parseTsv: path: string -> string array array

/// get cells
val parseText: text: string -> string array array

/// 合成tsv格式的文本
val stringify: cells: string array array -> string

/// 第一行是标题行
val getFieldTitles: rows: string array array -> Map<string,int>

/// get string value
val getValue:
  titles: Map<string,int> -> title: string -> row: string array -> string

/// 按标题取浮点值
val getFloatValue:
  titles: Map<string,int> -> title: string -> row: string array -> float

/// 按标题取整数值
val getIntValue:
  titles: Map<string,int> -> title: string -> row: string array -> int
