module FSharp.Idioms.Jsons.JsonReaders

/// 递归读取器：类型 -> 值 -> Json
type Loop = System.Type -> obj -> FSharp.Idioms.Jsons.Json

/// bool 读取器
val tryBool: ty: System.Type -> (Loop -> obj -> FSharp.Idioms.Jsons.Json) option

/// string 读取器
val tryString:
  ty: System.Type -> (Loop -> obj -> FSharp.Idioms.Jsons.Json) option

/// char 读取器
val tryChar: ty: System.Type -> (Loop -> obj -> FSharp.Idioms.Jsons.Json) option

/// sbyte 读取器
val trySbyte:
  ty: System.Type -> (Loop -> obj -> FSharp.Idioms.Jsons.Json) option

/// byte 读取器
val tryByte: ty: System.Type -> (Loop -> obj -> FSharp.Idioms.Jsons.Json) option

/// int16 读取器
val tryInt16:
  ty: System.Type -> (Loop -> obj -> FSharp.Idioms.Jsons.Json) option

/// uint16 读取器
val tryUint16:
  ty: System.Type -> (Loop -> obj -> FSharp.Idioms.Jsons.Json) option

/// int 读取器
val tryInt: ty: System.Type -> (Loop -> obj -> FSharp.Idioms.Jsons.Json) option

/// uint32 读取器
val tryUint32:
  ty: System.Type -> (Loop -> obj -> FSharp.Idioms.Jsons.Json) option

/// int64 读取器
val tryInt64:
  ty: System.Type -> (Loop -> obj -> FSharp.Idioms.Jsons.Json) option

/// uint64 读取器
val tryUint64:
  ty: System.Type -> (Loop -> obj -> FSharp.Idioms.Jsons.Json) option

/// single 读取器
val trySingle:
  ty: System.Type -> (Loop -> obj -> FSharp.Idioms.Jsons.Json) option

/// float 读取器
val tryFloat:
  ty: System.Type -> (Loop -> obj -> FSharp.Idioms.Jsons.Json) option

/// decimal 读取器
val tryDecimal:
  ty: System.Type -> (Loop -> obj -> FSharp.Idioms.Jsons.Json) option

/// nativeint 读取器
val tryNativeint:
  ty: System.Type -> (Loop -> obj -> FSharp.Idioms.Jsons.Json) option

/// unativeint 读取器
val tryUnativeint:
  ty: System.Type -> (Loop -> obj -> FSharp.Idioms.Jsons.Json) option

/// DateTime 读取器
val tryDateTime:
  ty: System.Type -> (Loop -> obj -> FSharp.Idioms.Jsons.Json) option

/// unit 读取器
val tryUnit: ty: System.Type -> (Loop -> obj -> FSharp.Idioms.Jsons.Json) option

/// DBNull 读取器
val tryDBNull:
  ty: System.Type -> (Loop -> obj -> FSharp.Idioms.Jsons.Json) option

/// option 读取器：None 读成 Json.Null
val tryOption:
  ty: System.Type -> (Loop -> obj -> FSharp.Idioms.Jsons.Json) option

/// Nullable 读取器
val tryNullable:
  ty: System.Type -> (Loop -> obj -> FSharp.Idioms.Jsons.Json) option

/// 枚举读取器
val tryEnum: ty: System.Type -> (Loop -> obj -> FSharp.Idioms.Jsons.Json) option

/// 数组读取器
val tryArray:
  ty: System.Type -> (Loop -> obj -> FSharp.Idioms.Jsons.Json) option

/// 可枚举对象读取器
val tryIEnumerable:
  ty: System.Type -> (Loop -> obj -> FSharp.Idioms.Jsons.Json) option

/// 元组读取器
val tryTuple:
  ty: System.Type -> (Loop -> obj -> FSharp.Idioms.Jsons.Json) option

/// Json 透传读取器
val tryJson: ty: System.Type -> (Loop -> obj -> FSharp.Idioms.Jsons.Json) option

/// 联合读取器
val tryUnion:
  ty: System.Type -> (Loop -> obj -> FSharp.Idioms.Jsons.Json) option

/// 记录读取器
val tryRecord:
  ty: System.Type -> (Loop -> obj -> FSharp.Idioms.Jsons.Json) option

/// 其他类读取器，兜底按属性读取
val tryClass:
  ty: System.Type -> (Loop -> obj -> FSharp.Idioms.Jsons.Json) option
