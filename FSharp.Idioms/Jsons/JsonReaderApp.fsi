module FSharp.Idioms.Jsons.JsonReaderApp

/// 默认的读取器列表，按顺序尝试
val readers:
  (#System.Type ->
     (FSharp.Idioms.Jsons.JsonReaders.Loop -> obj -> FSharp.Idioms.Jsons.Json) option) list

/// 根据优先级确定表达式是否带括号
val mainRead:
  readers: (System.Type ->
              (FSharp.Idioms.Jsons.JsonReaders.Loop ->
                 obj -> FSharp.Idioms.Jsons.Json) option) list ->
    ty: System.Type -> (obj -> FSharp.Idioms.Jsons.Json)

/// 运行时读取：类型 + 值 转 Json
val readDynamic: (System.Type -> obj -> FSharp.Idioms.Jsons.Json)
