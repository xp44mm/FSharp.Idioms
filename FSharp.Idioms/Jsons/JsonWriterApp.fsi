module FSharp.Idioms.Jsons.JsonWriterApp

/// 默认的写回器列表，按顺序尝试
val writers:
  (#System.Type ->
     (FSharp.Idioms.Jsons.JsonWriters.Loop ->
        FSharp.Idioms.Jsons.Json -> objnull) option) list

/// 根据优先级确定表达式是否带括号
val mainWrite:
  writers: (System.Type ->
              (FSharp.Idioms.Jsons.JsonWriters.Loop ->
                 FSharp.Idioms.Jsons.Json -> obj) option) list ->
    ty: System.Type -> (FSharp.Idioms.Jsons.Json -> obj)

/// 运行时写回：类型 + Json 转目标类型值
val writeDynamic: (System.Type -> FSharp.Idioms.Jsons.Json -> obj)
