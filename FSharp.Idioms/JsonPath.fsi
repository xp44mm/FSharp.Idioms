module FSharp.Idioms.JsonPath

/// 按路径（int 下标 / string 键）取子节点，路径不存在返回 None
val pluck:
  json: FSharp.Idioms.Jsons.Json ->
    path: obj list -> FSharp.Idioms.Jsons.Json option

/// 枚举所有叶子节点及其路径
val enumerate:
  json: FSharp.Idioms.Jsons.Json -> (obj list * FSharp.Idioms.Jsons.Json) seq

/// 按 chooser 逐节点更新，返回新 Json
val update:
  json: FSharp.Idioms.Jsons.Json ->
    chooser: (obj list ->
                FSharp.Idioms.Jsons.Json -> FSharp.Idioms.Jsons.Json option) ->
    FSharp.Idioms.Jsons.Json
