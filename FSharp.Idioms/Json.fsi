module FSharp.Idioms.Json

/// 布尔值转 Json.True / Json.False
val boolean: b: bool -> FSharp.Idioms.Jsons.Json

/// string -> "string"
val quote: (string -> string)

/// "string" -> string
val unquote: (string -> string)

/// 输出标准 JSON 文本
val print: (FSharp.Idioms.Jsons.Json -> string)

/// 输出 unquoted JSON 文本，无歧义时省略引号
val printUnquotedJson: (FSharp.Idioms.Jsons.Json -> string)

/// fromObj: obj -> Json
val fromObj: (System.Type -> obj -> FSharp.Idioms.Jsons.Json)

/// from: 't -> Json
val from: value: 't -> FSharp.Idioms.Jsons.Json

/// 运行时把 Json 转成目标类型值
val toObj: (System.Type -> FSharp.Idioms.Jsons.Json -> obj)

/// deserialize to: Json -> 't
val deserialize: json: FSharp.Idioms.Jsons.Json -> 't

/// 已废弃，改名为 deserialize
[<System.Obsolete ("rename deserialize")>]
val cast: json: FSharp.Idioms.Jsons.Json -> 't

/// 找到记录中第一个属性
val tryCapture:
  field: string ->
    records: FSharp.Idioms.Jsons.Json list -> FSharp.Idioms.Jsons.Json option
