module FSharp.Idioms.Literals.ValuePrinters

/// 递归打印器：类型 -> 值 -> 上下文优先级 -> 文本
type Loop = System.Type -> obj -> int -> string

/// bool 值打印器
val tryBool: ty: System.Type -> (Loop -> obj -> int -> string) option

/// string 值打印器
val tryString: ty: System.Type -> ('a -> obj -> int -> string) option

/// char 值打印器
val tryChar: ty: System.Type -> ('a -> obj -> int -> string) option

/// sbyte 值打印器
val trySbyte: ty: System.Type -> ('a -> obj -> int -> string) option

/// byte 值打印器
val tryByte: ty: System.Type -> ('a -> obj -> int -> string) option

/// int16 值打印器
val tryInt16: ty: System.Type -> ('a -> obj -> int -> string) option

/// uint16 值打印器
val tryUint16: ty: System.Type -> ('a -> obj -> int -> string) option

/// int 值打印器
val tryInt: ty: System.Type -> ('a -> obj -> int -> string) option

/// uint32 值打印器
val tryUint32: ty: System.Type -> ('a -> obj -> int -> string) option

/// int64 值打印器
val tryInt64: ty: System.Type -> ('a -> obj -> int -> string) option

/// uint64 值打印器
val tryUint64: ty: System.Type -> ('a -> obj -> int -> string) option

/// single 值打印器
val trySingle: ty: System.Type -> ('a -> obj -> int -> string) option

/// float 值打印器
val tryFloat: ty: System.Type -> ('a -> obj -> int -> string) option

/// decimal 值打印器
val tryDecimal: ty: System.Type -> ('a -> obj -> int -> string) option

/// nativeint 值打印器
val tryNativeint: ty: System.Type -> ('a -> obj -> int -> string) option

/// unativeint 值打印器
val tryUnativeint: ty: System.Type -> ('a -> obj -> int -> string) option

/// bigint 值打印器
val tryBigint: ty: System.Type -> ('a -> obj -> int -> string) option

/// unit 值打印器
val tryUnit: ty: System.Type -> ('a -> obj -> int -> string) option

/// DBNull 值打印器
val tryDBNull: ty: System.Type -> ('a -> obj -> int -> string) option

/// Guid 值打印器
val tryGuid: ty: System.Type -> ('a -> obj -> int -> string) option

/// 枚举值打印器
val tryEnum: ty: System.Type -> ('a -> obj -> int -> string) option

/// TimeSpan 值打印器
val tryTimeSpan: ty: System.Type -> (Loop -> obj -> int -> string) option

/// DateTimeOffset 值打印器
val tryDateTimeOffset: ty: System.Type -> (Loop -> obj -> int -> string) option

/// DateTime 值打印器
val tryDateTime: ty: System.Type -> (Loop -> obj -> int -> string) option

/// Nullable 值打印器
val tryNullable:
  ty: System.Type ->
    ((System.Type -> obj -> int -> string) -> obj -> int -> string) option

/// 数组值打印器
val tryArray:
  ty: System.Type ->
    ((System.Type -> obj -> int -> string) -> obj -> int -> string) option

/// list 值打印器
val tryList:
  ty: System.Type ->
    ((System.Type -> obj -> int -> string) -> obj -> int -> string) option

/// Set 值打印器
val trySet:
  ty: System.Type ->
    ((System.Type -> obj -> int -> string) -> obj -> int -> string) option

/// HashSet 值打印器
val tryHashSet:
  ty: System.Type ->
    ((System.Type -> obj -> int -> string) -> obj -> int -> string) option

/// 元组值打印器
val tryTuple:
  ty: System.Type ->
    ((System.Type -> objnull -> int -> string) -> obj -> int -> string) option

/// Map 值打印器
val tryMap: ty: System.Type -> (Loop -> obj -> int -> string) option

/// 联合值打印器
val tryUnion:
  ty: System.Type ->
    ((System.Type -> obj -> int -> string) -> obj -> int -> string) option

/// 记录值打印器
val tryRecord: ty: System.Type -> (Loop -> obj -> int -> string) option

/// 类型值打印器（typeof<T>）
val tryType: ty: System.Type -> ('a -> obj -> int -> string) option

/// 其他类的打印器，兜底用 ToString
val tryClass:
  ty: System.Type ->
    ((System.Type -> obj -> int -> 'a) -> obj -> int -> string) option
