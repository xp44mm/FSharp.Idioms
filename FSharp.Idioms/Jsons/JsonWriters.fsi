module FSharp.Idioms.Jsons.JsonWriters

/// 递归写回器：类型 -> Json -> 目标类型值
type Loop = System.Type -> FSharp.Idioms.Jsons.Json -> obj

/// bool 写回器
val tryBool:
  ty: System.Type -> (Loop -> FSharp.Idioms.Jsons.Json -> objnull) option

/// string 写回器
val tryString:
  ty: System.Type -> (Loop -> FSharp.Idioms.Jsons.Json -> objnull) option

/// char 写回器
val tryChar:
  ty: System.Type -> (Loop -> FSharp.Idioms.Jsons.Json -> objnull) option

/// sbyte 写回器
val trySbyte:
  ty: System.Type -> (Loop -> FSharp.Idioms.Jsons.Json -> objnull) option

/// byte 写回器
val tryByte:
  ty: System.Type -> (Loop -> FSharp.Idioms.Jsons.Json -> objnull) option

/// int16 写回器
val tryInt16:
  ty: System.Type -> (Loop -> FSharp.Idioms.Jsons.Json -> objnull) option

/// uint16 写回器
val tryUint16:
  ty: System.Type -> (Loop -> FSharp.Idioms.Jsons.Json -> objnull) option

/// int 写回器
val tryInt:
  ty: System.Type -> (Loop -> FSharp.Idioms.Jsons.Json -> objnull) option

/// uint32 写回器
val tryUint32:
  ty: System.Type -> (Loop -> FSharp.Idioms.Jsons.Json -> objnull) option

/// int64 写回器
val tryInt64:
  ty: System.Type -> (Loop -> FSharp.Idioms.Jsons.Json -> objnull) option

/// uint64 写回器
val tryUint64:
  ty: System.Type -> (Loop -> FSharp.Idioms.Jsons.Json -> objnull) option

/// single 写回器
val trySingle:
  ty: System.Type -> (Loop -> FSharp.Idioms.Jsons.Json -> objnull) option

/// float 写回器
val tryFloat:
  ty: System.Type -> (Loop -> FSharp.Idioms.Jsons.Json -> objnull) option

/// decimal 写回器
val tryDecimal:
  ty: System.Type -> (Loop -> FSharp.Idioms.Jsons.Json -> objnull) option

/// nativeint 写回器
val tryNativeint:
  ty: System.Type -> (Loop -> FSharp.Idioms.Jsons.Json -> objnull) option

/// unativeint 写回器
val tryUnativeint:
  ty: System.Type -> (Loop -> FSharp.Idioms.Jsons.Json -> objnull) option

/// DateTime 写回器
val tryDateTime:
  ty: System.Type -> (Loop -> FSharp.Idioms.Jsons.Json -> objnull) option

/// unit 写回器
val tryUnit:
  ty: System.Type -> (Loop -> FSharp.Idioms.Jsons.Json -> 'a) option
    when 'a: null

/// DBNull 写回器
val tryDBNull:
  ty: System.Type -> (Loop -> FSharp.Idioms.Jsons.Json -> objnull) option

/// option 写回器：Json.Null 写回 None
val tryOption:
  ty: System.Type -> (Loop -> FSharp.Idioms.Jsons.Json -> objnull) option

/// Nullable 写回器
val tryNullable:
  ty: System.Type -> (Loop -> FSharp.Idioms.Jsons.Json -> obj) option

/// 枚举写回器
val tryEnum: ty: System.Type -> (Loop -> FSharp.Idioms.Jsons.Json -> obj) option

/// 数组写回器
val tryArray:
  ty: System.Type -> (Loop -> FSharp.Idioms.Jsons.Json -> objnull) option

/// 元组写回器
val tryTuple:
  ty: System.Type -> (Loop -> FSharp.Idioms.Jsons.Json -> obj) option

/// 记录写回器
val tryRecord:
  ty: System.Type -> (Loop -> FSharp.Idioms.Jsons.Json -> obj) option

/// list 写回器
val tryList: ty: System.Type -> (Loop -> FSharp.Idioms.Jsons.Json -> obj) option

/// Set 写回器
val trySet: ty: System.Type -> (Loop -> FSharp.Idioms.Jsons.Json -> obj) option

/// HashSet 写回器
val tryHashSet:
  ty: System.Type -> (Loop -> FSharp.Idioms.Jsons.Json -> obj) option

/// Map 写回器
val tryMap: ty: System.Type -> (Loop -> FSharp.Idioms.Jsons.Json -> obj) option

/// 联合写回器
val tryUnion:
  ty: System.Type -> (Loop -> FSharp.Idioms.Jsons.Json -> objnull) option

/// 其他类写回器，按属性写回
val tryClass:
  ty: System.Type -> (Loop -> FSharp.Idioms.Jsons.Json -> obj) option
