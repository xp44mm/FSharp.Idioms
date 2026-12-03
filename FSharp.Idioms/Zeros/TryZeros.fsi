module FSharp.Idioms.Zeros.TryZeros

/// 递归构造器：类型 -> 零值
type Loop = System.Type -> obj

/// bool 零值
val tryBool: (System.Type -> (Loop -> objnull) option)

/// sbyte 零值
val trySbyte: (System.Type -> (Loop -> objnull) option)

/// int16 零值
val tryInt16: (System.Type -> (Loop -> objnull) option)

/// int 零值
val tryInt: (System.Type -> (Loop -> objnull) option)

/// int64 零值
val tryInt64: (System.Type -> (Loop -> objnull) option)

/// nativeint 零值
val tryNativeint: (System.Type -> (Loop -> objnull) option)

/// byte 零值
val tryByte: (System.Type -> (Loop -> objnull) option)

/// uint16 零值
val tryUint16: (System.Type -> (Loop -> objnull) option)

/// char 零值
val tryChar: (System.Type -> (Loop -> objnull) option)

/// uint32 零值
val tryUint32: (System.Type -> (Loop -> objnull) option)

/// uint64 零值
val tryUint64: (System.Type -> (Loop -> objnull) option)

/// unativeint 零值
val tryUnativeint: (System.Type -> (Loop -> objnull) option)

/// decimal 零值
val tryDecimal: (System.Type -> (Loop -> objnull) option)

/// float 零值
val tryFloat: (System.Type -> (Loop -> objnull) option)

/// float32 零值
val tryFloat32: (System.Type -> (Loop -> objnull) option)

/// bigint 零值
val tryBigint: (System.Type -> (Loop -> objnull) option)

/// string 零值（空串）
val tryString: (System.Type -> (Loop -> objnull) option)

/// DBNull 零值
val tryDBNull: (System.Type -> ((System.Type -> obj) -> objnull) option)

/// DateTimeOffset 零值
val tryDateTimeOffset: (System.Type -> ((System.Type -> obj) -> objnull) option)

/// TimeSpan 零值
val tryTimeSpan: (System.Type -> ((System.Type -> obj) -> objnull) option)

/// 枚举零值（值为 0 的分支，没有则第一个分支）
val tryEnum: ty: System.Type -> (Loop -> obj) option

/// Nullable 零值（HasValue = false）
val tryNullable: (System.Type -> (Loop -> obj) option)

/// option 零值（None）
val tryOption: ty: System.Type -> (Loop -> obj) option

/// 数组零值（空数组）
val tryArray: ty: System.Type -> (Loop -> objnull) option

/// list 零值（空列表）
val tryList: ty: System.Type -> (Loop -> obj) option

/// Set 零值（空集合）
val trySet: ty: System.Type -> (Loop -> obj) option

/// Map 零值（空映射）
val tryMap: ty: System.Type -> (Loop -> obj) option

/// 元组零值（各分量零值）
val tryTuple: ty: System.Type -> (Loop -> obj) option

/// 记录零值（各字段零值）
val tryRecord: ty: System.Type -> (Loop -> obj) option

/// 联合零值（第一个分支的零值）
val tryUnion: ty: System.Type -> (Loop -> objnull) option

/// 值类型的零值
val tryZero: ty: System.Type -> (Loop -> obj) option

/// 值类型兜底：Activator 创建
val tryValueType: ty: System.Type -> (Loop -> obj) option

/// parameterless constructor
val tryCtor: ty: System.Type -> (Loop -> obj) option
