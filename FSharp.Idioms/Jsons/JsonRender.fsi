module FSharp.Idioms.Jsons.JsonRender

/// 输出标准 JSON 文本
val stringifyNormalJson: json: FSharp.Idioms.Jsons.Json -> string

///用于unquoted json 模式，如果需要加引号
val stringifyKey: x: string -> string

///用于unquoted json 模式，如果需要加引号
val stringifyStringText: x: string -> string

/// unquoted json 模式，如果没有歧义，省略引号
val stringifyUnquotedJson: json: FSharp.Idioms.Jsons.Json -> string
