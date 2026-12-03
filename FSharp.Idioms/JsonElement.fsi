module FSharp.Idioms.JsonElement

/// 将 System.Text.Json.JsonElement 转换为 F# 的 Json DU
val toDU: elem: System.Text.Json.JsonElement -> FSharp.Idioms.Jsons.Json
