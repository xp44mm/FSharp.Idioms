module FSharp.Idioms.Jsons.JsonCapture

/// 找到记录中第一个属性
val tryCapture:
  field: string ->
    records: FSharp.Idioms.Jsons.Json list -> FSharp.Idioms.Jsons.Json option
