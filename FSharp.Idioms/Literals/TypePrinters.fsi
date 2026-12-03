module FSharp.Idioms.Literals.TypePrinters

/// 递归打印器：类型 -> 上下文优先级 -> 文本
type Loop = System.Type -> int -> string

/// 枚举类型的打印器
val tryEnum: ty: System.Type -> ('a -> 'b -> string) option

/// unit 类型的打印器
val tryUnit: ty: System.Type -> ('a -> 'b -> string) option

/// bool 类型的打印器
val tryBool: ty: System.Type -> ('a -> 'b -> string) option

/// string 类型的打印器
val tryString: ty: System.Type -> ('a -> 'b -> string) option

/// char 类型的打印器
val tryChar: ty: System.Type -> ('a -> 'b -> string) option

/// sbyte 类型的打印器
val trySbyte: ty: System.Type -> ('a -> 'b -> string) option

/// byte 类型的打印器
val tryByte: ty: System.Type -> ('a -> 'b -> string) option

/// int16 类型的打印器
val tryInt16: ty: System.Type -> ('a -> 'b -> string) option

/// uint16 类型的打印器
val tryUint16: ty: System.Type -> ('a -> 'b -> string) option

/// int 类型的打印器
val tryInt: ty: System.Type -> ('a -> 'b -> string) option

/// uint32 类型的打印器
val tryUint32: ty: System.Type -> ('a -> 'b -> string) option

/// int64 类型的打印器
val tryInt64: ty: System.Type -> ('a -> 'b -> string) option

/// uint64 类型的打印器
val tryUint64: ty: System.Type -> ('a -> 'b -> string) option

/// single 类型的打印器
val trySingle: ty: System.Type -> ('a -> 'b -> string) option

/// float 类型的打印器
val tryFloat: ty: System.Type -> ('a -> 'b -> string) option

/// nativeint 类型的打印器
val tryNativeint: ty: System.Type -> ('a -> 'b -> string) option

/// unativeint 类型的打印器
val tryUnativeint: ty: System.Type -> ('a -> 'b -> string) option

/// decimal 类型的打印器
val tryDecimal: ty: System.Type -> ('a -> 'b -> string) option

/// bigint 类型的打印器
val tryBigint: ty: System.Type -> ('a -> 'b -> string) option

/// 数组类型的打印器
val tryArray:
  ty: System.Type -> ((System.Type -> int -> string) -> int -> string) option

/// 元组类型的打印器
val tryTuple:
  ty: System.Type -> ((System.Type -> int -> string) -> int -> string) option

/// 匿名记录类型的打印器
val tryAnonymousRecord:
  ty: System.Type -> ((System.Type -> int -> string) -> 'a -> string) option

/// 函数类型的打印器
val tryFunction:
  ty: System.Type -> ((System.Type -> int -> string) -> int -> string) option

/// 泛型类型定义的打印器
val tryGenericTypeDefinition: ty: System.Type -> ('a -> int -> string) option

/// 泛型类型实例的打印器（含类型实参）
val tryGenericType:
  ty: System.Type -> ((System.Type -> int -> string) -> int -> string) option
