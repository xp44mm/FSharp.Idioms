module FSharp.Idioms.JsonNode

/// F# 的 Json DU 转 System.Text.Json.Nodes.JsonNode
val fromDU: json: FSharp.Idioms.Jsons.Json -> System.Text.Json.Nodes.JsonNode

/// System.Text.Json.Nodes.JsonNode 转 F# 的 Json DU
val toDU: node: System.Text.Json.Nodes.JsonNode -> FSharp.Idioms.Jsons.Json
