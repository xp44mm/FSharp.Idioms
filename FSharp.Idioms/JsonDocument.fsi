module FSharp.Idioms.JsonDocument

/// 从 JsonDocument 转换为 F# 的 Json DU
val toDU: doc: System.Text.Json.JsonDocument -> FSharp.Idioms.Jsons.Json
